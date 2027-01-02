# Upstream

Vendored from https://github.com/Gennadiyev/STS2MCP, branch of PR #143 "Fix game API compatibility with STS2 v0.115" (commit 2f0581d, on top of main 55e0648), MIT licence (see LICENSE).

The same changes, as one commit on top of that PR: https://github.com/lcaminon/STS2MCP/tree/claude-plays

## Local changes

- Blitz: mode in the singleplayer and multiplayer-host menus, Blitz character select (character, ascension, embark), Blitz merchant services in the shop state.
- Daily and custom run screens (character, ascension, modifiers, embark, back), run modifiers in the `run` block, victory, score, floor and time on the game-over screen.
- Co-op chest: relics read from the holders in use, each player's bid and the round shown.
- Co-op: each teammate's platform name, energy, hand and draw pile count in the party block; `wait` reports what each teammate played.
- Fast bridge (`McpMod.Fast.cs`): stable card and enemy ids, actions that wait for the game to settle and return the new state, `play_turn`, `wait`, compact text state.
- Auto mode (`McpMod.Auto.cs`): in-game button that lends the run to a waiting Claude and takes it back at once, `/api/v1/auto`, tools `auto_prepare`, `auto_wait`, `auto_release`, `auto_leave`. Opens Claude with the game if `mods/STS2_MCP.autostart` exists.
- Run history (`McpMod.RunHistory.cs`): the choices of the current run, read from the game's own history, `/api/v1/run_history`, tool `get_run_history`.
