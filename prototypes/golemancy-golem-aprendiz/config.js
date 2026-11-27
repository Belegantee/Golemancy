// PROTOTYPE - NOT FOR PRODUCTION
// Question: Ver o golem aprender me seguindo dá a sensação de mágica, e ele chega a uma competência útil em tempo razoável?
// Date: 2026-11-27
// Every tuning value lives here, each with value, min, max and step. The game reads them live
// through tune.<name> (index.html); the tweak panel, an add-on, writes them back here.
window.CONFIG = {
  seed: 1, // every gameplay random call reads rng(), seeded from this (or ?seed= in the address)
  volume: { value: 0.5, min: 0, max: 1, step: 0.05 },

  // ---- Day and goal ----
  day_seconds:    { value: 180, min: 60, max: 600, step: 10 },  // real seconds from 06:00 to 22:00
  days:           { value: 7, min: 3, max: 14, step: 1 },       // days to reach the target
  target:         { value: 90, min: 20, max: 300, step: 5 },    // crops to ship by the last night
  fieldB_day:     { value: 3, min: 1, max: 7, step: 1 },        // morning the east plot opens

  // ---- Farmer ----
  player_speed:   { value: 4.2, min: 2, max: 8, step: 0.1 },    // tiles per second
  energy_max:     { value: 24, min: 6, max: 80, step: 1 },      // actions per day (plant, water, harvest)
  player_water:   { value: 20, min: 1, max: 100, step: 1 },     // pours your watering can holds

  // ---- Golem body ----
  golem_scale:    { value: 1.4, min: 0.8, max: 2.5, step: 0.1 },  // drawn size relative to the farmer
  golem_speed:    { value: 2.6, min: 1, max: 6, step: 0.1 },    // tiles per second
  golem_water:    { value: 8, min: 1, max: 60, step: 1 },       // pours its reserve holds (stone tier: small)
  golem_capacity: { value: 6, min: 1, max: 20, step: 1 },       // crops carried before it must deliver
  act_time:       { value: 0.45, min: 0.1, max: 2, step: 0.05 },// seconds per watering / harvest
  hesitate_max:   { value: 1.3, min: 0, max: 4, step: 0.1 },    // pause when the brain is unsure (seconds)
  follow_radius:  { value: 3, min: 1, max: 8, step: 1 },        // tiles it may reach while imitating at your side
  imitate_after:  { value: 3, min: 1, max: 10, step: 1 },       // demonstrations before it tries alongside you
  imitate_cooldown:{ value: 1.4, min: 0.3, max: 6, step: 0.1 }, // seconds between attempts while following

  // ---- Brain (decision network) ----
  hidden:         { value: 12, min: 4, max: 32, step: 1 },      // hidden units (fixed per run)
  lr_bc:          { value: 0.06, min: 0.005, max: 0.3, step: 0.005 },  // imitation learning rate
  lr_rl:          { value: 0.06, min: 0, max: 0.2, step: 0.005 },      // practice (reinforcement) rate
  night_epochs:   { value: 20, min: 0, max: 80, step: 1 },      // passes over the day's demonstrations at night
  temperature:    { value: 0.35, min: 0.05, max: 2, step: 0.05 },// sampling softness: lower = more decisive
  pretrain_examples:{ value: 260, min: 0, max: 2000, step: 20 },// synthetic expert examples for the starter brain
  pretrain_epochs:{ value: 2, min: 0, max: 20, step: 1 },       // passes for the starter brain ("lightly trained")
  doubt_spread:   { value: 3, min: 0.5, max: 10, step: 0.25 },   // score gap (best vs median) that reads as fully sure
  skill_window:   { value: 16, min: 4, max: 60, step: 1 },      // recent decisions that set posture and core

  // ---- Rewards while practising ----
  reward_good:    { value: 1, min: 0, max: 3, step: 0.1 },      // watering a dry crop / harvesting a ripe one
  reward_waste:   { value: -0.6, min: -3, max: 0, step: 0.1 },  // watering an already wet tile
  reward_wait:    { value: -0.15, min: -2, max: 0, step: 0.05 },// standing idle
  reward_deliver: { value: 0.25, min: 0, max: 2, step: 0.05 },  // per crop shipped
  reward_refill:  { value: 1.2, min: 0, max: 4, step: 0.1 },    // refilling an empty reserve while dry crops wait (scaled by how empty)
  step_cost:      { value: 0.03, min: 0, max: 0.3, step: 0.01 },// per tile walked

  // ---- Area proposal ----
  area_dilate:    { value: 1, min: 0, max: 3, step: 1 },        // tiles grown around what you worked
};
