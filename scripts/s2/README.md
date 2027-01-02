# s2: command-line helpers for the mod's HTTP bridge

Faster than the MCP tools for a whole run: several actions in one call, a compact state, an automatic trace of every fight. Git Bash, Python 3 and the running game are needed. All the files they write go to `Logs/` (git-ignored).

## Before a run

```bash
echo "D:/<plugin folder>/Logs/runs/2027-01-02-standard-soldat-de-fer-a9.md" > Logs/journal   # absolute path, drive letter
```

Create that journal first (header: date, mode, character, ascension). The trace goes next to it, `<journal>.trace.txt`: one line per `p` or `pot` sent in a fight (HP, block, energy, stars, orbs, piles, powers, pets, potions, hand, enemies, intents, plays). Not in it: picks in a list, `toss`, relic counters, damage per card.

Names: `<date>-<mode>-<character>-a<n>.md`, `-2` for a second try the same day. Rewrite `Logs/journal` before every run: a stale one sends the new trace into the old run. It also resets the descriptions already shown (`First seen:`).

## Commands

`bash scripts/s2/s2 <cmd> [<cmd>...]`: runs the commands in order, prints the last state, stops at the first error. Quote each command that has an argument. Add `J="text"` in front to append a line to the journal.

| Command | Effect |
|---|---|
| `state` / `full` | compact state / every description (relics, powers, and in a fight the three piles) |
| `map` | the act's boss and the whole map, `type(column)>columns reachable` |
| `"node n <type>"` | goes to option n of the `state` list; refused when the type differs (`monster`, `elite`, `shop`, `rest`, `treasure`, `unknown`, `boss`, `ancient`) |
| `"p c5@0 c4 pot1@0 end"` | plays cards by uid and potions by slot; `@n` is the nth living enemy, from 0, or its full id; `end` ends the turn; `+` anywhere lets the whole call continue after a draw |
| `"pot n"`, `"pot n@0"`, `"toss n"` | potion outside `p`, throw one away |
| `"claim n"`, `"pick n"`, `skip` | reward (a card reward opens its list: read it, then pick) |
| `"event n"`, `talk` | event option, next line of an Ancient's dialogue. An event or an Ancient is left by its own option (Poursuivre, usually `event 0`), not by `go` |
| `"rest n"`, `"card n"`, `ok`, `cancel` | rest option; pick in a card list (forge, removal, discard), confirm |
| `"hand n"`, `handok` | pick in the hand (Virilité, Goutte de folie); the list shrinks after each pick |
| `"buy n"`, `"chest 0"`, `"relic n"`, `skiprelic`, `"bundle n"`, `bundleok`, `bundlecancel` | shop, chest, relic and bundle choices |
| `"tool big"`, `"xy x y"`, `xygo` | crystal sphere: tool (`big` or `small`), cell, leave |
| `go` | leaves the room (shop, chest, rest, rewards) |
| `"menu x"` | menu option |
| `"wait change"` | waits for `idle`, `change`, `screen` or `my_turn` |

`bash scripts/s2/e "c5@0 c4 end"`: `p`, then waits until two reads agree and prints the fight and the new descriptions. The one to use in combat.

`bash scripts/s2/w "Armement" "Brasier"`: base and upgraded text of cards, from the mod's wiki.

## Waits

`e`, `state` and `node` wait by themselves. Elsewhere, between two commands: 1.5 to 2 s after `claim`, `pick`, `buy`, `go`, `ok`; 2.5 s after a forge; 5 to 7 s after entering a fight, 7 s for an Ancient. `node` to a chest waits 10 s without reading the state: reading it earlier froze the room. A `?` that turns out to be a chest is not protected.

With a frozen screen, no command does Save & Quit during a run: ask Loïc, then `menu continue`.

## Traps

- Read the list, then send the index, in two calls: an index guessed from an earlier list cost a kill, a relic and two rooms.
- A card that draws, or opens a choice, stops the chain: the later plays were not sent.
- Play Ivresse du combat last of the draw cards (no draw after it), before everything else.
- A multiple pick (`"card 0" "card 2"`) may close alone: send `ok` only if `state` still says `card_select`.
- `state` can show the fight for an instant after the kill: read it again before claiming.

## Start, end, quit

- New run: `menu singleplayer`, `menu standard`, `menu <ID>` (listed by `state`, one word: `IRONCLAD`, `SILENT`...), `menu ascension:<n>`, check `Ascension: n / max n` in the state, write `Logs/journal`, `menu embark`, wait 9 s, check the ascension again.
- After a win: `go`, then `event 0` three times about 5 s apart (L'Architecte), `game_over` (score and time), `menu main_menu`. After a loss `game_over` comes at once. Lost for certain: count both ways, then tell Loïc before the last turn.
- Quit: main menu only, `menu quit` then `menu oui` (the connection reset is normal). Start: `cmd //c start "" steam://rungameid/2868840`, then repeat `state` until `Menu: main` (`NO BRIDGE` while it loads).
- With auto start on (`mod.ps1 status`), the game also opens a second Claude terminal. It only waits for the in-game button. An action refused with "lent this run to another Claude session": stop and tell Loïc.
