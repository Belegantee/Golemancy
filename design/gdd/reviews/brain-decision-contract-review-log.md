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

## Review — 2026-12-01 — Verdict: NEEDS REVISION
Review mode: full · Workflow: full
Scope signal: L
Specialists: game-designer, systems-designer, ai-programmer, qa-lead, network-programmer, creative-director (senior)
Blocking items: 13 | Recommended: 9
Summary: The core action contract holds (registry, formulas, worked examples and pruning arithmetic all verified by three agents), but the 2026-12-01 additions (blank brain, learned step network, growing mind) were written as rules without being carried through the FSM, RNG, failure handling and ACs. One hard contradiction (rule 1 vs rule 12), one never-ending state (walk with no timeout) and ACs whose expected results are wrong under rule 5a. CD-GDD-ALIGN re-stamped CONCERNS (replaces APPROVED-conditional), conditions C1–C3.
Prior verdict resolved: Yes — the 15 blocking items of 2026-11-28 are addressed; new blockers come from the 2026-12-01 additions
Findings:
- [BLOCKING] Core Rules 1/12, D2, AC-1: action vs step decisions undefined; steps break "never while executing", max_decisions_per_tick and the decisionIndex RNG seed (AC-21); step sampling policy unspecified
- [BLOCKING] Core Rule 12: learned walk has no trip budget / stuck detector / Failed(Lost); CD ruling: no silent scripted fallback
- [BLOCKING] Core Rules 5a/6: observations not attributed to the master (farmhand can unlock activities or create host permissions); teacherId of farmhand-placed golems
- [BLOCKING] Core Rule 5a: day-0 behaviour of the blank net unspecified (random autonomous action before first training); needs NotTrainedYet + ImitationBeside definition + day-0 AC
- [BLOCKING] Core Rules 3/5a/6, Edge 13: BagFull with deliver NotDemonstrated gives an empty "não sei vender X" list (blocked state with no readable cause)
- [BLOCKING] Core Rule 3: water 0 with refill legal but untrained idles silently; must read as Travada(NoWater)
- [BLOCKING] States and Transitions: no Seguindo state; Demonstrated missing from wake events; ReserveFull missing from NoWork list; failure-counter reset undefined
- [BLOCKING] Core Rules 9/13: grown neurons' input weights unspecified (reserved columns must be 0, used columns seeded random); AC-9/AC-23c extended
- [BLOCKING] Core Rule 13: step-net vision radius growth changes feature count or values (hash or "nothing erased" broken); R-independent features, normalise by R_max
- [BLOCKING] Acceptance Criteria: Section C ACs lack a demonstrated-golem fixture (wrong under rule 5a); AC-2 vs AC-7c, AC-4 vs AC-5 contradictions; undefined fixtures (AC-23, 10b, 15b, 23b, 7a/7b, generators); no ACs for rule 12; trainer-dependent ACs not provisional
- [BLOCKING] Formulas D3: pre-mask counts vs post-mask pruning; one far mature crop gets T_harvest=0 and is pruned; per-kind floor; plus xorshift zero state, FNV byte encoding, absolute day
- [BLOCKING] Edge Case 3: exception boundary must wrap the whole Decide incl. IWorldView (a throw today escapes to the kernel and disables every golem)
- [BLOCKING] Core Rules 7/12: invariant test BFS-reachable vs step-walkable; direction-to-target source; CD conditions C1 (step net not a copy of the sense) and C2 (BFS never drives movement)
- [RECOMMENDED] Visual/Audio: NoWork(Untaught) flag so an untaught golem reads "waiting to be taught", not "farm done"
- [RECOMMENDED] Acceptance Criteria: step net learns from watching (only proof that walking is learned; CD near-blocking)
- [RECOMMENDED] Cross-References: tier-up must be visible (systems 24, 27)
- [RECOMMENDED] Core Rule 6: accidental teaching — permission toast + revoke rather than two-observation threshold
- [RECOMMENDED] Multiplayer: contract never sends positions; summary carries actionType + target; snapshot on PeerConnected (walker sync owned by system 5)
- [RECOMMENDED] Rule 11: Invalidated/Failed payloads enumerated; ImitationBeside defined; record size per tier (6.4 KB is Pedra only)
- [RECOMMENDED] Game Feel / AC-20b: split simulated vs real snapshot, allocation budget, benchmark Irídio tier, Release + warmed JIT
- [RECOMMENDED] Formulas D1/D4: n defined before the min_p cut; water_src_dist with no source = 1; HHMM→minutes; fractional AC-15 cases; AC-13 T=1e-6 tests the T=0 branch
- [RECOMMENDED] Registry: hidden sizes per tier, vision radii, temperature, min_p, step T default (ask the user before adding)
Reviewed-Content-Hash: design/gdd/brain-decision-contract.md 6c83edd29e946a974b0fc56c798a0e4fc489ed1c
Reviewed-Content-Hash: design/registry/entities.yaml 971c8c5f923d818b8480fac4c7440c9de51f690f
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/gdd/game-concept.md e57d16f837a18530b90f406ccfed3e59bd27edd8
Reviewed-Content-Hash: design/gdd/systems-index.md c4a6b1c8960a4e2214a9601c3be59ada12eb2e1e
Reviewed-Content-Hash: docs/architecture/adr-0001-mod-foundation.md f073cc8a2e0d9789e2c9dc85ad972748df0aefb7
Reviewed-Content-Hash: docs/architecture/adr-0002-neural-brain-library.md 025f4ec2d16a60d21b56d2fc2e67f294d457c0b2

### User decisions — 2026-12-01 (after the review, before the revision)
- Q1 Day 0: **act immediately** with the untrained action net after the first `Demonstrated` (CD recommended waiting one night; user chose the raw "clumsy apprentice"). AC-23 stays measured after 1 day of demonstration + 1 night of training, and the GDD documents that before training the golem acts near-randomly on purpose.
- Q2 Walk failure: **visible "lost"** — `Failed(Lost)` + emote, gives up the target and decides again; after 3 in a row it waits and "asks for help"; being led in Follow Mode is training. No scripted fallback.
- Q3 Co-op teaching: **any player can teach; permissions and unlocks are credited to the golem's master** (CD recommended master-only; consent risk: a farmhand can enable host sales).
- Q4 Full bag without ever seeing a delivery: in the MVP the golem **stores in any chest on its own, without demonstration** (so it never sits stuck on a full bag). Learned **organization by category** (which chest is the right one; telling dump chests from chests the player deliberately opens) comes post-MVP with A8 (Cobre). Idea to keep: smart golems organize and scold novices that store wrongly.
- Q5 Condition C1: **yes, provisional 95%** — at Pedra at most 95% of steps equal the vision's first step, and the walker improves after being led; calibrate in the Spike 4 follow-up.
Notes for the revision: Q4's undemonstrated chest storage is a deliberate exception to Pillar 1 ("só faz o que viu") and must be written as such and re-checked by the creative director (anti-pillar "comportamento roteirizado"); it also brings a chest-store candidate source and chest queries into the MVP contract (`IWorldView`). Q1 and Q3 diverge from the CD recommendation and should be recorded in the GDD with their consequences.

