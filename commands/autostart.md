---
description: Open Claude for the auto button whenever Slay the Spire 2 starts (on / off)
argument-hint: on | off
allowed-tools: Bash(powershell*), Bash(pwsh*)
---

Request: $ARGUMENTS. If it is neither `on` nor `off`, run the script with `status`, say whether `AutoStart` is on, and stop.

Run `powershell -NoProfile -ExecutionPolicy Bypass -File "${CLAUDE_PLUGIN_ROOT}/scripts/mod.ps1" autostart-on` (or `autostart-off`) and report in French, in two lines at most: it takes effect the next time the game starts; on, a minimized Claude window opens with the game and closes with it.
