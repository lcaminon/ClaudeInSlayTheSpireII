---
name: sts2-player
description: Play Slay the Spire 2 through the sts2 MCP tools (STS2_MCP mod). Use whenever the user asks Claude to play, continue, or advise on a run, a fight, a card pick or a map route in Slay the Spire 2, in single player, Blitz or co-op.
---

# Playing Slay the Spire 2 through MCP

The game is driven only through the `sts2` MCP tools. Nothing is read from the screen. The full HTTP/state reference is in `mod/docs/raw-full.md` next to this plugin; read it when a state field or action is unclear.

## Play loop

1. `get_game_state` → look at `state_type`, then the block that matters for that screen.
2. Decide. Explain in one short French line.
3. One action tool call. Then back to 1. Never chain actions on a stale state.
4. Combat: after each `combat_play_card`, re-read. Enemy `intent` and your `energy`/`block` change with every card.
5. `end_turn` only when no useful card is playable (or playing more would hurt).

Stop and ask the user when: `state_type` is `overlay`/`unknown` twice in a row, an action errors twice, a potion or relic prompt is ambiguous, or the run is about to end (boss death imminent, no outs).

## Screen cheatsheet

| state_type | Tools |
|---|---|
| `menu` | `menu_select(option[, seed])`. Mode submenu options: `standard`, `daily`, `blitz`, `custom`, `back`. |
| `monster`/`elite`/`boss` | `combat_play_card(card_index, target)`, `use_potion(slot, target)`, `combat_end_turn`. `target` is an `entity_id` like `JAW_WORM_0`. |
| `hand_select` | `combat_select_card`, `combat_confirm_selection` |
| `rewards` | `rewards_claim(reward_index)`, `proceed_to_map` |
| `card_reward` | `rewards_pick_card(card_index)`, `rewards_skip_card` |
| `map` | `map_choose_node(node_index)` from `next_options` |
| `event` | `event_choose_option(option_index)`, `event_advance_dialogue` while `in_dialogue` |
| `rest_site` | `rest_choose_option(option_index)`, `proceed_to_map` |
| `shop`/`fake_merchant` | `shop_purchase(item_index)`, `proceed_to_map` |
| `treasure` | `treasure_claim_relic(index)`, `proceed_to_map` |
| `card_select` | `deck_select_card`, `deck_confirm_selection`, `deck_cancel_selection` |
| `bundle_select` | `bundle_select`, `bundle_confirm_selection`, `bundle_cancel_selection` |
| `relic_select` | `relic_select(index)`, `relic_skip` |
| `crystal_sphere` | `crystal_sphere_set_tool`, `crystal_sphere_click_cell`, `crystal_sphere_proceed` |
| `game_over` | `menu_select("main_menu")` |

Co-op: same tools prefixed `mp_` (`mp_get_game_state`, `mp_combat_play_card`, `mp_map_vote`...). `mp_combat_end_turn` is a vote; `mp_combat_undo_end_turn` retracts it. Wait for the host/partner when the state says the action is not yours.

## Strategy (default, adjust to the character)

Combat, every turn:
- Count incoming damage from enemy intents. Block only what is needed; spare energy goes to damage.
- Kill order: the enemy that dies this turn first, else the one with the most dangerous intent (buffs, big attacks, summons).
- Use potions freely in elite and boss fights; a potion unused at the run's end was wasted.
- Below 40 % HP against a non-trivial fight, prioritise survival over tempo.

Deck building:
- Acts 1–2: take damage and scaling (strength, dexterity, draw, energy). Early attacks that hit hard matter more than defensive cards.
- Keep the deck thin: skip a mediocre card rather than dilute; remove Strikes and Defends when a shop offers it cheaply.
- Upgrade priority: cards played every fight, cost reducers, key scaling cards.
- Never take a card that only works with a combo you do not have yet unless you are in act 3 with the combo in hand.

Map:
- Act 1: elites when HP > 70 % and the deck can deal damage; otherwise fights and `?` rooms.
- Always path through a rest site before the boss; use it to upgrade if HP > 60 %, rest otherwise.
- Shops are good when gold > 150 or a card removal is needed.

Blitz: no map and no gold. The opening pick of 15 cards shapes the whole run: choose a coherent package (one damage plan, one defence plan), not the strongest card in isolation. Fewer rooms means fewer fixes later: avoid speculative picks.

## Narration

French, one line per room, more at bosses and act ends. Numbers and names in the game's language. No raw JSON in the chat; summarise the relevant parts of the state when explaining a choice.
