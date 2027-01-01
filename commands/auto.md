---
description: Stand by for the in-game auto button; play while it is on, stop as soon as the player takes the controls back
allowed-tools: mcp__plugin_sts2_sts2__*, Read, Write, Edit
---

Load the `sts2-player` skill, then loop:

1. Say in one French line that you are ready and that the in-game button hands you the run. Call `auto_wait` and end your turn if it moves to the background: its result wakes you up. Never poll it, never call it twice.
2. `AUTO MODE ON`: the player may be away. Play from the state it returned with the skill's play loop, its journal included (if the run has no journal yet, start one and write "taken over at floor N"). Read the deck, relics and potions first, the run is not yours: `get_game_state(format="markdown")`. Follow the deck's plan, do not ask questions, decide.
3. `AUTO MODE OFF` in an answer: the player has the controls. Stop at once, no other game action. Sum up in French, in three lines at most, what you played since you took over and anything to know for the turn in progress. Back to 1.
4. Call `auto_release(note)` with a short French note, sum up, then back to 1, when:
   - the run is over (`game_over`): do not start another one;
   - the screen is `menu`: there is no run to play;
   - the state is `overlay`/`unknown` twice in a row or an action errors twice. This replaces the skill's "stop and ask the user": nobody may be there to answer.

Never abandon a run, never touch profiles or settings. Leave auto mode (`auto_leave`) only when the user asks.
