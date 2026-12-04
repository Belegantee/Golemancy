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

## Review — 2026-12-03 (second round, after follow-and-capture) — Verdict: NEEDS REVISION
Review mode: full · Workflow: full
Scope signal: L
Specialists: game-designer, systems-designer, ai-programmer, qa-lead, gameplay-programmer, creative-director (senior)
Blocking items: 13 | Recommended: 14
Summary: The architecture holds (learned step net, trip budget and Lost detector, honest local vision, labels from the master's point of view), but the 12-02 revision reached the rules and not the acceptance criteria, examples and knobs, so several ACs now contradict the rules (AC-L1, AC-L2, AC-L5, AC-L10, AC-L7 arithmetic). Revalidation is defined three ways, arrival at any action point contradicts a single-source search, the factory replay cannot be built against ADR-0002, a still Perdido golem can trap the player, and two border contradictions with follow-and-capture and the contract remain. CD-GDD-ALIGN CONCERNS: the pillars hold, but the high-tier "robot line" and the Lost/Perdido cooldown loop put the "it learned to walk" fantasy at risk.
Prior verdict resolved: Partly — the substance of the 7 blocking items is addressed; items 2 (labels), 3 (detector) and the AC-L5 change were applied only to the rules; deferred items (fork hesitation, "anda melhor ali" AC, end-of-day line) still open
Findings:
- [BLOCKING] AC-L10 l.284: "trecho que termina com o fim do Seguir sem ação … é descartado" contradicts L7a case 3 and the next sentence of the same AC (kept, destination (9,4))
- [BLOCKING] AC-L5 l.276–277: old sub-items "no máximo 95%" and ablation "(não bloqueia)" contradict l.274 (no cap, ablation ≥ 60% blocking)
- [BLOCKING] Revalidation defined three ways: L6 l.84–85 and edge case 4 l.195 trigger on "versão da grade" with budget unchanged; L-F1 l.169 triggers on "distância do tile atual mudou" with budget +Δ; AC-L2 l.271 says "o orçamento não muda" and "ganha 6 passos". Pick one (CD: distance trigger plus a cap on the accumulated +Δ; a gate toggled every revalidate_ticks grows the budget without limit)
- [BLOCKING] AC-L1 l.270 and L-F1 example l.183 use the old detector: "se afasta 3, volta 3 … parado 2 → Lost no 8º" gives sem_progresso 5 under the new-tile rule; "visitado" undefined (start tile, survival across a rebase)
- [BLOCKING] AC-L2 l.271 first case "Lost no passo stuck_steps (8)" for a 4-tile circle is about step 11–12 under the new-tile rule (the AC's later sentence is right)
- [BLOCKING] Old stuck_steps leftovers: Variables row l.179 ("passos seguidos sem bater melhor"), Limits l.184 ("desvio mais longo que stuck_steps também vira Lost"), AC-L6 l.279 ("desvios mais curtos que stuck_steps"), knob description
- [BLOCKING] AC-L7 l.280: the vision destination is the action point (2,−1), detour 7 steps, vis_dist = 7/16, not "8/16 = 0,5"
- [BLOCKING] Border with follow-and-capture, L7a l.100 "o destino é o ponto de ação dela" vs F&C S5 "o tile em que o demonstrador estava em t_mudança" (also AC-L10 destination (8,2))
- [BLOCKING] Border with follow-and-capture and the contract: Perdido ends when "o mestre o levar" (L7 l.92, edge case 9, AC-L3, contract l.239) but F&C F2 lets any allowed player start Follow on a Perdido golem
- [BLOCKING] L2 l.44 "qualquer ponto de ação válido conta como chegar" vs L6 l.79 / L-F1 single action point: use a multi-source reverse search from all action points
- [BLOCKING] L4 l.74 replays 20% factory examples at night, but ADR-0002 l.136 ships only step-factory-<hash>.json (a BrainState), not the examples: amend the ADR or define a host-side generator with a fixed seed
- [BLOCKING] Player trapped by the golem: l.46 and l.203 only say the golem passes through others; a still Perdido golem in a 1-tile passage soft-locks the player; state that the player passes through the golem (Character.farmerPassesThrough name verified in the DLL, behaviour not verified)
- [BLOCKING] File name for system 25: l.117 golem-menu.md vs index and F&C golem-feedback.md
- [RECOMMENDED] Grid version source undefined: SMAPI list events (ObjectListChanged, TerrainFeatureListChanged, LargeTerrainFeatureListChanged, BuildingListChanged, FurnitureListChanged, verified in SMAPI xml) plus a diff for field changes (gate, seed); per-step version in L7a has no consumer
- [RECOMMENDED] How the golem moves: vanilla MovePosition / isCollidingPosition (names verified, behaviour not verified) may collide with characters and animals; require tile-by-tile interpolation in OQ L3
- [RECOMMENDED] L7a: master moving more than 1 tile per sample (farmhand lag, horse, totem) needs a discard rule; labels onto tiles the golem cannot enter (doors, warps) dropped or masked; diagonal position to action point mapping
- [RECOMMENDED] L7a memory of the last 20 steps keyed by player id on the host, not PerScreen; reset between stretches; prev_same on the first step
- [RECOMMENDED] Knobs: require stay_label_ticks < segment_stop_ticks (otherwise no "ficar" label); factory_steps is harness-only; L6 "a cada 2 ou 3 passos" in ticks
- [RECOMMENDED] Cost per tick has no budget (grid rebuild per decision, reverse search, vision search per step, several golems)
- [RECOMMENDED] Fantasy: "hesita entre dois caminhos" has no mechanism (temperature 0, fixed tie order); deferred in the prior log, still open
- [RECOMMENDED] Fantasy: at R = 8 the golem walks exact shortest paths ("linha de robô"), and edge case 7 switches on the next step
- [RECOMMENDED] Fantasy: lost_cooldown_ticks 1,800 < lost_wait_ticks 3,600, so an unrescued golem cycles Lost → Perdido all day; settle in OQ L2 before playtest (end-of-day line deferred, still open)
- [RECOMMENDED] AC hygiene from the prior "Not applied" list, still present: AC-L3 "em no máximo orçamento passos", AC-L8 cost-0 clause, AC-L11 no time bound; AC-L10 boundaries (min/max_segment_steps, 5 vs 6 ticks, corners blocked, stop under 60 ticks); AC-L7 list all 5 candidates; AC-L4/L6 fixtures (master routes, seed family, mean vs every seed); AC-L5 measure of "mais longo que R" and ablation value; AC-L9 named tiles and numeric cost; no "anda melhor ali" AC
- [RECOMMENDED] Rules without AC: RecentlyLost 1,799/1,800, BrainError on a trip, L5 tie-break and step_temperature > 0, counter resets, warps, edge case 4a, GOAL_SCALE 32, pause, 20% replay, factory restore, knob clamping, edge cases 5, 7, 8, 11
- [RECOMMENDED] Determinism: seed and example order for night training, host-only training (ADR-0002 rules out bit-exact across machines); float tie equality needs an epsilon
- [RECOMMENDED] Registry: no locomotion entries (stuck_steps, follow_distance, R_max, lost_cooldown_ticks, segment_stop_ticks, min/max_segment_steps, tile_settle_ticks, stay_label_ticks) although the contract and F&C use them
- [RECOMMENDED] Housekeeping: contract l.693 cites "AC-L1 a AC-L9" (ACs go to L11); Overview "detector de 'estou preso'"; header dates; index l.32 stale; edge case 4a "tile de partida" means the golem's tile; animals only in OQ L4; warp sources unnamed; day-start spawns on the golem's tile
- [RECOMMENDED] Disagreements recorded: gameplay-programmer rated "how the golem moves" BLOCKING (CD: RECOMMENDED, OQ L3 owns it); ai-programmer rated golem-impassable labels and >1-tile moves BLOCKING (CD: RECOMMENDED); multi-source action points BLOCKING per ai-programmer, RECOMMENDED per systems-designer and gameplay-programmer (CD: BLOCKING, normative text contradicts); grid version BLOCKING per main review and ai-programmer (CD: RECOMMENDED, the trigger contradiction is item 3)
Reviewed-Content-Hash: design/gdd/locomotion.md 3cf3d8abe1f6ee6565e3b2e3822983f0cd639b16
Reviewed-Content-Hash: design/registry/entities.yaml fbf2cf8fac11425e0a7cde00fd1c9013b5320602
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/gdd/brain-decision-contract.md 61f154196bd5cdeb733104dc9f3414cf22d554cb
Reviewed-Content-Hash: design/gdd/follow-and-capture.md c019e8c2cee56b4ac820d72220d5dbd3bba3fce6
Reviewed-Content-Hash: design/gdd/systems-index.md 0ac47d16dadd813d954bd3d178a5cf41a94e6c99
Reviewed-Content-Hash: design/gdd/reviews/codex-review-2026-12-02.md 38d5665e11d6ce3627f1f14f96ac02071568381c
Reviewed-Content-Hash: docs/architecture/adr-0002-neural-brain-library.md 025f4ec2d16a60d21b56d2fc2e67f294d457c0b2
