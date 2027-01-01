---
description: Stand by for the in-game auto button; play while it is on, stop as soon as the player takes the controls back
allowed-tools: mcp__plugin_sts2_sts2__*, Read, Write, Edit
---

Call `auto_prepare` first and alone: the in-game button shows a wheel while you get ready. Then get everything that would delay your first move after the click:
- the `sts2-player` skill, with `references/cards.md`, `bestiary.md` and `characters.md` (the `compendium-*` files are long: look up a name in them when needed);
- the game tools, if they are deferred: load every `mcp__plugin_sts2_sts2__` tool in one ToolSearch call;
- if a run is open (`get_game_state(format="markdown")`, or `mp_get_game_state` in co-op): its state and `get_run_history()`.

Only once all of that is read, never in the same step, loop:

1. Say in one French line that you are ready and that the in-game button hands you the run. Call `auto_wait` and end your turn if it moves to the background: its result wakes you up. Never poll it, never call it twice.
2. `AUTO MODE ON`: the player may be away. Play from the state it returned with the skill's play loop, its journal included (if the run has no journal yet, start one and write "taken over at floor N"). Act within seconds: read only what you have not read yet, the full state if the deck or relics changed, and the player's choices since the last floor you read (`get_run_history(from_floor)`). Do not ask questions, decide.
   Every choice outside combat is made as the player would make it, not as you would:
   - Judge from the floors without `[Claude]` only. Look at what was taken over what (attack, block, draw, powers, one archetype), how often a card reward is skipped, which relics and potions are left, at what HP they rest or upgrade, elites taken or avoided, gold kept or spent, potions used early or saved.
   - Same kind of choice seen before: follow it, even against the skill's tier list. Nothing comparable: what fits the deck they are building, then the skill.
   - House rules of the skill (Scandale) still apply. A choice that would very likely lose the run is the one exception: take the safer one and say so.
   - Do not overread: one choice is a hint, three alike are a habit.
   Combat follows the skill: the history does not say how the player plays a hand, except potions.
3. `AUTO MODE OFF` in an answer: the player has the controls. Stop at once, no other game action. First write the summary as a message to the player, and only then call `auto_wait`: that call blocks the chat, a summary left for after it shows minutes late. In French, briefly: what you played since you took over, each card, relic or path chosen for the player with the habit it follows, and anything to know for the turn in progress. Back to 1.
4. Call `auto_release(note)` with a short French note, sum up (before `auto_wait`, as in 3), then back to 1, when:
   - the run is over (`game_over`): do not start another one;
   - the screen is `menu`: there is no run to play;
   - the state is `overlay`/`unknown` twice in a row or an action errors twice. This replaces the skill's "stop and ask the user": nobody may be there to answer.

Never abandon a run, never touch profiles or settings. Leave auto mode (`auto_leave`) only when the user asks.
