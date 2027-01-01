---
description: Play Slay the Spire 2 from the current screen until the run ends (or the user stops you)
argument-hint: [character] [standard|blitz|daily|coop] [ascension]
allowed-tools: mcp__plugin_sts2_sts2__*, Read, Write, Edit
---

Load the `sts2-player` skill and follow its play loop, including the run journal it describes (`Logs/runs/<date>-<mode>-<character>.md` under the plugin folder): one entry per fight, written as soon as the fight ends, before the next room. At the run's end, say the journal's path and that `/sts2:review` can read it.

Request: $ARGUMENTS (empty means: continue whatever is on screen; if on the main menu, ask which character and mode before starting).

If this session is in auto mode (`/sts2:auto`), call `auto_leave` first.

Rules of engagement:
- Read the state with `get_game_state` before every decision; never act from memory of a previous state.
- One action per tool call, then re-read. In combat, stop and re-read after every card.
- If `state_type` is `overlay` or `unknown` twice in a row, or an action errors twice, stop and tell the user what the screen shows instead of guessing.
- Narrate in French, one short line per room (what you chose and why), a fuller line at boss fights and at each act end. Do not paste raw JSON.
- Never switch or delete profiles, never abandon a run, never touch settings unless the user asks.
- Tight turns (a kill, a threshold or your survival decided by less than 10 points, any boss turn): slow down, write the full count in one line before acting (incoming damage, Titos/pet, block, statuses in hand, enemy HP vs Fatalité/poison), then play.
