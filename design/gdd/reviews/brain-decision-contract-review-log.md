# Review Log — brain-decision-contract.md

## Review — 2026-11-28 — Verdict: NEEDS REVISION
Review mode: full · Workflow: full
Scope signal: L
Specialists: game-designer, systems-designer, ai-programmer, qa-lead, creative-director (senior)
Blocking items: 15 | Recommended: 9
Summary: The contract's architecture and pillar alignment are sound (pipeline, closed mask reasons, wait always legal, reserved layout, two-level DecisionRecord). But D1 doubt does not measure hesitation, D3 pruning and the D5 feature table are underspecified, several ACs are not pass/fail, and the Player Fantasy promises more than the v1 features can express. CD-GDD-ALIGN header should be re-stamped after revision.
Prior verdict resolved: First review
Findings:
- [BLOCKING] Formulas D1: lower-median separation doesn't measure "torn" ([5,5,0,0,0] -> doubt 0; parity flip; scale/prune-size dependent); CD ruling: doubt = 1 − (p1 − p2), retire doubt_spread (user decision Q1)
- [BLOCKING] Player Fantasy: "my way" and new-bed transfer exceed spatial-only features; narrow fantasy or add crop-priority features (Q3); add new-bed transfer AC
- [BLOCKING] Formulas D3: q=ceil lets union exceed T_tile and evict style members (contradicts AC-7); ranking domain, per-kind split, last-tile metric, has_last=0 and tie-break undefined
- [BLOCKING] Formulas D5: rank sentinel 0 = best rank; wait/refill/deliver values, water_src_dist normalizer, col_in_row_rank n, work_left_frac 0/0, item_fraction >1 undefined; rank stability vs reservations/mask; zigzag needs row-direction feature
- [BLOCKING] Formulas D2: decision RNG unspecified (AC-21 untestable); specify per-golem FNV-1a(golemId, day, decisionIndex) seeding, inverse CDF
- [BLOCKING] Game Feel / AC-20: 1 ms max vs 0.2 ms + 1 ms mean; setup can't yield 50 candidates; BFS on snapshot grid; per-tick decision cap for simultaneous wakes
- [BLOCKING] Edge Cases: NoWork (Edge 25) vs AC-19 vs Edge 9; Rule 8 example "outro golem regou" can't invalidate; Stuck vs NoWork precedence
- [BLOCKING] Edge Cases 3–4: swallowed exceptions bypass ADR-0001 isolation; perpetual Failed loop/log spam; need BrainFaulted backoff + BrainUnavailable reason
- [BLOCKING] States and Transitions: invalidation-streak reset and exits, Travada wake-up list/detection/storm guard, resumed request re-takes snapshot
- [BLOCKING] Core Rules 5–6: BagFull per candidate via HarvestItemId; full-bag-of-unsellables exit and legibility as Blocked(cause); permission scope (Q2)
- [BLOCKING] Core Rule 5: wet-tile watering legal-but-learned reads as bug on a new golem; starter-brain AC <2% or conditional mask (Q4)
- [BLOCKING] Formulas D2: softmax tail at n=50, T=0.35 ≈14% off-style; add min_p/top_k knob; register temperature, hesitate_max, 0.55 threshold
- [BLOCKING] Core Rule 7: "4 largest delivers" ordering; state BFS = locomotion passability/neighbourhood/action-point invariant
- [BLOCKING] Missing Multiplayer subsection: host-only decisions, presentation sync, split-screen pause, farmhand golems scope
- [BLOCKING] Acceptance Criteria: AC-10/17/20/21/22 not pass/fail; AC-9 rewrite per hash ruling; missing ACs for D5, Edges 2/7/20/21/22, streak reset, multi-stack deliver, permission scope, config clamping
- [RECOMMENDED] DecisionRecord: "≈6 KB" = 30 used floats vs AC-11's 34×83; pick one (CD: used floats + hash)
- [RECOMMENDED] Visual/Audio: three presentation states Blocked(cause) / Torn(doubt) / Done(NoWork)
- [RECOMMENDED] Edge 25: idle hysteresis against random refill trips
- [RECOMMENDED] Rule 7: log prune-miss rate (spiral/diagonal styles can be pruned out)
- [RECOMMENDED] D5: absolute normalized coordinates in extension slots
- [RECOMMENDED] Tuning Knobs: T meaning tied to training score scale; loader clamps
- [RECOMMENDED] Rule 6: accidental-teach guard and per-item revoke (cross-ref systems 12, 25)
- [RECOMMENDED] Open Q1 not a blocker for ADR-0002: harness zeroes reserved weights; hash position:name only (ADR-0002 amendment, technical-director)
- [RECOMMENDED] ADR-0002: Policy signature forces per-candidate allocation (not a GDD item)
Reviewed-Content-Hash: design/gdd/brain-decision-contract.md 572235229c19700e44642550a3bd22719d85fa05
Reviewed-Content-Hash: design/registry/entities.yaml dae589be057a69c4a8a17d0947d0537ca00a8acc
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/gdd/game-concept.md f7188df388e7b5c7d1681b685fe1b22197b64b89
Reviewed-Content-Hash: design/gdd/systems-index.md e807a7aa606fc81221492de02763376db8cd7bf7
Reviewed-Content-Hash: docs/architecture/adr-0001-mod-foundation.md f073cc8a2e0d9789e2c9dc85ad972748df0aefb7
Reviewed-Content-Hash: docs/architecture/adr-0002-neural-brain-library.md 0d674f6aba0fb95591da6f3ed08f34b36308259e

### Revision — 2026-11-28 (same session, after the review)
User decisions: Q1 doubt = 1 − (p1 − p2); Q2 sale permission per player (master), shared by their golems; Q3 MVP style = spatial order only, fantasy narrowed, crop priority in extension slots later; Q4 wet-tile watering stays legal + starter-brain AC-23 (<2%).
All 15 blocking items addressed in the GDD; registry updated (decision_doubt, action_probability revised; doubt_spread deprecated; layout 32 used / 51 reserved). Index status → In Review. Pending outside this GDD: ADR-0002 amendment (hash on position:identifier + manifest; no regularization on reserved weights) for technical-director. Re-review required in a fresh session.

### Revision — 2026-12-01 (design decisions after the review, not a review)
User decisions of 2026-12-01 (game-concept.md): golems are built blank and only do an activity after seeing the master do it; walking and following are learned, with a minimal factory pretraining (Spike 4: YES); the mind grows with the tier without being replaced.
GDD changes: new mask reason `NotDemonstrated` (#2, per golem and per activity, unlocked by `Demonstrated(golemId, activity)` from systems 11/12; counts as NoWork, not Stuck) — rule 5a; AC-23 rewritten from "starter brain" to "1 day of demonstration from blank"; rule 12 (step network: N/E/S/W/stay candidates, `Blocked` mask, own layout owned by locomotion.md, the only factory-trained part); rule 13 (hidden layer per tier, provisional 16/24/32/48/64, new neurons with zero output weight); new ACs 5a, 23b, 23c; Open Questions 14–17; dependencies on 11/12 and 28/29; system 19 renamed. Layout v1 and its hash are unchanged.
Pending outside this GDD: ADR-0002 amendment 2 (grow hidden layer preserving scores and optimizer state; hidden size out of the hash; two networks per golem). Re-review required in a fresh session.