### Revision — 2026-12-01 (after the review; same day, authoring session)
Applied all 13 blocking items and most recommendations, with the user's decisions Q1–Q5:
- 1: rule 1 now defines action vs step decisions; steps don't advance the decision index, skip `max_decisions_per_tick`, use their own RNG stream (D2) and default to argmax (`step_temperature = 0`).
- 2: rule 12a + D6 — trip budget, stuck detector, `Failed(Lost)`, Perdido after 3 (asks for help), being led is training; no scripted fallback (C2).
- 3: rules 5a/6 — any player teaches, credited to the master (`demonstratorId` in events and record); master is always the host in the MVP; permission toast + revoke (rule 6, closes OQ 11).
- 4: rule 5a "Dia 0" — acts at once with the untrained net, `untrained` flag; AC-5b; divergence from CD recorded in rule 6b.
- 5: rule 6a — store in any chest without demonstration via a restricted `haul` source at Pedra (manifest change, hash unchanged; 33 used / 50 reserved); new mask reason `ChestFull`; full bag with no usable chest lists the missing exits, never empty (case 13b, AC-6d). Pillar 1 exception written and sent to the CD (OQ 18).
- 6: rule 3 — `wait` chosen with work pending and a resolvable cut reads as Travada (`NoWater`); case 1a.
- 7: states Seguindo and Perdido; `Demonstrated` and chest space added to wake events; `ReserveFull` in the no-work list; failure-counter reset defined.
- 8: rule 13 — grown neurons' input weights 0 on reserved columns, seeded random on used ones; AC-23c extended.
- 9: rule 12 — vision features fixed in count, normalised by `R_max` = 8; AC-23f.
- 10: AC section rewritten — fixtures defined, `golem-demonstrado` default, AC-2/7c and AC-4/5 contradictions fixed, rule 12 ACs (AC-25..25d), trainer-dependent ACs marked provisional.
- 11: D3 counts after the mask, per-kind floor `k_floor`; xorshift zero state, FNV byte encoding and absolute day in D2; AC-13b, AC-14.
- 12: one exception boundary around the whole decision incl. `IWorldView` (`WorldError`, case 3a, AC-16b).
- 13: C2 sentence in rule 7, geometric direction-to-target, invariant AC-25c, C1 AC-23d (≤ 95%), learning-from-watching AC-23e.
- Recommended applied: `NoWork(Untaught)`, multiplayer summary with action type/target + snapshot on connect + no positions, record payloads and `ImitationBeside`, record size per tier, AC-20b split/Irídio/allocations, D1 `n`, `water_src_dist` with no source, HHMM, AC-15 fractional cases, AC-13 `T` fix. Not applied: registry additions (OQ 21, ask the user).
- Also edited: `design/quick-specs/golem-activities-and-tiers.md` (MVP `haul` exception note).

