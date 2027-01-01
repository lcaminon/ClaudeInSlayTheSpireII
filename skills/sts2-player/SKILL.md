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

Pacing: the mod queues actions, so a state read right after an action is stale. Pause ~1.5 s between cards (so the user can follow on screen), ~5 s after `combat_end_turn` and ~3 s after a screen change, then re-read. Play cards right to left when chaining several from one state; cards that add cards to the hand (Surins...) append at the end, re-read after them.

After every fight: a short report in French — what happened, the turns that could have been played better (over-block, missed kill threshold, unused draw/poison), and the rule applied to the next fight.

Before a fight against an enemy you do not know, or a card pick, read `references/bestiary.md` and `references/cards.md` (next to this file): known patterns, plans, card tiers. After each run, add what was learned there (new enemy, new card, corrected tier).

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
| `shop`/`fake_merchant` | `shop_purchase(item_index)`, `proceed_to_map`. Blitz shop (`is_blitz`): free services limited by `choices_remaining`. Loop: pick → if the state becomes `rewards`/`card_select`, resolve it (claim, pick card, confirm) → re-read, you are back in the shop → pick again, until `choices_remaining` is 0. Only then `proceed_to_map`: it closes the shop for good and starts the elite. |
| `treasure` | `treasure_claim_relic(0)` once per relic listed (the list shrinks, always index 0), then `proceed_to_map`. Every relic in the chest is yours. |
| `card_select` | `deck_select_card`, `deck_confirm_selection`, `deck_cancel_selection`. A pick of N cards auto-confirms after the Nth select; a single pick shows a preview to confirm. |
| `bundle_select` | `bundle_select`, `bundle_confirm_selection`, `bundle_cancel_selection` |
| `relic_select` | `relic_select(index)`, `relic_skip` |
| `crystal_sphere` | `crystal_sphere_set_tool`, `crystal_sphere_click_cell`, `crystal_sphere_proceed` |
| `game_over` | `menu_select("main_menu")` |

Co-op house rule (Loïc): if a "Scandale" is offered (card, relic or event reward), take it, whatever the alternatives.

Co-op: same tools prefixed `mp_` (`mp_get_game_state`, `mp_combat_play_card`, `mp_map_vote`...). `mp_combat_end_turn` is a vote; `mp_combat_undo_end_turn` retracts it. Wait for the host/partner when the state says the action is not yours.

## Strategy (default, adjust to the character)

Combat, every turn, in this order:
1. Draw first: play cards that draw (Lancer de couteau, Salto arrière, Réflexes...) before spending the rest of the energy, so the choice is made on the full hand.
2. Kill or threshold: can the enemy die this turn, or cross a threshold (Murène de l'effroi is stunned when passing 75 HP)? If yes, that comes before any block.
3. Enemy intent is a buff or debuff: attack with everything, poison included. Zero block.
4. Block = incoming damage, never more. Over-blocking is a wasted attack. Spare energy goes to damage.
5. Against an enemy that scales each cycle (Vigueur, Force), perfect block every turn loses: accept small hits to keep dealing damage.
6. Poison early in long fights (elites, bosses): 4 poison on turn 1 is 10 damage for free.
7. Kill order: the enemy that dies this turn first, else the one that scales fastest (highest Ritual/Strength gain per turn), from turn 1. Never split damage between two enemies.
7b. Random-target effects (lightning orbs, Activation double...) only when one enemy is left, or to finish one.
8. Potions: use them freely in elite and boss fights, and before the turn becomes desperate; a potion unused at the run's end was wasted.
9. Below 40 % HP against a non-trivial fight, prioritise survival over tempo, within rules 2–4.

10. Death effects: an enemy whose status says it hurts you when it dies (Géant de la Cascade: Éruption de vapeur, grows every turn, hits at the end of your next turn as an attack, blockable) is not dead when its HP hit 0: it becomes invulnerable for one turn and explodes. Kill it only with HP + block in hand above that number, or hold the kill and block. Putrilimaces (Affamé): each kill stuns the others and gives them +4 Force, so kill one per turn and use the stun turns to hit.

Mod pitfalls: enemy ids are renumbered after a death (`X_1` becomes `X_0`), re-read the state after every kill before targeting. Displayed card damage includes your Weak but not the enemy's Vulnerable. `rewards_claim` on a card reward opens `card_reward`, on a relic/potion it is immediate; the list shrinks after each claim, so claim index 0 repeatedly. `Coup de boule`'s `card_select` lists the discard pile only. An enemy death effect can leave the enemy alive with huge HP for one turn (`999999999`): that is the death blow, not a bug.

Card-specific traps: "Ma vie pour toi" (Titos) only absorbs damage up to Titos's own HP, at 1 HP it is almost nothing.

Deck building:
- Acts 1–2: take damage and scaling (strength, dexterity, draw, energy). Early attacks that hit hard matter more than defensive cards.
- Keep the deck thin: skip a mediocre card rather than dilute; remove Strikes and Defends when a shop offers it cheaply.
- Upgrade priority: cards played every fight, cost reducers, key scaling cards.
- Never take a card that only works with a combo you do not have yet unless you are in act 3 with the combo in hand.

Map:
- Act 1: elites when HP > 70 % and the deck can deal damage; otherwise fights and `?` rooms.
- Always path through a rest site before the boss; use it to upgrade if HP > 60 %, rest otherwise.
- Shops are good when gold > 150 or a card removal is needed.

Blitz: no map and no gold; rooms chain automatically after `proceed_to_map`. Neow offers 3 picks from 15: choose a coherent package (one damage plan, one defence plan), not the strongest card in isolation. Priority: reliable targeted damage, then draw, then passive block (ice orbs, block-on-play). Never an energy card (Supercritique, TURBO) without card draw behind it: it stays in hand. Single-target damage beats random-target damage, the first fights have two enemies. Fewer rooms means fewer fixes later: avoid speculative picks. At the Blitz merchant (3 free services), prefer what raises the deck's power now — upgrades, upgraded card reward, relic — over removing a Strike: the run is too short for a thin deck to pay off. The elite comes right after the merchant: arrive with damage, not only block.

Blitz character select (`menu_screen: blitz_character_select`): `menu_select(<character id>)`, optional `menu_select("ascension:<n>")` (0 to `max_ascension`), then `menu_select("embark")`. `ascension` in the state is the one that will be used.

## Narration

French, one line per room, more at bosses and act ends. Numbers and names in the game's language. No raw JSON in the chat; summarise the relevant parts of the state when explaining a choice.
