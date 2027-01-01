using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text.Json;
using System.Threading;
using Godot;
using MegaCrit.Sts2.Core.Runs;

namespace STS2_MCP;

/// <summary>
/// Auto mode: an in-game button lends the run to a waiting Claude and takes it back at once.
/// Only the button switches it on. Each switch-on gives a new ticket; a request carrying a ticket
/// runs only while the button is on and that ticket is the current one. Requests without a ticket
/// (a normal play session) are not affected.
/// </summary>
public static partial class McpMod
{
    private const string AutoOffMessage =
        "Auto mode is off: the player has the controls. Play nothing, call auto_wait to stand by again.";
    private const int AutoPresentMs = 180000;  // Claude can think this long between two requests
    private const int AutoListeningMs = 3000;

    private static readonly object _autoLock = new();
    private static bool _autoOn;
    private static int _autoTicket;
    private static bool _autoClaimed;
    private static string? _autoNote;
    private static long _autoPlayedAt = -AutoPresentMs;
    private static long _autoListenedAt = -AutoListeningMs;

    /// <summary>Ticket of the request handled by this thread, 0 when it is not an auto mode request.</summary>
    [ThreadStatic] private static int _requestTicket;

    // ------------------------------------------------------------------ gate

    private static bool AutoAllows(int ticket)
    {
        if (ticket == 0) return true;
        lock (_autoLock) return _autoOn && ticket == _autoTicket;
    }

    private static bool AutoRevoked() => !AutoAllows(_requestTicket);

    private static void NoteAutoActivity()
    {
        if (_requestTicket != 0 && AutoAllows(_requestTicket))
            Interlocked.Exchange(ref _autoPlayedAt, System.Environment.TickCount64);
    }

    /// <summary>
    /// Runs a game action on the main thread unless the player took the controls back. The button is
    /// also handled on the main thread, so no action can start after the click.
    /// </summary>
    private static Dictionary<string, object?> RunGameAction(Func<Dictionary<string, object?>> action)
    {
        int ticket = _requestTicket;
        NoteAutoActivity();
        return RunOnMainThread(() =>
        {
            if (!AutoAllows(ticket)) return Error(AutoOffMessage);
            int floor = HistoryFloor();
            var result = action();
            if (!IsErrorResult(result)) NoteClientPlayed(floor);
            return result;
        }).GetAwaiter().GetResult();
    }

    private static void ToggleAuto()
    {
        lock (_autoLock)
        {
            _autoOn = !_autoOn;
            _autoNote = null;
            _autoClaimed = false;
            if (_autoOn) _autoTicket++;
        }
        GD.Print($"[STS2 MCP] Auto mode {(_autoOn ? "on" : "off")}");
        RefreshAutoButton();
    }

    // ------------------------------------------------------------------ /api/v1/auto

    private static Dictionary<string, object?> AutoStatus()
    {
        bool multiplayer = IsMultiplayerRun();
        lock (_autoLock)
        {
            return new Dictionary<string, object?>
            {
                ["status"] = "ok",
                ["on"] = _autoOn,
                ["ticket"] = _autoOn ? _autoTicket : null,
                ["claude"] = ClaudePresence(),
                ["note"] = _autoNote,
                ["multiplayer"] = multiplayer
            };
        }
    }

    private static void HandleAuto(HttpListenerRequest request, HttpListenerResponse response)
    {
        if (request.HttpMethod == "GET")
        {
            SendJson(response, AutoStatus());
            return;
        }
        if (request.HttpMethod != "POST")
        {
            SendError(response, 405, "Method not allowed");
            return;
        }

        Dictionary<string, JsonElement>? data;
        try
        {
            using var reader = new StreamReader(request.InputStream, request.ContentEncoding);
            data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(reader.ReadToEnd());
        }
        catch (JsonException)
        {
            SendError(response, 400, "Invalid JSON");
            return;
        }

        switch (data == null ? null : GetString(data, "action"))
        {
            case "wait":
                WaitForAutoOn(Math.Clamp(GetInt(data!, "timeout_ms", 10000), 0, 60000));
                SendJson(response, AutoStatus());
                break;
            case "release":
                ReleaseAuto(GetInt(data!, "ticket", 0), GetString(data!, "note"));
                SendJson(response, AutoStatus());
                break;
            default:
                SendError(response, 400, "Unknown action. Use 'wait' or 'release'.");
                break;
        }
    }

    private static void WaitForAutoOn(int timeoutMs)
    {
        long end = System.Environment.TickCount64 + timeoutMs;
        while (true)
        {
            long now = System.Environment.TickCount64;
            Interlocked.Exchange(ref _autoListenedAt, now);
            lock (_autoLock)
            {
                if (_autoOn)
                {
                    _autoClaimed = true;
                    Interlocked.Exchange(ref _autoPlayedAt, now);
                    return;
                }
            }
            if (now >= end) return;
            Thread.Sleep(100);
        }
    }

    /// <summary>Claude gives the controls back (run over, stuck). A stale ticket changes nothing.</summary>
    private static void ReleaseAuto(int ticket, string? note)
    {
        lock (_autoLock)
        {
            if (!_autoOn || ticket != _autoTicket) return;
            _autoOn = false;
            _autoClaimed = false;
            _autoNote = note;
        }
    }

