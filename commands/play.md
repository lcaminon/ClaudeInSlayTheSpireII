---
description: Play Slay the Spire 2 from the current screen until the run ends (or the user stops you)
argument-hint: [character] [standard|blitz|daily|coop] [ascension]
allowed-tools: mcp__plugin_sts2_sts2__*, Bash, Read, Write, Edit
---

Load the `sts2-player` skill and follow its play loop, including the run journal it describes (`Logs/runs/<date>-<mode>-<character>.md` under the plugin folder). Standard solo runs use the helpers of `scripts/s2/` (read their README first). One entry per fight, written as soon as the fight ends, before the next room. At the run's end, say the journal's path and that `/sts2:review` can read it.

Request: $ARGUMENTS (empty means: continue whatever is on screen; if on the main menu, ask which character and mode before starting).

If this session is in auto mode (`/sts2:auto`), call `auto_leave` first.

Rules of engagement:
- Decide on the state returned by the last action; never act from memory of an older one. In combat send the whole turn once it is decided; after a card that draws or opens a choice, read again.
- Read a list (rewards, cards, map, shop), then send the index in a second call.
- If `state_type` is `overlay` or `unknown` twice in a row, or an action errors twice (Oizodieu's hatching is about 10 s of overlay, wait it out), stop and tell the user what the screen shows instead of guessing.
- Narrate in French, one short line per room (what you chose and why), a fuller line at boss fights and at each act end. Do not paste raw JSON.
- Never switch or delete profiles, never abandon a run, never touch settings unless the user asks.
- Lethal clearly secured: play it at once, without a detailed count. Tight turns (a kill, a threshold or your survival decided by less than 10 points, a boss turn that does not kill): slow down, write the full count in one line before acting (incoming damage, Titos/pet, block, statuses in hand, enemy HP vs Fatalité/poison), then play.
