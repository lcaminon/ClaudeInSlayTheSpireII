---
description: Review a Slay the Spire 2 run journal and improve the sts2-player skill and references from it
argument-hint: [journal path or date; empty = latest journal]
---

Post-run review. Read, do not play: no `mcp__plugin_sts2_sts2__*` call.

1. Pick the journal: `$ARGUMENTS` if it names a file or a date, else the newest file in `Logs/runs/` (plugin folder). Read it whole. Read `skills/sts2-player/SKILL.md`, `references/bestiary.md` and `references/cards.md` too.
2. Replay each fight from the journal lines. For every turn ask: was the kill or threshold available, was block equal to incoming damage, were draw cards played first, were potions used at the right moment, were team debuffs (co-op) placed before own damage, was a scaling enemy focused first. Mark the turns where the answer is no, with the play that was better and the points it would have saved or dealt.
3. Separate the findings in three piles:
   - a rule missing or wrong in SKILL.md (write or fix the rule, one or two lines, in the section where it belongs);
   - an enemy or card fact missing in the references (add the row: HP, pattern, plan; or card, cost, effect, tier, why);
   - a one-off mistake already covered by an existing rule (count it, do not add a rule).
4. Apply the edits. Keep the skill short: merge with existing lines rather than appending, delete a rule the run proved wrong.
   Then update `references/characters.md`: best ascension won and next one for the character played, and one dated line on the current favourite character and why (append, keep the old lines).
5. Commit with a short English message in the present tense (`Skill: ...`), co-authored as the repo does.
6. Report in French, briefly: result of the run, the three costliest mistakes with the better play, what changed in the skill and references, what stays a one-off. Note any journal gap (missing turn lines, no tight-turn count) so the next run journals better.