    /// <summary>"playing", "ready" (listening for the button) or "absent".</summary>
    private static string ClaudePresence()
    {
        long now = System.Environment.TickCount64;
        if (_autoOn && _autoClaimed && now - Interlocked.Read(ref _autoPlayedAt) < AutoPresentMs) return "playing";
        return now - Interlocked.Read(ref _autoListenedAt) < AutoListeningMs ? "ready" : "absent";
    }

    // ------------------------------------------------------------------ button (main thread)

    private static readonly Color AutoAbsentColor = new(0.10f, 0.10f, 0.12f, 0.45f);
    private static readonly Color AutoReadyColor = new(0.13f, 0.36f, 0.72f, 0.95f);
    private static readonly Color AutoWaitingColor = new(0.72f, 0.45f, 0.10f, 0.95f);
    private static readonly Color AutoPlayingColor = new(0.13f, 0.50f, 0.27f, 0.95f);

    private static CanvasLayer? _autoLayer;
    private static Button? _autoButton;
    private static StyleBoxFlat? _autoStyle;
    private static long _autoNextRefresh;

    /// <summary>Called every frame; does its work four times a second.</summary>
    private static void UpdateAutoButton()
    {
        long now = System.Environment.TickCount64;
        if (now < _autoNextRefresh) return;
        _autoNextRefresh = now + 250;
        try
        {
            if (_autoButton == null || !GodotObject.IsInstanceValid(_autoButton)) CreateAutoButton();
            RefreshAutoButton();
        }
        catch (Exception ex)
        {
            _autoNextRefresh = now + 10000;
            GD.PrintErr($"[STS2 MCP] Auto mode button failed: {ex}");
        }
    }

    private static void CreateAutoButton()
    {
        _autoStyle = new StyleBoxFlat { BgColor = AutoAbsentColor, BorderColor = Colors.White };
        _autoStyle.SetCornerRadiusAll(10);
        _autoStyle.ContentMarginLeft = _autoStyle.ContentMarginRight = 16;
        _autoStyle.ContentMarginTop = _autoStyle.ContentMarginBottom = 8;

        // No focus: keyboard and controller input must never reach the button by accident.
        _autoButton = new Button { Name = "ClaudeAutoButton", FocusMode = Control.FocusModeEnum.None };
        foreach (string state in new[] { "normal", "hover", "pressed" })
            _autoButton.AddThemeStyleboxOverride(state, _autoStyle);
        _autoButton.AddThemeFontSizeOverride("font_size", 22);
        _autoButton.Pressed += ToggleAuto;

        _autoLayer = new CanvasLayer { Name = "ClaudeAutoLayer", Layer = 100 };
        _autoLayer.AddChild(_autoButton);
        ((SceneTree)Engine.GetMainLoop()).Root.AddChild(_autoLayer);
    }

    private static void RefreshAutoButton()
    {
        if (_autoButton == null || _autoLayer == null || _autoStyle == null) return;

        bool on;
        string presence;
        string? note;
        lock (_autoLock)
        {
            on = _autoOn;
            presence = ClaudePresence();
            note = _autoNote;
        }

        // Stays visible while on, whatever the screen: the way back must never disappear.
        bool inRun;
        try { inRun = RunManager.Instance?.IsInProgress ?? false; }
        catch { inRun = false; }
        _autoLayer.Visible = on || inRun;
        if (!_autoLayer.Visible) return;

        (string text, string tip, Color color) = (on, presence) switch
        {
            (true, "playing") => ("Claude joue\u00a0: reprendre la main",
                "Cliquer pour arrêter Claude tout de suite.", AutoPlayingColor),
            (true, _) => ("Auto\u00a0: en attente de Claude",
                "Aucune session Claude ne répond. Lancer /sts2:auto dans Claude Code, ou cliquer pour annuler.", AutoWaitingColor),
            (false, "ready") => ("Auto\u00a0: laisser jouer Claude",
                "Claude est prêt. Cliquer pour lui confier la partie.", AutoReadyColor),
            _ => ("Auto\u00a0: Claude absent",
                "Lancer /sts2:auto dans Claude Code pour que Claude réponde à ce bouton.", AutoAbsentColor)
        };
        if (!on && !string.IsNullOrWhiteSpace(note)) tip = $"Claude a rendu la main\u00a0: {note}\n{tip}";

        _autoButton.Text = text;
        _autoButton.TooltipText = tip;
        _autoStyle.BgColor = color;

        // Nobody listens: faded and without border, so it cannot be taken for a button that answers.
        bool absent = !on && presence != "ready";
        _autoStyle.SetBorderWidthAll(absent ? 0 : 2);
        var textColor = absent ? new Color(1f, 1f, 1f, 0.55f) : Colors.White;
        foreach (string state in new[] { "font_color", "font_hover_color", "font_pressed_color" })
            _autoButton.AddThemeColorOverride(state, textColor);

        // Right edge, under the top bar and above the end turn button.
        Vector2 screen = _autoButton.GetViewport().GetVisibleRect().Size;
        Vector2 size = _autoButton.GetCombinedMinimumSize();
        _autoButton.Size = size;
        _autoButton.Position = new Vector2(screen.X - size.X - 16, screen.Y * 0.2f);
    }
}
