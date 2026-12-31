---
description: Check the game, the STS2_MCP mod and the MCP bridge
allowed-tools: Bash(powershell*), Bash(pwsh*), mcp__plugin_sts2_sts2__get_game_state
---

Run `powershell -NoProfile -ExecutionPolicy Bypass -File "${CLAUDE_PLUGIN_ROOT}/scripts/mod.ps1" status` and report the result in French in three lines at most: game version and whether the mod is installed/enabled, whether the game is running and the bridge answers, and what to do if something is off (launch the game, tick the mod in Settings > Mods, run /sts2:rebuild after a game patch).

If the bridge answers, also call `get_game_state` and say which screen the game is on.