## Review — 2026-12-01 (re-review) — Verdict: NEEDS REVISION
Review mode: full · Workflow: full
Scope signal: L
Specialists: game-designer, systems-designer, ai-programmer, qa-lead, network-programmer, creative-director (senior)
Blocking items: 11 | Recommended: 11
Summary: The 13 blockers of the first 2026-12-01 review are addressed, and the registry values and worked examples hold, but the revision opened new seams: the D3 per-type floor is never enforced (a lone far harvest is dropped, contradicting D3's example and AC-14), rule 3 shows Travado on mere hesitation, Seguindo/ImitationBeside and the fault/Lost/reservation lifecycle are undefined, and the vision feature and rule 6a claim more learning than the math supports. CD-GDD-ALIGN re-stamped CONCERNS with conditions C1′ (AC-23d on trips longer than R, with ablation), C2′ (vision is a sanctioned local sense), C3, C4 (rule 6a honest + consent) and C5 (day 0 reads as an apprentice). User decisions Q1, Q3 and Q5 upheld; Q4 upheld in substance, CD recommends revisiting toward a designated chest.
Prior verdict resolved: Yes — the 13 prior blockers are addressed; new blockers come from the revision's additions
Findings:
- [BLOCKING] Formulas D3: floor f_k not enforced (q_k = 0 when T_k < 4, fill is nearest-overall); K = 0 divides by zero; allocation needs largest remainder with fixed tie order; align AC-14/AC-7
- [BLOCKING] Core Rule 3: Travado only when every non-wait candidate is cut by a blocking cause; AC-19 and case 25 contradict the SemTrabalho rule; add a Travado AC
- [BLOCKING] Core Rules 1/11, States: define ImitationBeside (executed or shadow, trigger, weight, Decide hint, race with Demonstrated); every transition into Seguindo; fault state per net; Lost counter reset on leaving Perdido; idempotent reservation release on every exit from Em execução
- [BLOCKING] Core Rule 5a: `untrained` per activity, not per net; untrained activities mask wasteful actions (wet-tile watering)
- [BLOCKING] Formulas D2, States: failed decision vs decision index; load mid-action = Interrupted; timers during pause; canonical generation order; exact xorshift64*/FNV constants, u = (x>>11)·2^-53, p in double
- [BLOCKING] Formulas D6 / Rule 12a: stuck detector definition (best-so-far), reverse-BFS owner and cost, detours longer than stuck_steps, budget reset on target change, off-by-one vs AC-25b
- [BLOCKING] Core Rule 7 vs AC-3/6a/6d: do unpermitted item types appear as NotTaughtToSell cuts and count toward the 4-type cap; enumerate cause codes (NoPermission(itemId), NeverSawDelivery, ChestsFull, NoChest)
- [BLOCKING] Core Rule 12 / AC-23d: reword C2 as a sanctioned local sense; AC-23d on trips longer than R with an ablation and ties counted as matches
- [BLOCKING] Core Rule 6a: write the store-in-chest fallback as scripted, with consent (designated chest preferred; minimum first-use toast + per-chest revoke) and ACs for exclusions and revoke
- [BLOCKING] Multiplayer: host re-validates farmhand observations (dedup by event id, drop stale); pause semantics (host in menu); Saving/sleep/day end = Interrupted; invalidation counter not abusable by farmhands; Q3 toast on the host screen and revoke cancels an in-flight deliver
- [BLOCKING] Acceptance Criteria: cotas-disjuntas feasible with oracle + self-check; AC-23 denominator; vetor-dourado hand-derived from D5 with a second reviewer; waiver for provisional [Unitário] ACs vs Logic=BLOCKING; AC-25c oracle independent
- [RECOMMENDED] Multiplayer: transport, coalescing, sequence numbers, position-sync ordering, protocolVersion, no host migration, split-screen toast, trust flag (systems 5/11/12/22)
- [RECOMMENDED] Core Rule 13: fan-in of seeded growth weights (83 vs 33) and bias of new neurons
- [RECOMMENDED] Formulas D5/Rule 10: split work_left_frac by type; soften the rank-invariance claim
- [RECOMMENDED] Acceptance Criteria: Lost rate below 1 per golem per day
- [RECOMMENDED] Core Rule 3: cost of NoWork(Untaught) (masked sources must still find targets)
- [RECOMMENDED] UI Requirements: per-golem unlock revoke and first-use onboarding prompt (system 25)
- [RECOMMENDED] Acceptance Criteria: AC-1 Refused(Busy), AC-5b, AC-16/17 exact log counts, AC-21 label, AC-22b control rater, AC-23d tie rule, mundos-gerados PRNG and coverage self-check
- [RECOMMENDED] Acceptance Criteria: record the Spike 3 numbers; locate the Spike 4 maps (not found in prototypes/)
- [RECOMMENDED] Multiplayer: optional allow_farmhand_teaching host setting (activities on, sell off), user's call
- [RECOMMENDED] Document scope: move step net, D6 and Lost rules to locomotion.md when it is written
- [RECOMMENDED] Core Rule 5a: one soft-train step on the Demonstration at event time
Reviewed-Content-Hash: design/gdd/brain-decision-contract.md 29137d7d8b01ede9b6210196f23296b70ed33978
Reviewed-Content-Hash: design/registry/entities.yaml 91ec2a217dd26feb8f550cf77ceabafb51266f3f
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/gdd/game-concept.md e57d16f837a18530b90f406ccfed3e59bd27edd8
Reviewed-Content-Hash: design/gdd/systems-index.md c4a6b1c8960a4e2214a9601c3be59ada12eb2e1e
Reviewed-Content-Hash: docs/architecture/adr-0001-mod-foundation.md f073cc8a2e0d9789e2c9dc85ad972748df0aefb7
Reviewed-Content-Hash: docs/architecture/adr-0002-neural-brain-library.md 025f4ec2d16a60d21b56d2fc2e67f294d457c0b2

### Revision — 2026-12-01 (after the re-review; same day, authoring session)
Applied all 11 blocking items. Decisions taken without a new user question are marked (default).
- 1 (D3): largest-remainder allocation with fixed tie order (water before harvest); K = 0 skips the steps; the fill is per type up to T_k, so the floor is real (a lone far harvest enters with q = 0); worked example 60 water / 20 harvest; AC-14 rewritten (two-floor and K = 0 cases), AC-7b clarified.
- 2 (rule 3): "work" = water/harvest with is_needed, deliver, haul (refill is support); a cut "hides work". Travado = ends in wait, no legal work, a resolvable cut hides work. SemTrabalho = no legal work and no hiding cut (refill legal does not prevent it, fixing the AC-19 / case 25 contradiction). Legal work + wait = short wait (hesitation). The CD's case 1a (Travado NoWater) still holds. New AC-3b and case 1b.
- 3 (rules 1/11, States): new rule 11a ImitationBeside (executed, not shadow; triggered by a casador match of a liberated activity; Demonstrated processed first; Decide hint filters generation to the observed type plus wait; one at a time; returns to Seguindo; weight owned by system 18). Seguindo entered from any state (Em execução → Interrupted first; refused when the step net is in Falha). Falha per net with separate counters. Lost counter resets on leaving Perdido. Idempotent reservation release on every exit from Em execução. New AC-19e, AC-25e.
- 4 (rule 5a): untrained per activity (training count per activity, system 6); new mask reason 10 `UntrainedWasteful` (no-work group) cuts wasteful candidates of untrained activities; TargetGone is now the 11th. AC-5, AC-5b updated.
- 5 (D2, States): index advances once per accepted request at its start, including failures; Refused(Busy) does not advance. FNV-1a and xorshift64* constants, u = (out >> 11)·2^-53 on the first output, softmax in double. Canonical generation order (layout type order, then reading order / cost / quantity). Pause freezes the action and the timers; sleep/save/day end = Interrupted; a loaded in-flight action becomes Interrupted. AC-1, AC-13b, AC-19c updated.
- 6 (D6, rule 12a): step-by-step check order (arrive, budget, best-so-far, stuck), at most `orçamento` steps; reverse BFS owned by the contract, once per trip and per revalidation (best resets, budget does not); a trip is one action, budget never resets; detours longer than stuck_steps are Lost (test maps keep detours shorter; OQ 20); following has no budget. AC-15c rewritten.
- 7 (rule 7): deliver/haul/refill raw candidates for all; caps applied after the mask over legal ones; unpermitted types are NotTaughtToSell cuts and never take a cap slot. Cause codes NoPermission(itemId), NeverSawDelivery, ChestsFull, NoChest. AC-6a, AC-6d updated.
- 8 (rule 12, AC-23d): vision written as a sanctioned local sense (C2′); AC-23d counts only steps with the target outside the window, ties count as matches, plus a reported ablation (vision features zeroed).
- 9 (rule 6a): written as a scripted fallback; consent per C4 — designated "golem chest" preferred when usable (default; keeps the user's Q4 as fallback), per-chest exclude (cancels an in-flight haul), first-use toast per chest; chest state Designated/Allowed/Excluded stored by system 6. New AC-6e. OQ 18 resolved.
- 10 (Multiplayer): host re-validates farmhand observations (event id dedup, `observation_max_age_ticks` = 120 new knob, world check); pause = game clock stopped on the host (menus do not pause golems in multiplayer; to verify in game code, OQ 23) (default); sleep/save/day end = Interrupted; player-caused TargetGone does not count toward the invalidation streak; toasts on the host screen; revoking cancels an in-flight deliver. New AC-25f.
- 11 (Acceptance Criteria): cotas-disjuntas built from an oracle with a self-check; AC-23 denominator defined; vetor-dourado hand-derived from D4/D5 with a second reviewer; provisional [Unitário] ACs move to the owner document's stories (Logic = BLOCKING waiver); AC-25c uses an independent flood-fill oracle.
- Recommended applied: AC-1 Refused(Busy); farmhand-teaching host setting recorded as OQ 22 (user's call); moving the step net to locomotion.md as OQ 24. Not applied: the other recommended items (multiplayer transport details, rule 13 fan-in, work_left_frac split, Lost-rate AC, NoWork(Untaught) cost, Spike 3 numbers and Spike 4 maps location, soft-train step at event time).
- Systems 3, 4 and 13–16 back to In Review.

### Design change — 2026-12-01 (user decision: the golem never sells)
User: "eu acho melhor o golem nunca vender, pq ele pode acabar vendendo algo que ele aprendeu que era vendivel, mas naquela ocasião, o jogador precisava e queria." Answers: harvest goes to a chest; selling is removed for good (anti-pillar), not a later option.
- Rule 6 rewritten: "o golem nunca vende" (anti-pillar). Taught sell permissions, `TaughtSell`, `NotTaughtToSell`, the 4-type deliver cap and the cause codes `NoPermission`/`NeverSawDelivery` are gone. `deliver` stays reserved in the layout and is never released (hash unchanged; 32 used / 51 reserved positions, 5 used / 13 reserved action kinds).
- Rule 6a: A3 becomes "guardar no baú". Watching someone put items in a chest liberates A3, after which the haul source generates whenever the bag has items (the net learns which chest and when). Without A3, the scripted full-bag fallback stays (Q4), with the C4 consent (golem chest, exclude, first-use toast). Bag-full Travado causes: `ChestsFull`, `NoChest`.
- Mask reasons renumbered: 8 `Unreachable`, 9 `UntrainedWasteful`, `TargetGone` 10th.
- D3: nontile = refills + hauls ≤ 8, so `T_tile ≥ 7` at `max_candidates = 16`; AC-14 two-floor example recomputed (T_harvest = 2, T_water = 5).
- Edge cases 11, 12, 13, 13b, 21d, 24, 25; Dependencies (6, 12, 24, 25), interfaces, UI, Visual, Tuning, ACs (AC-2, 3, 3b, 4, 5a, 6a–6d, 7a, 7c, 15b, 19, 19d, 20a, 25f) updated; OQ 3 and 11 obsolete; OQ 22 reworded.
- Also edited: `game-concept.md` (anti-pillar "NOT vender, nunca"), `game-brief.md` (Avoid, user's words), `quick-specs/golem-activities-and-tiers.md` (A3 = guardar no baú), `systems-index.md` (system 13 = Chest Consent), `art/art-bible.md` (menu and feedback), `registry/entities.yaml` (unit text).

## Review — 2026-12-01 (third round, after "the golem never sells") — Verdict: NEEDS REVISION
Review mode: full · Workflow: full
Scope signal: L
Specialists: game-designer, systems-designer, ai-programmer, qa-lead, network-programmer, creative-director (senior)
Blocking items: 9 | Recommended: 14
Summary: The 11 blockers of the previous re-review and the "never sells" change hold, and the registry values and worked examples are correct, but text contradictions (rule 4 "6/12" vs 5/13, pause releasing the reservation while freezing the action, passability grid limited to the area, fixture with 1 lake vs AC-7a's 2 sources) and lifecycle holes remain. The worst: revalidation resets the stuck detector so a circling golem never gets Lost, two golems can pick the same tile in the same tick, and one-observation unlocks cannot be undone per activity. CD-GDD-ALIGN stays CONCERNS: C1′ not met (AC-23d oracle undefined outside the window, no arrival floor); C2′, C3, C4, C5 met (C5 with a visibility requirement for system 22). CD recommends doing OQ 24 (move step net, D6 and Lost to locomotion.md) now.
Prior verdict resolved: Yes — the 11 prior blockers are addressed; new blockers come from deeper reading and the revision's additions
Findings:
- [BLOCKING] Core Rules 2/4, States, Fixtures: rule 4 says 6/12 (should be 5/13); pause both releases and keeps the reservation; passability grid must cover water and chests outside the area; canteiro-retangular-60 has 1 lake but AC-7a/AC-14/D3 assume 2 sources
- [BLOCKING] States, Rule 7: reservation keyed (tile, golemId, actionId), reserved atomically in Decide or Invalidated(Reserved); same-tick tie rule
- [BLOCKING] Rule 12a, D6: best-so-far is a running minimum and revalidation does not reset the no-progress counter; AC for a circling golem
- [BLOCKING] Rule 5a: unlock vs matcher circularity (match against pre-action tile state, sources generate before unlock); define Revoked(golemId, activity) (mask, training count, examples); UI with system 25
- [BLOCKING] States, Edge case 3, Rule 11a: state and timer for 1–2 failures below the threshold; step-net fault exit; LayoutMismatch retry vs table; ImitationBeside wait does not burn indices and hint-filtered sets never produce Travado/NoWork or count toward invalidation/Lost streaks
- [BLOCKING] Formulas D3/D4/D5/D2: quotas take the first q surviving in ranking order; dist_rank and is_nearest tie rule and domain; values when has_last = 0; first index of the day (0) and seed index before increment; step-generator seed before any action decision and on re-entry into Seguindo
- [BLOCKING] Core Rule 13: align new-neuron input rule and tolerance with ADR-0002, or amend the ADR
- [BLOCKING] Multiplayer: event age by host receive tick; host keeps a Seguindo enter/exit history with tolerance; world check requires a change since the host's last snapshot; determinism promised only as same snapshot + same seed
- [BLOCKING] Acceptance Criteria: fixture for AC-5 untrained case; AC-3 GIVEN with dry tiles; mundos-gerados with fixed PRNG, shipping bin/fridge, coverage self-check and quota oracle; AC-23d per C1′ (full-map BFS oracle, arrival floor, ablation); record Spike 3 numbers and put Spike 4 maps in the repo
- [RECOMMENDED] Core Rule 6a: ask before the first deposit in an unmarked chest (CD middle ground for the user's Q4; game-designer wanted designated-only)
- [RECOMMENDED] Core Rule 5a / system 22: visible "untrained" signal distinct from "trained but wrong"; NoWork(Untaught) "teach me" emote; second observation on a weak match (systems 11/12)
- [RECOMMENDED] Core Rule 11a: day-0 imitation targets near the observed tile
- [RECOMMENDED] Formulas: explicit float division; D3 remainders in integers; D6 ceil in integer hundredths; custo = 0 means no trip; d = ∞ handling; Σw order; absolute-day API; water_src_dist domain; D6 output range
- [RECOMMENDED] Rule 10: last_row_dir for zigzag; blank net is near-uniform per candidate, not per action type (consider zero output weights at creation)
- [RECOMMENDED] States: wake_min_ticks drop vs defer; events during pause; Seguindo at day end; recently-Lost target list
- [RECOMMENDED] Multiplayer: day-end/ready-check event mapping (close OQ 23 before the story); no host migration; split-screen toast and PerScreen; mid-day join trigger; summary coalescing, sequence numbers, protocolVersion; version-mismatched farmhand events; host toast when a farmhand teaches
- [RECOMMENDED] Acceptance Criteria: AC-20b deterministic asserts move to unit ACs; AC-22b statistics and control spec; AC-25d/25f are Integration; split compound ACs; AC-21 provisional label; untested rules (Falha exit, invalidation reset on Interrupted/day start, Perdido exit at day start, step_temperature > 0, non-zero last_dir, cases 21b/21e/8/24, Automate exclusion)
- [RECOMMENDED] Acceptance Criteria: Lost rate below 1 per golem per day; style survival in large beds
- [RECOMMENDED] Document scope: do OQ 24 now (move step net, D6, Lost to locomotion.md)
- [RECOMMENDED] Acceptance Criteria: provisional thresholds keep an owner and calibration milestone
- [RECOMMENDED] Multiplayer: allow_farmhand_teaching host setting (OQ 22) and toast on unlock by a farmhand
- [RECOMMENDED] UI Requirements: per-golem revoke surface and first-use prompt in system 25
- [RECOMMENDED] Dropped: qa-lead's "two 5×5 beds at 50% is impossible" (they are one 50-tile bed)
Reviewed-Content-Hash: design/gdd/brain-decision-contract.md 4242a33058e19b4765eb4a311beca76a3189708a
Reviewed-Content-Hash: design/registry/entities.yaml 8affacec68a62239a602b70f5bef48fa3b4f21fb
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/gdd/game-concept.md 696a18e0c2d0265d4a98b5160c26c6511dbb1122
Reviewed-Content-Hash: design/gdd/systems-index.md 5cbf9c83163450865b20eb0b0b409e6a5b8290b6
Reviewed-Content-Hash: docs/architecture/adr-0001-mod-foundation.md f073cc8a2e0d9789e2c9dc85ad972748df0aefb7
Reviewed-Content-Hash: docs/architecture/adr-0002-neural-brain-library.md 025f4ec2d16a60d21b56d2fc2e67f294d457c0b2

### Revision — 2026-12-01 (after the third review; user: "Separar e corrigir")
All 9 blocking items applied. On the CD's recommendation, OQ 24 was done first: the step net, the trip budget (old D6), `Lost` and Perdido moved to the new `design/gdd/locomotion.md` (system 7, In Design: L1–L10, L-F1, AC-L1–AC-L9). The contract keeps only the step-decision pipeline (rule 12).
1. Text contradictions: rule 4 now says 5 used / 13 reserved; the pause no longer releases the reservation (it freezes with it); the snapshot carries the passability grid of the whole map, with a version (`locomotion.md` L2); `canteiro-retangular-60` now has two water sources (2 `refill` candidates, matching AC-7a/AC-14).
2. Reservation: reserved atomically in step 6 of Decide, keyed `(tile, golemId, actionId)`; release only with the same key; same-tick order = the 17 queue, ties by `golemId`; failure → `Invalidated(Reserved)` (new closed reason). New AC-7d, edge case 17c.
3. Trip detector (`locomotion.md` L6, L-F1): `melhor` is a running minimum; revalidation never resets `sem_progresso`; the reverse search is redone only when the grid version changed; `d = ∞` → `Invalidated(Unreachable)`; cost 0 is not a trip; `trip_slack` stored as integer hundredths. AC-L2 (circling golem with revalidations).
4. Rule 5a: the matcher generates candidates for all tier activities before the unlock mask and matches against the pre-action world state; `Revoked(golemId, activity)` defined (mask back to NotDemonstrated, training count 0, examples removed by system 18, weights not rolled back, in-progress action Interrupted). AC-5c, edge case 17d, interface for system 25.
5. States: new **Recuo** state for failures below the threshold (`wait_ticks`, no wake, no cause shown); `LayoutMismatch` leaves Falha only on BrainState swap; step-net Falha exit defined (`locomotion.md` L9: after backoff the next action's first step is the trial; or restore factory walk); imitation decisions use their own index and seed label, never produce Travado/SemTrabalho and never count toward invalidation/Lost streaks.
6. Formulas: D3 quotas take the first q surviving legal candidates in ranking order; `dist_rank` and `is_nearest` domain and tie rule (reading order; `is_nearest` = 0 for all when the rank-0 tile is not a candidate); `has_last = 0` → `last_dist = 1`, same-row/col 0; day index starts at 0 and seeds with the value before the increment; step generator defined for trips ("step"/"step-imitation") and for following ("follow" + entry count), including before any action decision.
7. Rule 13 aligned with ADR-0002 amendment 2: bit-exact scores, zero in columns zero in all old neurons, `Random` seeded from FNV-1a("grow", golemId, net, tier), ParamClockStart = −1. AC-19b and AC-23c now use `==`.
8. Multiplayer: event age measured by the host receive tick against a host-kept Seguindo enter/exit history (tolerance `observation_max_age_ticks`); world check needs a matching change in a host change journal, each change used once; determinism promised only as same snapshot + same BrainState + same seed.
9. ACs: `golem-a1-sem-treino` fixture for AC-5; AC-3 GIVEN has dry tiles; `mundos-gerados` with xorshift64* generator, shipping bin/fridge, chests outside the area, coverage self-check and brute-force quota oracle; AC-23d → AC-L5 with full-map BFS oracle, 85% arrival floor and ablation; Spike 3 numbers recorded in AC-10b; `spike4-mapas` exported to versioned files (`locomotion.md`).
- Recommended items not applied in this pass, except: OQ 24 (done) and the "ask before first deposit" item, recorded as OQ 25 for the user.
- Also edited: `systems-index.md` (systems 3, 4, 13–16 back to In Review; system 7 In Design; progress tracker).

### Revision — 2026-12-02 (independent review by Codex; user: "Sim, aplica")
Source: `design/gdd/reviews/codex-review-2026-12-02.md` (NEEDS REVISION for both documents: contract 5 blocking + 3 recommended; locomotion 3 blocking + 2 recommended). Every item was checked against the text and the prototype results before applying; all held.
Contract:
1. Day-0 watering: rule 8's "watered tile does not invalidate" now holds only when A1 is trained; untrained → `Invalidated(UntrainedWasteful)` before pouring (new closed reason). AC-8 case added.
2. Full bag: new resolvable type-level reason `NoChest` (#10; `TargetGone` becomes the 11th); with a full bag the haul source never gives `NoTargetInArea`; Travado only when no other legal work exists; "usable" marked chest = permitted, reachable and accepts a stack. AC-3, AC-6d updated.
3. Multiplayer authorship: the host attributes each journal change to the sender (position at the change tick, nobody else in range) or discards; the follow interval is checked at the change tick; latency tolerance applies only to arrival; one validation per action, delivered once per golem. AC-25f rewritten.
4. Reservation key: `(tile, golemId, acquisitionId)` with a per-golem counter that never repeats (the previous key collided between the first autonomous and first imitation decision of the day; my error in the previous revision). AC-7d case added.
5. Pause: the condition is the host clock (`Game1.shouldTimePass()`); in multiplayer and split-screen the clock stops when all players request pause (checked by Codex in the 1.6.15 binary). AC-25f split-screen cases.
- Recommended: chest tie-break by the chest tile after the access point (rule 7, 6a, D5); Spike 3 references corrected to the from-scratch numbers (99.5/98.3, 99.5/98.4, 96.5/95.2; my earlier text was wrong), floor = new-farm reference − 5; mini shipping bin (`MiniShippingBin`) excluded and tested. Also: D1 example after the min_p cut; D2 computed from `Score` (Policy returns float); step cost 8.3 µs (results.txt), not 7.5.
Locomotion:
1. Master-step examples (new L7a): built from the master's snapshot before the step; destination = the action point of the master's next demonstrated action in the segment; segments without one are discarded (`max_segment_steps` 200). AC-L10.
2. Vision values defined for every case (square window, border proxy when the target is outside, `vis_first_step` = 0 and `vis_dist` = 1 when there is no path). L-F2 and AC-L7 updated.
3. Step-net recovery: after backoff a test scoring without moving; below the threshold, trip → contract Recuo, Seguir → stand still `wait_ticks` and stay Seguindo (contract Recuo row aligned). AC-L8 cases.
- Recommended: Spike 4 references labelled with their run conditions (radius 4 for 93–94%); AC-L6 target lowered to 10 points (measured 9.7 and 13.5); `spike4-mapas` folder marked as not yet created; `follow_distance` given effect through a new `lead_close` feature (position 18) and AC-L11.

## Review — 2026-12-02 (fourth round, after the Codex revision) — Verdict: NEEDS REVISION
Review mode: full · Workflow: full
Scope signal: L
Specialists: game-designer, systems-designer, ai-programmer, qa-lead, network-programmer, creative-director (senior)
Blocking items: 11 | Recommended: 11
Summary: The Codex items were applied and the arithmetic of D1–D5 is correct, but the demonstration still has no teacher's point of view: candidates and features of a `Demonstration` come from the golem's state (a golem with 0 water never matches a watering; dist/last features measured from the golem; `has_last` always 0 while following), so the teacher's style never reaches the action net. Leftovers of the Codex revision contradict their own rules (reservation key, Falha row vs L9, AC-25f), and the farmhand path still drops legitimate demonstrations (proximity counts the following golem; events arriving before their world change). CD-GDD-ALIGN stays CONCERNS with a new condition C6 (a demonstration teaches from the teacher's point of view); APPROVED needs C6 and blocking 5–7.
Prior verdict resolved: Yes — the Codex 5 blocking + 3 recommended are applied; the new blockers come from leftovers of that revision and from deeper reading
Findings:
- [BLOCKING] Rule 5a, Interactions (18), case 18, AC-18: build `Demonstration` candidates and features from the demonstrator's pre-action snapshot; lift the golem's resource gates (NoWater, bag_full gate of haul, refill cap) for matching; match key per action type
- [BLOCKING] Rule 10, D5: define "last tile acted on" (which actions update it, per activity or global; refill/haul must not pollute last_*)
- [BLOCKING] States and Transitions, Interfaces (17): stale reservation key `(tile, golemId, actionId)` → `acquisitionId`
- [BLOCKING] States table, Falha row: "a tentativa depois do recuo é o primeiro passo da próxima ação" contradicts locomotion L9 (test scoring)
- [BLOCKING] AC-25f: remove "ou depois de o golem sair de Seguindo"; judge "seguia" and age at `t_mudança`, not at receipt (three cases)
- [BLOCKING] Multiplayer (authorship): "nenhum outro jogador ou golem estava ao alcance" discards demonstrations whenever the following golem is near; attribute golem changes on the host and exclude them; tool reach in tiles; multi-tile tool use counted
- [BLOCKING] Multiplayer: an event that arrives before its world change reaches the host is discarded; hold unmatched events up to `observation_max_age_ticks`
- [BLOCKING] Rule 8, rule 11: `haul` revalidation after the bag is emptied (or no longer full without A3) gives a reason outside the closed `Invalidated` list
- [BLOCKING] Rule 11a, States: imitation as a sub-state of Seguindo (error row, Seguindo history, follow-seed entry count, Lost reset); a step error during imitation currently goes Recuo → Pedida
- [BLOCKING] Rule 7 vs AC-3, AC-3b, case 1: `refill` generated only for reachable sources, but the ACs expect `refill: Unreachable`
- [BLOCKING] Fixtures, AC-5b, AC-6d, AC-7a, AC-7b: water reserve, crop maturity and non-tile candidates unstated; AC-5b "no wet tile" cannot fail; AC-6d first case lacks "no other legal work"
- [RECOMMENDED] Rule 2, locomotion L2: grid version source (trellis crops `CropData.IsRaised`, resource clumps have no SMAPI event — verified in the installed files by ai-programmer); rebuild per decision as default, cache/events to an ADR (CD downgraded from blocking)
- [RECOMMENDED] Rule 6a: with A3 and a non-full bag, "all chests full" gives Travado and "no chest" gives SemTrabalho; define causes for any bag
- [RECOMMENDED] States table: Em execução row lacks `Failed(BrainError/WorldError)` exits; Seguindo entry list omits Recuo and names "Ociosa"
- [RECOMMENDED] Rule 8, Multiplayer: define "caused by a player" (not our golems, not the game); Multiplayer bullet omits `UntrainedWasteful`; host copy of farmhand position lags
- [RECOMMENDED] Formulas: D5 `work_left_frac` can reach 2; D4 vs D5 `last_dist` of `wait`; D2 index increments after seeding but the snapshot can throw first; D3 "p_k < N_k" should be ≤
- [RECOMMENDED] Player Fantasy / system 22: throttle (not suppress) the day-0 "?" (doubt ≈ 1 on a blank net); count repeated short waits with legal work and surface them (CD modified the game-designer's proposal)
- [RECOMMENDED] Rule 11a: day-0 imitation targets near the observed tile (round-3 item still not applied)
- [RECOMMENDED] Multiplayer: PerScreen capture state in split-screen; "host screen" = main player; journal source and cost (no SMAPI watering/crop event) owned by system 11
- [RECOMMENDED] Rule 8: haul revalidation when the designated chest changes; caps not reapplied on revalidation; step decisions should not take a full decision snapshot
- [RECOMMENDED] Acceptance Criteria hygiene: AC-7d tie wording; AC-17 "exatamente 1"; AC-6a migration rule; 1e−6 vs bit-exact (AC-9, AC-21, AC-23c); Integração parts of AC-25d/25f; AC-19b untestable clause; AC-10b 20-point gap; matcher ownership AC-5c vs AC-18; uncovered rules (wake events, Revoked release, step-net growth, step seed labels, harvest/chest journal)
- [RECOMMENDED] Header Status not updated for the Codex revision; registry seed note omits the "action" label; systems-index risk table says 7.5 µs (now 8.3)
- [RECOMMENDED] Disagreement recorded: game-designer wanted the day-0 "?" suppressed; CD keeps it visible (condition C5) but throttled. ai-programmer and network-programmer differ on the journal mechanism (per-tick snapshot or Harmony vs unspecified); CD: name the owner, mechanism in follow-and-capture.md
Reviewed-Content-Hash: design/gdd/brain-decision-contract.md d974444ebdf7edc87f7bc8a04ab8520b097e0a5b
Reviewed-Content-Hash: design/registry/entities.yaml 8affacec68a62239a602b70f5bef48fa3b4f21fb
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/gdd/locomotion.md c880c13887494549b10e94d80313df3c77215272
Reviewed-Content-Hash: design/gdd/systems-index.md f7e52f16d26f8a8c2072d7d4f03a4d8776d8f758
Reviewed-Content-Hash: design/gdd/reviews/codex-review-2026-12-02.md 38d5665e11d6ce3627f1f14f96ac02071568381c
Reviewed-Content-Hash: docs/architecture/adr-0002-neural-brain-library.md 025f4ec2d16a60d21b56d2fc2e67f294d457c0b2

### Revision — 2026-12-03 (after the fourth review; user: "Sim, aplica")
All 11 blocking and the recommended items applied, including CD condition C6.
1. Demonstrations from the teacher's point of view (C6): the matcher builds candidates and features from the demonstrator's pre-action snapshot (position, the demonstrator's last two acted tiles, watering-can level; bag features 0); the golem's resource gates (NoWater, ReserveFull, BagFull, haul full-bag gate, caps) do not apply to matching; match key per type (tile, water body, chest). Interactions (18), case 18, AC-18 updated.
2. "Last tile acted on" defined: the last two tile actions (water, harvest) that ended Done today, per golem; refill, haul, wait and cancelled actions never change it.
3. Stale reservation key replaced by acquisitionId (States, Interfaces 17).
4. Falha row: step-net retry is the test scoring at rest (locomotion L9).
5. AC-25f: "seguia" and age judged at t_mudança; three timing cases.
6. Authorship: golem changes are marked by the host and never match; golems near the tile do not count; tool reach in tiles with 1-tile lag tolerance; multi-tile tool use attributed to one use.
7. Events that arrive before their world change wait up to observation_max_age_ticks.
8. Haul revalidation: Invalidated(NoTargetInArea) and Invalidated(NoChest) added to the closed list (plus RecentlyLost); caps not reapplied on revalidation.
9. Imitation is a sub-state of Seguindo: no Seguindo exit/entry, no follow-entry count, no Lost reset; errors below the threshold stay in Seguindo.
10. refill generated for every source, unreachable ones cut with Unreachable (matches AC-3/3b).
11. Fixtures: golem-demonstrado water 4/8 and empty bag; canteiro-retangular-60 has no mature crop and lists its non-tile candidates; AC-5b uses canteiro-80-misto so the wet-tile check can fail; AC-6d first case has no other legal work.
- Recommended applied: grid rebuilt per decision (trellis/ResourceClump changes have no SMAPI event); haul is work only with a full bag (causes consistent for any bag); Em execução and Seguindo rows; "caused by a player" defined, PerScreen capture state, main player screen, journal owned by system 11; work_left_frac ≤ 1 and wait features; index increments at the start of an accepted request; D3 p_k ≤ N_k; day-0 "?" visible but spaced (CD over game-designer), hesitation streak surfaced; imitation within imitation_radius (3) of the observed tile; header Status; registry seed note ("action" label, absolute day); systems-index risk cost 8.3 µs; AC-17 "exactly 1". New mask reason RecentlyLost (#11; TargetGone is the 12th) from the locomotion review.
- Not applied (AC hygiene, recorded for the next pass): AC-7d tie wording, AC-6a migration rule, 1e−6 vs bit-exact in AC-9/AC-21, Integração parts of AC-25d/25f, AC-19b untestable clause, AC-10b 20-point gap, matcher ownership AC-5c vs AC-18, and ACs for wake events, Revoked release, step-net growth, step seed labels and the harvest/chest journal.

## Review — 2026-12-03 (fifth round, after follow-and-capture) — Verdict: NEEDS REVISION
Review mode: full · Workflow: full
Scope signal: L
Specialists: game-designer, systems-designer, ai-programmer, qa-lead, network-programmer, creative-director (senior)
Blocking items: 19 | Recommended: 14
Summary: The round-4 fixes hold in the core (imitation as a sub-state of Seguindo in rule 11a, refill for every source, fixtures), but the contract now borders follow-and-capture and several rows were not updated to match it (States table Seguindo row, AC-25f judged at receipt, no `followedPlayerId`, event id, one clock). The matcher ("casador") has no owner and no defined results, and as written it cannot match haul (A3 never unlocks), has no no-area pass and ignores other golems' reservations. C6 partly met; CD-GDD-ALIGN re-stamped CONCERNS: met when items 7, 9, 10 and 18 close; approval needs C6 and items 1–4 closed together with the follow-and-capture fixes.
Prior verdict resolved: Partly — round-4 items 2, 3, 4, 6, 7, 10 and 11 hold (11 except the mojibake); 1, 5, 8, 9 partly
Findings:
- [BLOCKING] Border with follow-and-capture, States table row Seguindo ("Sai para Pedida, ou Em execução (imitação)") and the Pedida/Recuo exits: contradict rule 11a and F&C F7 (imitation is a sub-state of Seguindo)
- [BLOCKING] Border, AC-25f: events "recebido enquanto o golem segue outro jogador → descartado" and the age "medida pelo recebimento" judge at receipt, against F&C F8/O6/edge case 23 (judge at t_mudança with the Seguindo history)
- [BLOCKING] Border, Multiplayer and AC-25d: `followedPlayerId` missing from the replicated summary; a takeover (another player starts Follow) must push a summary
- [BLOCKING] Border, Multiplayer: event id "jogador + número de sequência" vs F&C (playerId, sessionNonce, seq); the 5th journal type is missing; scope of `observation_max_age_ticks` undefined here
- [BLOCKING] Casador: no owner and no result set; state that the contract owns it, 12 calls it, 18 consumes it; results Matched / Pruned / NoMatch / KindNotInTier; close OQ 6
- [BLOCKING] Casador with no area: the no-area pass is undefined and with the caps lifted T_tile goes negative at the bounds; define two passes and clamp
- [BLOCKING] Casador for haul: matches against the golem's bag, usable and marked chests, so a demonstration into an unmarked chest (allowed by the user's decision) yields NoMatch and A3 never unlocks
- [BLOCKING] Casador ignores other golems' reservations (rule 9): a tile reserved by another golem gives NoMatch for a correct demonstration; say whether reservations are lifted when matching
- [BLOCKING] Snapshot wording "estado do tick anterior" vs F&C S2a (state at t_mudança); rule 10 vs F&C O8 on which observations count
- [BLOCKING] Area filter drops chests and water sources from the style example and bag_frac is 0 during the lesson, so haul timing is unlearnable
- [BLOCKING] AC-5c: a wet tile has is_needed = 0 but F&C never records a watering of a wet tile, so the case the AC builds cannot come from a demonstration
- [BLOCKING] "Tempo" (l.313) defines one clock; F&C uses a running counter per host (AC-FC-33 cannot pass with the contract's clock)
- [BLOCKING] Multiplayer l.309 (a farmhand cannot lock a golem) depends on journal attribution that only exists during Seguindo; state what holds outside it
- [BLOCKING] Haul revalidation returns NoChest in one place and TargetGone in another; pick one
- [BLOCKING] Grid version undefined ("versão da grade"); define it (content hash or counter) so stale-check ACs can be built
- [BLOCKING] Cost: matcher passes and revalidation rebuild the grid outside the decision queue with no budget and no AC
- [BLOCKING] Border with locomotion, Perdido: "volta para o mestre" vs F&C F2 (the followed player, not the master)
- [BLOCKING] C6 is tested only in provisional AC-18; move the check into AC-5c (or a firm AC)
- [BLOCKING] Fixture `canteiro-80-misto` incomplete (wet/dry tiles and crops not listed) and AC-5b has no execution steps
- [RECOMMENDED] Mojibake duplicates at l.709 and AC-18 (round-4 item 11 remainder)
- [RECOMMENDED] Header dates and CD-GDD-ALIGN line do not mention C6; Overview l.18 stale; Dependencies call 10–12 "provisional/don't exist" and list 12 twice
- [RECOMMENDED] Registry: `observation_max_age_ticks`, `follow_distance`, `imitation_radius`, `hesitation_streak_max` unregistered; `wait_ticks` referenced_by incomplete
- [RECOMMENDED] Summary push triggers: doubt, Esperando, PeerConnected; exclusivity for host-local events
- [RECOMMENDED] Split-screen: `shouldTimePass` per screen (not verified); split-screen on a farmhand machine counts as remote
- [RECOMMENDED] "viu o mestre fazer" vs Q3 wording; NoWork(NoArea) reason missing
- [RECOMMENDED] IWorldView gaps; D3 measured from the demonstrator during a lesson
- [RECOMMENDED] D5 `has_last` vs rule 10; refill is_needed with ReserveFull lifted
- [RECOMMENDED] Rule 13 uses System.Random against the determinism rule; use the seeded generator
- [RECOMMENDED] AC hygiene (not applied in round 4, still present): 1e−6 vs ==, mixed unit/integration in AC-25d/25f/20b, AC-7d tie, AC-6a migration, AC-10b basis
- [RECOMMENDED] Rules without AC: wake events, step and step-imitation seeds, vision growth, harvest/chest journal
- [RECOMMENDED] Hesitation streak undefined; follow seed during imitation
- [RECOMMENDED] Iridium record size (~16 KB) not budgeted
- [RECOMMENDED] Disagreement recorded: systems-designer downgraded the snapshot wording (CD kept BLOCKING as a border item); caps merged into item 6; bag_frac folded into item 10; ai-programmer rated cost RECOMMENDED (CD: BLOCKING); Perdido upgraded to BLOCKING as a border; mojibake kept RECOMMENDED
Reviewed-Content-Hash: design/gdd/brain-decision-contract.md 61f154196bd5cdeb733104dc9f3414cf22d554cb
Reviewed-Content-Hash: design/registry/entities.yaml fbf2cf8fac11425e0a7cde00fd1c9013b5320602
Reviewed-Content-Hash: .claude/skills/design-review/SKILL.md 4dcc8b81162613c757144532f1b72708ab3ba27f
Reviewed-Content-Hash: design/gdd/follow-and-capture.md c019e8c2cee56b4ac820d72220d5dbd3bba3fce6
Reviewed-Content-Hash: design/gdd/locomotion.md 3cf3d8abe1f6ee6565e3b2e3822983f0cd639b16
Reviewed-Content-Hash: design/gdd/game-concept.md 696a18e0c2d0265d4a98b5160c26c6511dbb1122
Reviewed-Content-Hash: design/gdd/systems-index.md 63c80136a04b40bbdb20b5a49a3076f71b94ae74
Reviewed-Content-Hash: design/gdd/reviews/codex-review-2026-12-02.md 38d5665e11d6ce3627f1f14f96ac02071568381c
Reviewed-Content-Hash: docs/architecture/adr-0002-neural-brain-library.md 025f4ec2d16a60d21b56d2fc2e67f294d457c0b2
