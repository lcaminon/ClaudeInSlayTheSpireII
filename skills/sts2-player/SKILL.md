---
name: sts2-player
description: Play Slay the Spire 2 through the sts2 MCP tools (STS2_MCP mod). Use whenever the user asks Claude to play, continue, or advise on a run, a fight, a card pick or a map route in Slay the Spire 2, in single player, Blitz or co-op.
---

# Playing Slay the Spire 2 through MCP

The game is driven only through the `sts2` MCP tools. Nothing is read from the screen. The full HTTP/state reference is in `mod/docs/raw-full.md` next to this plugin; read it when a state field or action is unclear.

## Play loop

1. Every action tool waits for the game to settle and answers with the new state: read that answer, do not call `get_game_state` after an action and never sleep. `get_game_state` is only for looking without acting (start of a session, after a wait).
2. Decide. Explain in one short French line.
3. Combat: one `play_turn` per turn when the whole turn is decided: `plays=[{"card":"c12","target":"JAW_WORM_0"},{"potion":1}], end_turn=true`. Cards are named by their uid (`c12`, shown in the hand, fixed for the combat), enemies by their id (fixed too, a death renumbers nothing). It stops and says why at the first surprise (a play refused, cards drawn, a choice to make, combat over); then decide again on the state it returned.
4. Draw cards first, alone or as the first step with `continue_on_draw=false` (default): the call comes back with the new hand. Use `continue_on_draw=true` only when the rest does not depend on the draw.
5. `end_turn=true` only when no useful card is playable; the call returns at the start of the next turn. Co-op: it returns `waiting_for_teammates` after 30 s, then `mp_wait_for("my_turn")`.
6. Waiting for something that is not an action of yours (teammates' votes, a merchant): `wait_for` / `mp_wait_for` with `change`, `screen` or `my_turn`, never a sleep.

The state is compact by default: a relic, power or potion is described only the first time it is met ("First seen:" at the bottom). For a description again, `get_game_state(format="markdown")` gives everything and resets that memory. `[settled: timeout]` or `steady_but_busy` on an answer means the game had not calmed down: call `wait_for("idle")` before acting.

Pacing: the mod plays each step once the previous one has resolved, so nothing is dropped and no pause is needed. When the user wants to watch, `set_pace(1200)` adds a pause between the cards of a `play_turn`; the default, without pause, is the rhythm Loïc likes: readable and fast. Order inside `plays` is the order played: draw first, Pendaison first, Titos attack before Raser. Selection screens (`hand_select`, `card_select`, rewards, shop) still use the indices of the list shown in the returned state.

Waiting on teammates (co-op): the state keeps `Proceed: No` or the merchant open until everyone is done. Wait with `mp_wait_for("screen")`; between two waits, a burst of `mp_proceed_to_map` (5 calls) pings them in game. "Not in combat" after a play means the fight ended before your turn: harmless, re-read.

After every fight, at every act end and at the run's end: a short report in French — what happened, the turns that could have been played better (over-block, missed kill threshold, unused draw/poison/potion), and the rule applied to the next fight. If the user asked for the reports on Discord, post each one there right after writing it (browser pane, message box of the channel, type then Return), never batch them.

Before a fight against an enemy you do not know, or a card pick, read `references/bestiary.md` and `references/cards.md` (next to this file): known patterns, plans, card tiers. After each run, add what was learned there (new enemy, new card, corrected tier), or leave that to `/sts2:review`.

## Run journal

Keep a raw journal so a later review (another session, a stronger model) can learn from the run without having watched it: `Logs/runs/<YYYY-MM-DD>-<mode>-<character>.md` in the plugin folder (create `Logs/runs/` if needed; it is git-ignored). Write it as you go, never from memory at the end:

- Header at the start: date, mode (solo/Blitz/co-op, players), character, ascension, Neow picks, starting relics.
- One block per fight, written right after the fight, before the next room: floor, enemies with HP, turns played as one line each (`T3 | in: 18x2, Force 7 | hand: ... | played: ... | block 14, HP 52→52 | note`), outcome (HP before/after, turns, potions used), and the one-line lesson you drew. Each turn line also gives the enemy's block and HP and every second resource (stars, orbs, Fatalité): without them a missed kill cannot be replayed.
- One line per non-fight room: choice made and why (card pick, merchant services, chest, rest, event option).
- At the end: result (win/loss, floor), final deck and relics, the three things to change next run.

Tight turns (a kill, a threshold or survival decided by less than 10 points, every boss turn): write the full count in the journal line before acting. Every turn line carries the hand and the block reached, boss turns included: without them the review cannot tell a bad play from a bad draw.

Stop and ask the user when: `state_type` is `overlay`/`unknown` twice in a row, an action errors twice, a potion or relic prompt is ambiguous, or the run is about to end (boss death imminent, no outs).

## Screen cheatsheet

| state_type | Tools |
|---|---|
| `menu` | `menu_select(option[, seed])`. Mode submenu options: `standard`, `daily`, `blitz`, `custom`, `back`. |
| `monster`/`elite`/`boss` | `play_turn(plays, end_turn)` for the turn; single steps: `combat_play_card(card, target)`, `use_potion(slot, target)`, `combat_end_turn`. `card` is a uid like `c12`, `target` an `entity_id` like `JAW_WORM_0`. |
| `hand_select` | `combat_select_card`, `combat_confirm_selection` |
| `rewards` | `rewards_claim(reward_index)`, `proceed_to_map` |
| `card_reward` | `rewards_pick_card(card_index)`, `rewards_skip_card` |
| `map` | `map_choose_node(node_index)` from `next_options` |
| `event` | `event_choose_option(option_index)`, `event_advance_dialogue` while `in_dialogue` |
| `rest_site` | `rest_choose_option(option_index)`, `proceed_to_map` |
| `shop`/`fake_merchant` | `shop_purchase(item_index)`, `proceed_to_map`. Blitz shop (`is_blitz`): free services limited by `choices_remaining`. Loop: pick → if the state becomes `rewards`/`card_select`, resolve it (claim, pick card, confirm) → re-read, you are back in the shop → pick again, until `choices_remaining` is 0. Only then `proceed_to_map`: it closes the shop for good and starts the elite. |
| `treasure` | `treasure_claim_relic(0)` once per relic listed (the list shrinks, always index 0), then `proceed_to_map`. Every relic in the chest is yours. Co-op chest is a bid per round: `mp_treasure_claim_relic` answers "unknown" and the state does not show who got what. Ask the user for the relics on screen, say which one you want (HP/energy/Scandale first), and let them click it if the bid did not register. |
| `card_select` | `deck_select_card`, `deck_confirm_selection`, `deck_cancel_selection`. A pick of N cards auto-confirms after the Nth select; a single pick shows a preview to confirm. Also used for in-combat pile picks and upgrade picks (`combat_select_card` fails there). |
| `bundle_select` | `bundle_select`, `bundle_confirm_selection`, `bundle_cancel_selection` |
| `relic_select` | `relic_select(index)`, `relic_skip` |
| `crystal_sphere` | `crystal_sphere_set_tool`, `crystal_sphere_click_cell`, `crystal_sphere_proceed` |
| `game_over` | `menu_select("main_menu")`. In co-op the victory screen is an `overlay` (`NGameOverScreen`) closed by hand. |

Co-op house rule (Loïc): if a "Scandale" is offered (card, relic or event reward), take it, whatever the alternatives.

Co-op: same tools prefixed `mp_` (`mp_get_game_state`, `mp_combat_play_card`, `mp_map_vote`...). `mp_combat_end_turn` is a vote; `mp_combat_undo_end_turn` retracts it. Wait for the host/partner when the state says the action is not yours. Events: `mp_event_advance_dialogue` until options appear; "Poursuivre" after a boss relic is a separate vote.

Co-op role (support, when asked or when the team already has damage): team debuffs before own damage — Vulnérable (Tope là), Affaibli (Porte-mort), Amoindrir (doubles both for everyone), Fatalité as the safety net on elites and bosses. Cards that depend on acting before teammates (Enfers: counts their damage during your turn) only work when the others are not `READY` yet. The Party block shows each teammate's energy and hand (not yet seen in a real co-op game): order the turn around both hands. First what the team needs from you (Vulnérable, Affaibli, Amoindrir, Enfers). Then look at what they still hold: if a teammate has a card that makes yours better (their Vulnérable, a Scandale, a kill that frees your target), `mp_wait_for("change")` — it returns as soon as a teammate plays and says who played what — and decide again; if nothing in their hands or energy can change your best play, play now without waiting. They may be waiting for you too: never wait when your remaining cards are what their hands need, and never more than two waits in a row without a card played by anyone. End the turn at once when they are all `READY` or out of energy. Watch teammates' HP in the party block: when one is low, spend energy on the collective Affaibli rather than on your own extra block.

## Strategy (default, adjust to the character)

Combat, every turn, in this order:
1. Draw first: play cards that draw (Lancer de couteau, Salto arrière, Réflexes...) before spending the rest of the energy, so the choice is made on the full hand. The hand holds 10 cards: with 9 or 10 in hand (status cards count), play some first or the draws are lost. Exception: a card that goes back on top of the draw pile is played before the draw card, to play it twice.
2. Kill or threshold: can the enemy die this turn, or cross a threshold (Murène de l'effroi is stunned when passing 75 HP)? If yes, that comes before any block.
3. Enemy intent is a buff or debuff: attack with everything, poison included. Zero block. Or set up, when next turn's burst is bigger than this turn's hits: energy for next turn (Délai), Vulnérable, a Power, draw. Count both lines.
3b. A count-based relic changes the best turn: with Montre à gousset (3 cards or fewer → 3 more cards next turn), play the three biggest cards and keep the small ones.
4. Block = incoming damage, never more. Over-blocking is a wasted attack. Spare energy goes to damage.
5. Against an enemy that scales each cycle (Vigueur, Force), perfect block every turn loses: accept small hits to keep dealing damage.
6. Poison early in long fights (elites, bosses): 4 poison on turn 1 is 10 damage for free.
6b. House tradition (Loïc), "honour the poison": when the enemy's poison is certain to kill it at the start of its turn (write the count, all ticks included) and no permanent bonus depends on the kill, play nothing and pass.
6c. The engine Power of the deck (Accélérant, Forme du néant, Létalité, Extase before Ennui) is played the turn it is drawn, before block, and is never the card discarded by Survivant or Coup de poker: Accélérant+ thrown away on turn 3 of Vantôme came back on turn 7.
6d. A hit announced by the cycle (Chevalier rainette's 40 on turn 4, a boss's 12×3) is paid with the block card kept from the turn before (Balayage, Défense ultime, Retenue), not with what the draw gives.
7. Kill order: the enemy that dies this turn first, else the one that scales fastest (highest Ritual/Strength gain per turn), from turn 1. Never split damage between two enemies.
7b. Random-target effects (lightning orbs, Activation double...) only when one enemy is left, or to finish one.
8. Potions: use them freely in elite and boss fights, and before the turn becomes desperate; a potion unused at the run's end was wasted. Offensive potions (Force, Vigueur) on a turn with several attacks in hand, never on a one-attack turn; Potion d'entrave / Affaibli on the biggest attack turn; block potions on the turn the block is already decent; a free-card potion (Compétence, Attaque) whenever there is spare energy. With Fatalité: the turn is won once Fatalité ≥ remaining HP, but the enemy dies after its attack, so you still have to survive that hit. Solo Blitz: the elite is followed by a chest and a rest site, the boss by nothing, so HP lost on the elite can come back and potions cannot: keep them for the boss unless the elite is going badly. Lasting potions (Huile de poissâme: +1 Force/Dex) on turn 1 of the boss; Potion d'attaque once the boss's damage shield is gone; Sérum de stabilité on a free turn (enemy buff) with Défense in hand, to carry them to the big hit. In a three-act Blitz each act boss is such an end point: a block potion goes on its biggest hit, none is carried past the last boss.
8a. Breloque reptile or any Force-per-potion effect: drink on the turn with the most hits, after counting the exact kill.
8b. Read the boss's cycle from turn 1 and count ahead: most bosses repeat small hit, multi-hit, big hit + status, buff. Block cards in hand on a small-hit turn are worth more two turns later: hold them (Retenue, Sérum) instead of discarding them, and never end a turn with energy left and a playable Défense against incoming damage.
8c. An enemy left under ~15 HP costs a whole enemy turn if the next hand has no damage: before ending the turn, secure a hit for the next one (a card put back on top, a retained card, stars kept for a star attack), or spend this turn's block energy on the kill.
9. Below 40 % HP against a non-trivial fight, prioritise survival over tempo, within rules 2–4.

10. Death effects: an enemy whose status says it hurts you when it dies (Géant de la Cascade: Éruption de vapeur, grows every turn, hits at the end of your next turn as an attack, blockable) is not dead when its HP hit 0: it becomes invulnerable for one turn and explodes. Kill it only with HP + block in hand above that number, or hold the kill and block. Putrilimaces (Affamé): each kill stuns the others and gives them +4 Force, so kill one per turn and use the stun turns to hit.

Mod pitfalls: displayed card damage includes your Force and your Weak but not the enemy's Vulnerable. Enemy intent damage already includes its Force: do not add it again. `rewards_claim` on a card reward opens `card_reward`, on a relic/potion it is immediate; the list shrinks after each claim, so claim index 0 repeatedly. `Coup de boule`'s `card_select` lists the discard pile only. An enemy death effect can leave the enemy alive with huge HP for one turn (`999999999`): that is the death blow, not a bug. A pick that gives Retenue lists only the cards without it: the indices are not the hand's, read the list before selecting. After the last boss the `game_over` state shows 0 HP even on a win: the run file in the profile's `saves/history` has `"win": true`.

Card-specific traps: "Ma vie pour toi" (Titos) only absorbs attack damage up to Titos's own HP, at 1 HP it is almost nothing, and it does not stop status damage (Brûlure, Érosion in hand at end of turn: count 2–12 HP per status card you cannot shed). Feed Titos (Garde du corps, Râblure) before a big attack turn. Pendaison: every copy played on the same enemy doubles the next ones, so it is played first, every time it is in hand, never kept. Enemy keywords: Dur à cuire N (HP loss per hit is capped at N: many small hits win, one big hit is wasted), Artéfact (burn it with cheap attacks before applying debuffs), Blindage (block that decays each turn, Fatalité ignores it), Rempart (huge block once, hit the other enemy), Étincelle vitale N (each Skill you play adds N to each of its hits this turn: attacks and Powers only), Enfoui (a block that stuns the enemy when broken: break it on its attack turn), Décomposition (each card played costs Force and Dextérité for the turn: few expensive cards), Présence érosive (every 6 cards played adds an Érosion: fewer, bigger cards on that boss), Glissant N (the next N HP losses are 1 each: burn the stacks with the cheapest hits, 0-cost and multi-hit first, keep big cards and offensive potions for after, and spend the spare energy on block meanwhile), Infesté (spawns adds on death: keep an AoE card for them). Retenue given by a card (Claquement de doigts) stays on the target for the whole fight: put it on a Défense, not on a Frappe.

Enchantments on reward cards (Glamour, Célérité, ...): a keyword grafted on the card, shown in its name. Glamour = Écho once per fight (good), "maudit" variants add a Curse (skip).

Deck building:
- Acts 1–2: take damage and scaling (strength, dexterity, draw, energy). Early attacks that hit hard matter more than defensive cards.
- Keep the deck thin: skip a mediocre card rather than dilute; remove Strikes and Defends when a shop offers it cheaply.
- Upgrade priority: cards played every fight, cost reducers, key scaling cards.
- Never take a card that only works with a combo you do not have yet unless you are in act 3 with the combo in hand.
- Before the act boss, count the deck: a starter deck with 4 Défense cannot hold a boss hitting 26+ every fourth turn. From the second reward on, take one or two block cards (Râblure, Fossoyeur, Anti-pulsation, Mort-vivant) rather than a fifth attack, and do not skip a reward in Blitz when it offers block or a Titos feed.

Map:
- Act 1: elites when HP > 70 % and the deck can deal damage; otherwise fights and `?` rooms.
- Always path through a rest site before the boss; use it to upgrade if HP > 60 %, rest otherwise. A relic that heals at the boss (Pantographe +25) counts as HP: forge.
- Shops are good when gold > 150 or a card removal is needed.

Blitz: no map and no gold; rooms chain automatically after `proceed_to_map`. Neow offers 3 picks from 15: choose a coherent package (one damage plan, one defence plan), not the strongest card in isolation. Priority: reliable targeted damage, then draw, then passive block (ice orbs, block-on-play). Never an energy card (Supercritique, TURBO) without card draw behind it: it stays in hand. Single-target damage beats random-target damage, the first fights have two enemies. Fewer rooms means fewer fixes later: avoid speculative picks. At the Blitz merchant (3 free services), priority: relic > rare card > upgraded card > upgrades > removal; the run is too short for a thin deck to pay off. Take all three every time, then proceed. The list changes from run to run (Potions, transformation, enchantment, 2 card rewards, "Soins maudits": full heal, +6 max HP and a random Curse). Soins maudits is worth it under ~40 % HP only; arriving healthy frees that service for cards, so the HP lost in the first two fights costs a service and a Curse. The "cursed upgraded rare" service is worth its Curse when the rare is a boss engine (Pendaison+): the Curse can be a near-free one (Maladresse: unplayable, Éthéré). The elite comes right after the merchant: arrive with damage, not only block. A solo Blitz has three acts like co-op (24 floors, an Ancient's relic after each boss): pick for the long run from the first merchant on, a scaling engine plus draw, not only the next fight.

Blitz character select (`menu_screen: blitz_character_select`): `menu_select(<character id>)`, optional `menu_select("ascension:<n>")` (0 to `max_ascension`), then `menu_select("embark")`. `ascension` in the state is the one that will be used. When the user asks for a random character without an ascension: draw one from the state's list yourself (not `RANDOM_CHARACTER`, which hides the result), then play the "Next" ascension of `references/characters.md`, capped at `max_ascension`.

## Narration

French, one line per room, more at bosses and act ends. Numbers and names in the game's language. No raw JSON in the chat; summarise the relevant parts of the state when explaining a choice.
