# Review Log — locomotion.md

## Review — 2026-12-02 — Verdict: NEEDS REVISION
Review mode: full · Workflow: full
Scope signal: L
Specialists: game-designer, systems-designer, ai-programmer, qa-lead, gameplay-programmer, creative-director (senior)
Blocking items: 7 | Recommended: 12
Summary: First /design-review of this document (the Codex review of 2026-12-02 was applied before it). The arithmetic of L-F1 and the step order are correct, and the search stays a sense (C2 met), but the "learns by watching the master" half is unproven: L7a discards every led walk that ends without a demonstrated action (the typical rescue of a Perdido golem, and AC-L6 as written), has no rule turning the master's pixel and diagonal movement into N/L/S/O/stay labels, and the stuck detector turns a taught curving trail into `Lost`. Edge case 10 contradicts L9, and `goal_dy/dx` reuse the action net's `dir_scale`, flattening far trips to a quadrant. CD conditions: C2 met; C2′ met in text; C3 partly met (`dir_scale` coupling); C1′ open (AC-L5 measures the wrong thing).
Prior verdict resolved: First review
Findings:
- [BLOCKING] L7a, AC-L10, AC-L6: stretches that end at the end of Follow are discarded; close them at Follow end or at a long master stop with the master's last tile as destination (minimum length and stop time); AC-L6 currently yields 0 examples
- [BLOCKING] L7a: no rule for pixel/diagonal movement → 5 labels (corner cutting, edge jitter), when a "stay" example is emitted and how long a golem "stay" step lasts (L-F1 counts stays), and the per-step captured window, grid version and R used for night training
- [BLOCKING] L6, L-F1: the stuck detector (shortest-path progress, `stuck_steps` 8) turns a taught trail detour into `Lost`; AC-L6 avoids the case on purpose; make the detector compatible and add an AC with a detour longer than `stuck_steps`
- [BLOCKING] Edge case 10 ("parado naquele tick") contradicts L9 (`wait_ticks`, stays in Seguindo); no Seguindo → Falha (step net) exit in either state table; contract Falha row (l.~230) stale
- [BLOCKING] L3: `goal_dy`/`goal_dx` normalised with the contract's `dir_scale` (10, an action-net knob): beyond 10 tiles only a quadrant, and changing the knob changes saved step brains (against C3); give the step layout its own fixed normalisation
- [BLOCKING] L7: nothing prevents re-picking a target that just ended in `Lost`; with argmax the same path repeats (Lost ×3 → Perdido → same loop all day); cooldown or exclusion
- [BLOCKING] AC-L4 / AC-L9: follow oracle missing (no master routes in the fixture, "3 tiles" vs `follow_distance` 2, time unit, seeds); AC-L9 [Unitário] depends on net skill — use a scripted step policy
- [RECOMMENDED] L2: per-type passability table from the game code (passability is per character, `TerrainFeature.isPassable(Character)`; raised crops `Crop.raisedSeeds`, gates, ResourceClump, furniture, buildings, warps — symbols verified by gameplay-programmer); the claim "o jogador vanilla passa por animais da fazenda" is not verified (gameplay-programmer: probably false)
- [RECOMMENDED] L2: grid version misses changes with no SMAPI event (gate toggle, trellis seed planted, sapling growth, giant crop, resource clumps); periodic rebuild or diff
- [RECOMMENDED] Edge Cases: escape rule when a fence is placed on the golem's own tile (reverse search from an impassable start gives a false `Unreachable`)
- [RECOMMENDED] AC-L5: the 95% cap fails a better factory net; replace with a blocking ablation gap and report the oracle match (CD, partly agreeing with ai-programmer)
- [RECOMMENDED] AC-L7: fence case gives `vis_dist` = 1 at both radii (detour of 8); "mesmo menor caminho" → "único"
- [RECOMMENDED] AC-L11 pass bound; AC-L2 ticks per step and circle start; AC-L1 split plus a case arriving on exactly the last budget step; AC-L3 assert step 8; AC-L8 cost-0 clause untestable; AC-L10 destination wording
- [RECOMMENDED] L-F1: a grid change caused by an unrelated tile resets `melhor`; a fence mid-trip can make `Lost` certain (budget not extended); vision radius range allows R = 0; "alvo" vs "ponto de ação" in the vision flag
- [RECOMMENDED] L4, learning: factory training not reproducible (maps, seeds, DAgger mix, lr, epochs, follow_distance values); keep factory examples during night training (master examples always have `lead_*` = 0, risk of forgetting how to follow); AC-L6 should re-check following and arrival after the night
- [RECOMMENDED] Player Fantasy: Perdido duration and visibility (end-of-day line); a visible hesitation at a fork; "anda melhor ali" has no AC; arrival only at the single chosen action point (another valid neighbour of the target is not arrival)
- [RECOMMENDED] L2 / art bible: the art bible says collision is 1 tile per L2, but L2 is silent (draw and depth of the 2x sprite, ticks per tile, mid-move blocking); close OQ L3 before system 7; can the golem leave the farm (warps); `tile_path` undefined; pause in game terms (events, cutscenes)
- [RECOMMENDED] systems-index row 7: dependencies 2, 3, 4, 5, 10 (index says 4, 5); index text about locomotion asking system 30 for search slices
- [RECOMMENDED] Acceptance Criteria: screenshot evidence for the Lost/Perdido emotes; uncovered rules (edge cases 5, 7, 8, 11; counter resets; `step_temperature` > 0; factory restore; knob clamping); state when the provisional harness ACs become blocking
- [RECOMMENDED] Disagreement recorded: the main review proposed ending stretches on any interaction; game-designer and CD add that a stretch ending at Follow end must be kept, not discarded (CD sides with game-designer against AC-L10's discard). gameplay-programmer rates the passability gaps blocking; CD rates them recommended (the doc owns its function, the table can come before the story)
Reviewed-Content-Hash: design/gdd/locomotion.md c880c13887494549b10e94d80313df3c77215272
Reviewed-Content-Hash: design/registry/entities.yaml 8affacec68a62239a602b70f5bef48fa3b4f21fb
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/gdd/brain-decision-contract.md d974444ebdf7edc87f7bc8a04ab8520b097e0a5b
Reviewed-Content-Hash: design/gdd/systems-index.md f7e52f16d26f8a8c2072d7d4f03a4d8776d8f758
Reviewed-Content-Hash: design/gdd/reviews/codex-review-2026-12-02.md 38d5665e11d6ce3627f1f14f96ac02071568381c

### Revision — 2026-12-03 (after the first review; user: "Sim, aplica")
All 7 blocking and most recommended items applied.
1. L7a stretches close at a demonstrated action, a long stop (segment_stop_ticks 60) or the end of Follow (CD with game-designer: kept, not discarded); discard only below min_segment_steps (3), above max_segment_steps or on a map change. AC-L6 and AC-L10 updated.
2. Master movement to labels: tile changes that settle for tile_settle_ticks (6); diagonals split into two labels (larger pixel axis first, corner passability decides); "stay" after stay_label_ticks (30), one per stop; a golem stay step lasts one tile step; each captured step stores a (2·R_max+1)² local grid window with its version.
3. Stuck detector: a step counts as no progress only if it neither beats melhor nor reaches a new tile in the trip; a taught detour no longer becomes Lost. AC-L2 cases.
4. Edge case 10 aligned with L9; Seguindo row gains the step-net Falha exit; contract Falha row fixed.
5. goal_dy/dx use their own constant GOAL_SCALE = 32 tiles (no longer the action net's dir_scale).
6. RecentlyLost: same-target action candidates cut for lost_cooldown_ticks (1,800) after a Lost (contract mask reason #11).
7. AC-L4 follow oracle (recorded master routes, Manhattan ≤ follow_distance + 1 per moving tick); AC-L9 uses a scripted step policy.
- Recommended applied: passability is per character (symbols verified by the review), table left to OQ L3; grid rebuilt per decision; golem cannot use warps in the MVP; collision 1 tile, 2x sprite centered, depth by feet; the unverified animals claim removed; any valid action point of the target counts as arrival; fence on the golem's own tile (edge case 4a); revalidation rebases only when the current tile's distance changes and extends the budget by the increase; vision radius range 1–8; vis_dist saturates at 2·R_max (AC-L7 values fixed, "único" path); AC-L5 replaced by an arrival floor plus a blocking ablation floor (oracle match reported); factory training reproducible and replayed (20%) at night; new knobs; systems-index row 7 dependencies 2, 3, 4, 5, 10.
- Not applied (recorded for the next pass): Perdido end-of-day line and fork hesitation (system 22/24), "anda melhor ali" AC, screenshot evidence for the Lost emotes (system 22 stories), the remaining AC hygiene (AC-L1 split, AC-L3 step-8 assert, AC-L8 cost-0 clause, AC-L11 bound), uncovered rules (edge cases 5, 7, 8, 11; counter resets; step_temperature > 0; factory restore; knob clamping), and the system 30 search-slice text in the index.
