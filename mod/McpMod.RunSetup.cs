using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Save;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Modifiers;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;
using MegaCrit.Sts2.Core.Nodes.Screens.CustomRun;
using MegaCrit.Sts2.Core.Nodes.Screens.DailyRun;
using MegaCrit.Sts2.Core.Nodes.Screens.GameOverScreen;
using MegaCrit.Sts2.Core.Runs;

namespace STS2_MCP;

/// <summary>Daily and custom run screens, run modifiers, and the result shown on the game-over screen.</summary>
public static partial class McpMod
{
    /// <summary>Id of a modifier; the card-pool ones share a model and are told apart by their character.</summary>
    private static string ModifierId(ModifierModel modifier) =>
        modifier is CharacterCards cards
            ? $"{modifier.Id.Entry}:{cards.CharacterModel?.Entry}"
            : modifier.Id.Entry;

    private static Dictionary<string, object?> BuildModifierState(ModifierModel modifier) => new()
    {
        ["id"] = ModifierId(modifier),
        ["name"] = SafeGetText(() => modifier.Title),
        ["description"] = SafeGetText(() => modifier.Description)
    };

    private static List<Dictionary<string, object?>> BuildModifierList(IEnumerable<ModifierModel> modifiers) =>
        modifiers.Select(BuildModifierState).ToList();

    private static void AddDailyRunState(Dictionary<string, object?> result, NDailyRunScreen screen, StartRunLobby? lobby)
    {
        result["menu_screen"] = "daily";
        if (lobby == null)
        {
            result["message"] = "Daily run: loading.";
            return;
        }

        result["message"] = "Daily run: fixed character, ascension and modifiers. Embark starts the ranked attempt.";
        AddSelectedCharacter(result, lobby);
        result["modifiers"] = BuildModifierList(lobby.Modifiers);
        result["date"] = LabelText(screen, "_dateLabel");
        result["time_left"] = LabelText(screen, "_timeLeftLabel");
        if (GetInstanceFieldValue(screen, "_disclaimer") is Control disclaimer && IsNodeVisible(disclaimer))
            result["disclaimer"] = LabelText(screen, "_disclaimer");
    }

    private static void AddCustomRunState(Dictionary<string, object?> result, NCustomRunScreen screen, StartRunLobby? lobby)
    {
        result["menu_screen"] = "custom";
        result["message"] = "Custom run: pick a character, ascension:<n>, toggle modifier:<id>, then embark.";
        if (lobby != null)
        {
            AddSelectedCharacter(result, lobby);
            result["seed"] = lobby.Seed;
            result["modifiers"] = BuildModifierList(lobby.Modifiers);
        }

        result["available_modifiers"] = ModifierTickboxes(screen)
            .Select(tickbox =>
            {
                var modifier = BuildModifierState(tickbox.Modifier!);
                modifier["selected"] = tickbox.IsTicked;
                return modifier;
            })
            .ToList();
    }

    private static void AddSelectedCharacter(Dictionary<string, object?> result, StartRunLobby lobby)
    {
        var character = lobby.LocalPlayer.character;
        if (character == null) return;
        result["selected_character"] = character.Id.Entry;
        result["selected_character_name"] = SafeGetText(() => character.Title);
    }

    private static List<NRunModifierTickbox> ModifierTickboxes(NCustomRunScreen screen) =>
        FindAll<NRunModifierTickbox>(screen).Where(tickbox => tickbox.Modifier != null).ToList();

    private static string? LabelText(object owner, string fieldName)
    {
        var label = GetInstanceFieldValue(owner, fieldName);
        return label?.GetType().GetProperty("Text", typeof(string))?.GetValue(label) as string;
    }

    private static Dictionary<string, object?> ToggleCustomModifier(NCustomRunScreen screen, string id)
    {
        var tickboxes = ModifierTickboxes(screen);
        var tickbox = tickboxes.FirstOrDefault(t => string.Equals(ModifierId(t.Modifier!), id, StringComparison.OrdinalIgnoreCase));
        if (tickbox == null)
            return Error($"Modifier '{id}' not found. Available: {string.Join(", ", tickboxes.Select(t => ModifierId(t.Modifier!)))}");
        if (!tickbox.IsEnabled)
            return Error($"Modifier '{id}' cannot be changed now");

        tickbox.ForceToggleTick();
        return new Dictionary<string, object?>
        {
            ["status"] = "ok",
            ["message"] = $"{ModifierId(tickbox.Modifier!)}: {(tickbox.IsTicked ? "on" : "off")}"
        };
    }

    private static Dictionary<string, object?> BuildGameOverState(NGameOverScreen screen, RunState runState)
    {
        var state = new Dictionary<string, object?>
        {
            ["message"] = "Run ended.",
            ["options"] = new List<string> { "main_menu" }
        };
        if (GetInstanceFieldValue(screen, "_history") is not RunHistory history)
            return state;

        state["victory"] = history.Win;
        state["score"] = GetInstanceFieldValue(screen, "_score");
        state["floor"] = runState.TotalFloor;
        state["run_time_s"] = (int)history.RunTime;
        state["message"] = history.Win ? "Run ended: victory." : "Run ended: defeat.";

        if (runState.GameMode == GameMode.Daily
            && GetInstanceFieldValue(screen, "_result") is PostRunProgressUpdateResult { run: not null } result
            && GetInstanceFieldValue(screen, "_localPlayer") is Player player)
        {
            state["daily_score"] = ScoreUtility.CalculateDailyScore(result.run, player.NetId, history.Win);
        }
        return state;
    }
}
