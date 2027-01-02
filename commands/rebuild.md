---
description: Recompile the STS2_MCP mod against the installed game version and reinstall it
allowed-tools: Bash(powershell*), Bash(pwsh*), Read, Grep, Edit
---

First check that `mod/McpMod.RunSetup.cs` exists. Without it this checkout is older than the mod the skill describes: update it first, or the rebuild loses the upgraded card texts, the ascension line and the score at `game_over`.

Run `powershell -NoProfile -ExecutionPolicy Bypass -File "${CLAUDE_PLUGIN_ROOT}/scripts/mod.ps1" rebuild`.

If the build fails with missing members (the game renamed something after a patch), read the errors, locate the field or type in `${CLAUDE_PLUGIN_ROOT}/mod/*.cs`, find the new name in the game's `sts2.dll` (strings search, or `ildasm`/`ilspycmd` if available) and fix the mod source, then rebuild. Explain each fix in French. Stop and ask if more than three distinct members changed.
