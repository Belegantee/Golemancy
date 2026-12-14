// PROTOTYPE - NOT FOR PRODUCTION
// Question: Inside the real game, does watching a golem learn by following you feel like magic, and
// does it reach useful watering/harvesting in your own style in reasonable time?
// Date: 2026-12-04
//
// Glues the spikes together: entity and follow (Spike 2), learned steps (Spike 4), capture by state diff + evidence (Spike 1),
// the MLP brain (Spike 3), watering and harvesting through game code (tool-body spike), and the PixelLab
// stone golem drawn at 2x. The whole stone tier: water (A1, with learned refill), harvest (A2), store in a
// chest (A3, learned; full-bag fallback) and clear weeds and twigs (A4, only in idle time).
// Keys: G spawn/remove, K follow on/off, L edit area, J summary, F7 ripen crops, F6 reset brain.
using GolemancyWalkSpike;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Characters;
using StardewValley.GameData.Buildings;
using StardewValley.Menus;
using StardewValley.Mods;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using SObject = StardewValley.Object;

namespace GolemancyApprentice
{
    /// <summary>The golem's hands as far as Crop.harvest is concerned. Never placed in the world (tool-body spike).</summary>
    internal sealed class GolemHands : JunimoHarvester
    {
        public readonly List<Item> Got = new();
        public override void tryToAddItemToHut(Item i) => this.Got.Add(i);
    }

    internal struct Soil { public bool HasCrop, Watered, Ready; public string HarvestId, SeedId; }

    /// <summary>Where the copper golem's bucket is (quick spec, "Água por tier": it lives in the golem's house).</summary>
    internal enum BucketAt { Home, Carried, Ground }

    /// <summary>
    /// The game's own "push to pass" rule (FarmAnimal.farmerPushing: about 60 ticks of pushing, then the pusher may
    /// walk through). One per pair of bodies: player into golem, golem into player, and later golem into golem.
    /// </summary>
    internal sealed class Push
    {
        public const int TicksToPass = 60;
        private int ticks;
        private long lastTick = -100;
        /// <summary>True once the pusher has pushed long enough and may walk through.</summary>
        public bool Through { get; private set; }

        /// <summary>One tick of pushing. A pause of more than 10 ticks starts the count over.</summary>
        public bool Pushing(long now)
        {
            if (now - this.lastTick > 10) this.ticks = 0;
            this.lastTick = now;
            if (++this.ticks >= TicksToPass) this.Through = true;
            return this.Through;
        }

        /// <summary>The bodies came apart: next time they block again.</summary>
        public void Apart() { this.ticks = 0; this.Through = false; }
    }

    /// <summary>A path you showed the golem by walking it with the golem following. It works both ways.</summary>
    internal sealed class Trail
    {
        public string Loc;
        public List<Point> Pts = new();
        public int Fails;
    }

    /// <summary>One of your steps as the step net saw it: the features of each legal move and which one you took.</summary>
    internal sealed class StepDemo
    {
        public List<float[]> X { get; set; } = new();
        public float[] Q { get; set; }
    }

    internal sealed class SaveModel
    {
        public Mlp Net { get; set; }
        public List<Demo> Demos { get; set; } = new();
        public List<string> Unlocked { get; set; } = new();
        public int AreaX0 { get; set; } = int.MaxValue;
        public int AreaY0 { get; set; } = int.MaxValue;
        public int AreaX1 { get; set; } = int.MinValue;
        public int AreaY1 { get; set; } = int.MinValue;
        public List<string> AreaTiles { get; set; } = new();
        public bool GolemExists { get; set; }
        public int Nights { get; set; }
        public string GolemName { get; set; }
        public bool HousePlaced { get; set; }
        public bool LoreIntroSeen { get; set; }
        public int LoreTutorialStep { get; set; }
        public int RobinStudyStartedDay { get; set; }
        public bool RobinStudyFinished { get; set; }
        /// <summary>The tier of the house the last morning ("pedra", "cobre"), so the morning after Robin's upgrade says so once.</summary>
        public string HouseTierSeen { get; set; } = "pedra";
        /// <summary>The day (DaysSinceStart) you first showed it a work activity; 0 = never. Leisure starts the day after.</summary>
        public int FirstWorkDemoDay { get; set; }
        /// <summary>Area mode: works only inside the marked area. Off (default) = free mode, the whole farm (user decision 2026-12-06).</summary>
        public bool UseArea { get; set; }
        /// <summary>Paths the player walked with the golem following after it asked for help ("Location|x,y;x,y;..."), newest first, at most 6.</summary>
        public List<string> Trails { get; set; } = new();
        /// <summary>Your steps the step net learned from (2026-12-10): features and the move you made, replayed on load.</summary>
        public List<StepDemo> Steps { get; set; } = new();
        /// <summary>Watering from afar (2026-12-10), discovered, not given: how many times it saw water reach d tiles.</summary>
        public Dictionary<int, int> ReachSeen { get; set; } = new();
        /// <summary>Its tries at pouring from d tiles away that worked, and that failed (water on the ground).</summary>
        public Dictionary<int, int> ReachWorked { get; set; } = new();
        public Dictionary<int, int> ReachFailed { get; set; } = new();
        /// <summary>How far it knows its water reaches. Everyone starts at 1: next to the tile, like the stone golem.</summary>
        public int ReachKnown { get; set; } = 1;
        /// <summary>
        /// Where to stand to water (2026-12-11), discovered: pours that wet 2+ tiles by chance, the idea, the tries (stand so the
        /// row catches the most dry tiles) against its usual pours, and what an extra tile is worth in steps once it knows.
        /// </summary>
        public int AimSeen { get; set; }
        public int AimTryN { get; set; }
        public float AimTryWet { get; set; }
        public int AimPlainN { get; set; }
        public float AimPlainWet { get; set; }
        public int AimStepsN { get; set; }
        public float AimSteps { get; set; }
        /// <summary>0: does not know. Otherwise how many steps of walk one more dry tile in the pour is worth to it.</summary>
        public float AimWeight { get; set; }
        /// <summary>
        /// What goes in each chest (2026-12-10), learned by watching, copper on: "loc|x,y" → kind of item → how sure.
        /// It looks inside when it opens a chest, and counts what you put in and what you move from one chest to another.
        /// </summary>
        public Dictionary<string, Dictionary<string, float>> ChestKinds { get; set; } = new();
        /// <summary>Your places (2026-12-10): where you stop, "loc|x,y|times".</summary>
        public List<string> Places { get; set; } = new();
        /// <summary>Your fastest walk between two of your places, in ticks: "loc|ax,ay>bx,by".</summary>
        public Dictionary<string, int> Routes { get; set; } = new();
        /// <summary>Copper: farm tiles it saw tilled ("x,y"), so it tills them again when the dirt goes back to grass.</summary>
        public List<string> Field { get; set; } = new();
        /// <summary>Copper: seeds it saw you plant (rule B5: it only takes from a chest what it saw you use for that task).</summary>
        public List<string> SeedsSeen { get; set; } = new();
        /// <summary>Copper: the seed you planted last; it prefers it.</summary>
        public string LastSeed { get; set; }
        /// <summary>Copper: water left in the bucket when it was put away.</summary>
        public int BucketWater { get; set; }
        /// <summary>Copper: where you usually work ("loc|x,y" of every action it saw you do, newest last), a feature of the net.</summary>
        public List<string> Habit { get; set; } = new();
        /// <summary>
        /// Copper's small field idea (quick spec proposals, 2a): how much each preference weighs when it picks a 3x3 for the
        /// seeds waiting in a chest: [near your fields, near water, off your paths]. Your yes and no change them.
        /// </summary>
        public float[] PlotW { get; set; } = { 1f, 0.5f, 1f };
        /// <summary>Centers ("x,y") of 3x3s you said no to: it does not propose near them again.</summary>
        public List<string> PlotRefused { get; set; } = new();
        public int PlotYes { get; set; }
        public int PlotNo { get; set; }
        /// <summary>The day (total days) of its last idea, so loading the save does not ask again the same day.</summary>
        public int PlotDay { get; set; } = -1;
        /// <summary>
        /// Copper watching how you till (user 2026-12-11: it only gathers knowledge, the iron golem uses it). For each tile you
        /// till: [distance to your fields, distance to water, on your paths], each 0..1, summed; and the same for tiles you could
        /// have tilled around you, so the difference says what you prefer.
        /// </summary>
        public int TillSeenN { get; set; }
        public float[] TillSeenF { get; set; } = new float[3];
        public float[] TillBaseF { get; set; } = new float[3];
        /// <summary>The usual size of your fields (median width and height of the tilled patches on the farm), seen at night.</summary>
        public int TillShapeW { get; set; }
        public int TillShapeH { get; set; }
        /// <summary>Iron: the size of the last field you marked for its idea; it proposes that size next time.</summary>
        public int PlotSizeW { get; set; }
        public int PlotSizeH { get; set; }
        /// <summary>Iron: tiles of fields you approved that it still has to till ("x,y"), seed or not.</summary>
        public List<string> PlotTodo { get; set; } = new();
    }

    /// <summary>Tunable values (config.json).</summary>
    internal sealed class ModConfig
    {
        /// <summary>The golem's tier: "pedra" (stone) or "cobre" (copper: bucket, till, plant, forage; art in assets/cobre/).</summary>
        public string Tier { get; set; } = "pedra";
        /// <summary>Copper: how many tiles it tills per day at most (quick spec action-risk: repetition makes tilling riskier).</summary>
        public int TillPerDay { get; set; } = 24;
        /// <summary>Copper: on each extra try it feels along the fence this long (the stone golem uses FeelSteps), and keeps what it found as a trail.</summary>
        public int CopperFeelSteps { get; set; } = 40;
        /// <summary>Copper: it watches you without being called while you are this close (tiles) on its map: it learns what you do and the ways you walk.</summary>
        public int WatchRange { get; set; } = 10;
        /// <summary>Copper: a way you walk becomes a trail after it saw you walk it this many times.</summary>
        public int WalksToLearn { get; set; } = 2;
        /// <summary>How long (ms) per frame the golem may spend studying a new lesson. Studying is spread over frames so the game never freezes; on a weak PC it just learns a bit slower.</summary>
        public double StudyMsPerTick { get; set; } = 2;
        /// <summary>Copper: small 3x3 fields it may propose per day for seeds waiting in a chest (quick spec proposals, 2a). 0 turns it off.</summary>
        public int PlotProposalsPerDay { get; set; } = 1;
        /// <summary>The longest (ms) the night study may take while the day ends. A weak PC studies fewer rounds instead of freezing longer.</summary>
        public int NightStudyMs { get; set; } = 1500;
        /// <summary>When lost, the golem stops and asks for help instead of only giving up the target for a while (test 2026-12-08).</summary>
        public bool AskForHelp { get; set; } = true;
        /// <summary>How often the "lost" balloon shows while it waits for you, in seconds.</summary>
        public int HelpBalloonSeconds { get; set; } = 5;
        /// <summary>When it feels lost, how many more times it tries again (from where it is, forgetting where it went) before asking for help. User 2026-12-08: it asked for help too easily.</summary>
        public int ExtraTriesBeforeHelp { get; set; } = 2;
        /// <summary>On each extra try, how many steps it feels along the fence before giving up that try. User 2026-12-08: "um pouquinho, não muito".</summary>
        public int FeelSteps { get; set; } = 12;
        /// <summary>Shows where the golem wants to go while it waits for help or follows you there: an arrow at the edge of the screen, or a mark on the place.</summary>
        public bool ShowGoalMarker { get; set; } = true;
    }

    public sealed class ModEntry : Mod
    {
        // tuning (prototype: hardcoded on purpose)
        private const float Speed = 2.5f;
        private const double Temperature = 0.35, MinP = 0.05, DoubtEmote = 0.55;
        private const int FollowStop = 2, MatchWindow = 6, PendingExpiry = 12, WaterReach = 6, HandReach = 2;
        private const int FrameTicks = 6, ActFrames = 9, DecideEvery = 20;
        private const int LeisureRadius = 12; // how far it notices weeds and twigs in its free time
        private const int CurfewTime = 1900;  // the golem walks home at 7 pm (unless it is following you)
        private const int HouseW = 3, HouseH = 3; // footprint (user decision 2026-12-04: 3 wide; the 4-tile-wide 2x art overhangs half a tile each side)
        private const int ArtDrop = 32;        // px the 2x art sits lower than the footprint, onto the game's building shadow
        private const string NotesQuest = "Golemancy.ApprenticePrototype_Notes";
        private const string StudyQuest = "Golemancy.ApprenticePrototype_Study";
        private const string HouseId = "Golemancy.ApprenticePrototype_GolemHouse";
        private const string HouseAsset = "Mods/Golemancy.ApprenticePrototype/GolemHouse";
        // the copper house: Robin's upgrade of the stone one (quick spec golem-lore-e-economia, "Pedra para cobre")
        private const string HouseCopperId = "Golemancy.ApprenticePrototype_GolemHouseCopper";
        private const string HouseCopperAsset = "Mods/Golemancy.ApprenticePrototype/GolemHouseCopper";
        /// <summary>Set on the host when Robin finishes studying Mara's notes: it opens the upgrade in her construction menu.</summary>
        private const string StudyDoneMail = "Golemancy.ApprenticePrototype_StudyDone";
        /// <summary>How long Robin studies the notes, counting the day you hand them over (user 2026-12-12: 14 was too long).</summary>
        private const int StudyDays = 3;

        // tier (quick spec golem-activities-and-tiers): the copper golem carries a bucket (11 waterings, a row of 3 per
        // watering, like the copper can), carries more, tills and plants (row of 3, like the copper hoe) and forages.
        // The tier comes from the house (Robin upgrades it); config "Tier" above "pedra" forces it for tests.
        private string houseTier = "pedra";
        private string TierNow => string.Equals(this.config.Tier, "pedra", StringComparison.OrdinalIgnoreCase) ? this.houseTier : this.config.Tier;
        /// <summary>Copper, or iron (iron does everything copper does; it reuses the copper art in the prototype).</summary>
        private bool Cobre => string.Equals(this.TierNow, "cobre", StringComparison.OrdinalIgnoreCase) || this.Ferro;
        /// <summary>Iron: not in the prototype yet; only the small field idea waits for it (quick spec proposals, 2a).</summary>
        private bool Ferro => string.Equals(this.TierNow, "ferro", StringComparison.OrdinalIgnoreCase);
        private int WaterMax => this.Cobre ? 11 : 8;        // stone: 8 in cupped hands; copper: 11 in the bucket
        private int BagMax => this.Cobre ? 20 : 10;         // ITEMS it carries (stone: user decision 2026-12-04; copper: "maior")
        private int Reach => this.Cobre ? 3 : 1;
        private const int ReachIdeaAfter = 3, ReachLearnAfter = 2, ReachMaxIdea = 5;
        private Point? waterStand;     // where it chose to pour from (not next to the tile)
        private Point waterStandFor;
        private int waterTry;          // >0: this pour is a try from that many tiles
        private bool waterAim;         // this pour is a try at standing for the most dry tiles
        private int waterWalk;         // steps from where it was to where it pours            // tiles per watering or tilling: the tool of the tier level
        private int TierMaxRisk => this.Cobre ? 2 : 0;       // stone: risk 0 only; copper: tills (1) and plants (2)

        // "Não mexa" mark and the risk lock (quick spec action-risk-and-stamp, MVP scope). In the MVP the mark is a button in
        // the chest menu (user decision 2026-12-06), not a stamp item; the stamp tool can come back with trees and ground.
        private const string OldStampQid = "(O)Golemancy.ApprenticePrototype_Stamp";   // the item of the first try, removed on load
        private const string NoTouchKey = "Golemancy.ApprenticePrototype/NaoMexa";
        private const int StampShowTicks = 120;   // StampShowSeconds = 2
        private static readonly Dictionary<Act, int> ActRisk = new()
        {
            [Act.Water] = 0, [Act.Harvest] = 0, [Act.Clear] = 0, [Act.Refill] = 0, [Act.Store] = 0, [Act.Forage] = 0,
            [Act.Till] = 1,    // risk 1: only in a tidy shape (rule B3)
            [Act.Plant] = 2,   // risk 2: only seeds it saw you plant (rule B5)
        };
        private int stampShowTicks;

        // house: a real building (Robin can move it; collision and save come from the game), drawn by us at 2x
        private Texture2D houseArt, houseCopperArt;
        private bool inside, goingHome;
        private int introStage, introTicks; // 1 dormindo, 2 despertando, 3 levantando
        private int homeTries;
        private Action deferred;              // opened on the next free tick (a dialogue cannot open another from its callback)
        private Point? dragStart;             // marking the area: where the mouse went down
        private bool dragAdd;                 // the drag adds (started outside the area) or removes (started inside)

        private static readonly Point[] Dirs = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };
        private readonly Random rng = new(12345);

        // golem
        private bool exists, following, editArea, refilling, spilling;
        private int water;
        private Point refillWater;
        private readonly HashSet<Point> area = new();
        private string golemLoc;
        private Vector2 pixel;
        // the golem takes up space like the game's NPCs and animals (user request 2026-12-08)
        private readonly Push playerIntoGolem = new(), golemIntoPlayer = new();
        private Vector2 lastPlayerPos;
        private string lastPlayerLoc;
        private readonly StepPolicy stepPolicy = new();
        private Point? stepOrigin, stepDestination, walkGoal, teacherWalkTile;
        private Point? openedGate;          // a gate the golem opened itself and still has to close behind it
        private string openedGateLoc;
        private int gateWait;               // ticks it waits in front of a gate it just opened
        private int clearWait;              // ticks left of clearing debris that stood in its way (2026-12-10)
        private int walkBudget, repeatedSteps, bestWalkDistance, teacherHeading = -1;
        private readonly HashSet<Point> tripVisited = new();
        private readonly Dictionary<(Act Action, Point Tile), long> unreachableUntil = new();
        private long nextStepTick;
        private string facing = "south";
        private string anim = "idle";
        private int animTick, actTicksLeft, pauseTicks, bubbleTicks;
        private string bubble;                         // a balloon id (assets/baloes/<id>.png), or plain text
        private int bubbleAge;
        private long nextQuietEmote;
        private Cand pending;
        private bool pendingScripted;                     // a fallback action, not chosen by the net
        private Point? golemLast, golemPrev;
        private readonly List<Item> bag = new();
        private GolemHands hands;
        private string stuckReason;
        // asking for help (test 2026-12-08): lost, it stops and waits for you; "follow me" turns the walk into a lesson
        private ModConfig config = new();
        private bool askingHelp;
        private Point helpGoal;
        private int feelSteps, feelHand, feelStartDistance;              // feeling along the fence on a retry (simulator "tatear")
        private bool feelTouching;
        private static readonly Point[] Clockwise = { new(0, -1), new(1, 0), new(0, 1), new(-1, 0) };
        private int helpTries;                                     // extra tries used on this trip before asking for help
        private Texture2D arrowArt;                                // drawn at runtime: the goal marker arrow
        private Point? demoGoal;                                   // where you are taking it after it asked for help
        private readonly List<Point> demoPath = new();
        private readonly List<Trail> trails = new();
        private Trail activeTrail;
        private int trailIdx, trailEnd, trailProgress;
        private Point? trailFor;
        private Point Tile => new((int)((this.pixel.X + 32) / 64), (int)((this.pixel.Y + 32) / 64));

        // copper tier: the bucket, errands done before an action (fetch the bucket, set it down, take seeds) and poses
        private BucketAt bucketAt = BucketAt.Home;
        private Point bucketTile;                // where it set the bucket down (it stands on this tile, facing bucketFacing)
        private string bucketFacing = "south", bucketLoc;
        private string errand;                   // "getbucket", "dropbucket", "homebucket", "seeds"
        private Point errandTile;
        private bool errandBusy;                 // the errand's animation is playing
        private int tillsToday;
        private readonly List<Point> feelTrip = new();   // copper: where it walked since it started feeling the fence
        private bool feelTripOn;
        private string pose;                     // a short one-off animation over everything (think, celebrate)
        private int poseTicks, poseTotal;
        private readonly Dictionary<Vector2, string> forage = new();      // spawned forage per tile (capture)
        private Texture2D bucketFull, bucketEmpty;
        private Dictionary<Vector2, string> teacherForage;   // the forage before your last move (capture)

        // capture
        private readonly Dictionary<Vector2, Soil> soil = new();
        private readonly Dictionary<Vector2, string> debris = new();          // weeds/twigs per tile
        private readonly Dictionary<Vector2, Dictionary<string, int>> chestSnap = new();
        private readonly Dictionary<string, (string Kind, string Name)> kindOf = new();          // item id → its kind, from items seen
        private readonly List<(long Tick, string Id, Point From)> chestTakes = new();             // what you took out of a chest
        private const float ChestKnowAt = 2f;
        private string soilLoc;
        private int lastWater = -1; private long lastCanDropTick = -999; private int canDropBudget; private float lastCanFrac = 1f;
        private long lastToolTick = -999;
        private readonly List<(long Tick, string Id)> recentAdds = new();
        private readonly List<(long Tick, string Id)> recentRemoves = new();
        private readonly List<(long Tick, string Id)> recentSeedUse = new();   // seeds (category -74) that left your hands
        private Dictionary<string, int> seedCounts;
        private int playerLoot;   // items you gathered since your last trip to a chest: your "bag", as the golem sees it   // your seeds at the last look, to see one leave your hands
        private readonly List<(long Tick, Point Tile, string Id, View View)> pendingHarvests = new();
        private Point? teacherLast, teacherPrev;
        private long tick;

        // brain
        private SaveModel data = new();
        private Mlp testActionNet;
        private int demosToday, decisionsToday, doubtfulToday;
        /// <summary>Lessons it already knew, in a row; one in every <see cref="KeepOneKnownIn"/> is kept for the night.</summary>
        private int knewInARow;
        private const double KnewConfidence = 0.6;
        private const int KeepOneKnownIn = 4;
        /// <summary>Lessons waiting to be studied, a little each frame (see <see cref="ModConfig.StudyMsPerTick"/>).</summary>
        private readonly Queue<Action> study = new();
        private const int StudyQueueMax = 3000;

        // art
        private readonly Dictionary<string, List<(Texture2D Tex, int Feet, float Cx)>> frames = new();
        private readonly Dictionary<Texture2D, int> headRow = new();          // first opaque row of each frame
        private readonly Dictionary<string, Texture2D> balloons = new();

        public override void Entry(IModHelper helper)
        {
            this.config = helper.ReadConfig<ModConfig>();
            helper.Events.GameLoop.GameLaunched += (_, _) => this.LoadArt();
            helper.Events.GameLoop.SaveLoaded += (_, _) => { this.LoadData(); if (Context.IsMainPlayer) this.RefreshStudyQuest(); this.RemoveOldStamp(); };
            helper.Events.GameLoop.DayStarted += this.OnDayStarted;
            helper.Events.GameLoop.DayEnding += this.OnDayEnding;
            helper.Events.GameLoop.Saving += (_, _) => this.WriteData();
            helper.Events.GameLoop.ReturnedToTitle += (_, _) =>
            {
                this.exists = false;
                this.data = new SaveModel();
                this.testActionNet = null;
                this.introStage = this.introTicks = 0;
            };
            helper.ConsoleCommands.Add("golem_cerebro_teste",
                "Troca temporariamente a rede de ações. Use dia1, dia30 ou original.", this.OnTestBrainCommand);
            helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
            helper.Events.Player.InventoryChanged += this.OnInventoryChanged;
            helper.Events.Input.ButtonPressed += this.OnButtonPressed;
            helper.Events.Display.RenderedStep += (_, e) => { if (e.Step == RenderSteps.World_Sorted) this.Draw(e.SpriteBatch); };
            helper.Events.Display.RenderedHud += (_, e) => this.DrawHoverName(e.SpriteBatch);
            helper.Events.Display.RenderedActiveMenu += (_, e) => this.DrawNoTouchButton(e.SpriteBatch);
            helper.Events.Content.AssetRequested += this.OnAssetRequested;
            helper.Events.Display.MenuChanged += this.OnMenuChanged;
            helper.Events.Input.ButtonReleased += this.OnButtonReleased;
            this.Monitor.Log("Golem aprendiz pronto. Clique com o botão direito no golem para falar com ele.", LogLevel.Info);
        }

        // ---------------------------------------------------------------- house (a Data/Buildings entry)
        private void OnAssetRequested(object sender, AssetRequestedEventArgs e)
        {
            if (e.NameWithoutLocale.IsEquivalentTo("Data/Quests"))
                e.Edit(asset =>
                {
                    var quests = asset.AsDictionary<string, string>().Data;
                    quests[NotesQuest] = $"Basic/{this.Helper.Translation.Get("quest.notes.title")}/{this.Helper.Translation.Get("quest.notes.description")}/{this.Helper.Translation.Get("quest.notes.objective")}/-1/-1/0/-1/false";
                    quests[StudyQuest] = $"Basic/{this.Helper.Translation.Get("quest.study.title")}/{this.Helper.Translation.Get("quest.study.description")}/{this.Helper.Translation.Get("quest.study.objective", new { date = this.StudyDoneDate() })}/-1/-1/0/-1/false";
                });
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Buildings"))
                e.Edit(asset =>
                {
                    var dict = asset.AsDictionary<string, BuildingData>().Data;
                    // Robin's upgrade, like the game's own (Coop -> Big Coop): her menu, the price, the materials and the
                    // days of work; the morning it ends, the golem is copper and keeps everything it learned
                    dict[HouseCopperId] = new BuildingData
                    {
                        Name = this.Helper.Translation.Get("house.copper.name"),
                        Description = this.Helper.Translation.Get("house.copper.description"),
                        Texture = HouseCopperAsset,
                        Size = new Point(HouseW, HouseH),
                        Builder = "Robin",
                        BuildingToUpgrade = HouseId,
                        BuildCondition = $"PLAYER_HAS_MAIL Host {StudyDoneMail}",
                        BuildCost = 2000,
                        BuildDays = 2,
                        // Robin's menu has room for the price and 3 materials only (a 4th fell out of the box, test 2026-12-12),
                        // so the wood of the recipe was dropped
                        BuildMaterials = new List<BuildingMaterial>
                        {
                            new() { ItemId = "(O)390", Amount = 100 },  // stone
                            new() { ItemId = "(O)334", Amount = 5 },    // copper bar
                            new() { ItemId = "(O)535", Amount = 5 },    // geode
                        },
                        FadeWhenBehind = false,
                    };
                    dict[HouseId] = new BuildingData
                    {
                        Name = this.Helper.Translation.Get("house.stone.name"),
                        Description = this.Helper.Translation.Get("house.stone.description"),
                        Texture = HouseAsset,
                        Size = new Point(HouseW, HouseH),
                        Builder = "Robin",          // Robin is the one who moves it
                        BuildCondition = "FALSE",   // not in her construction list: the first one comes with the farm
                        FadeWhenBehind = false,     // our 2x art on top does not fade, so neither does the base
                        // DrawShadow stays on: the game shadow falls on the row in front, and the 2x art is drawn ArtDrop px lower to sit on it
                    };
                });
            else if (e.NameWithoutLocale.IsEquivalentTo(HouseAsset))
                e.LoadFrom(() => this.SmallHouse(this.HouseArt(false)), AssetLoadPriority.Exclusive);
            else if (e.NameWithoutLocale.IsEquivalentTo(HouseCopperAsset))
                e.LoadFrom(() => this.SmallHouse(this.HouseArt(true)), AssetLoadPriority.Exclusive);
        }

        /// <summary>
        /// The building's own texture: the 2x art halved (64x80), so Robin's menu shows it at the right size. In the
        /// world we draw the full 128x160 art on top at 2x (art bible 3.3a), covering this one exactly.
        /// </summary>
        private Texture2D SmallHouse(Texture2D art)
        {
            int w = art.Width, h = art.Height;
            var src = new Color[w * h]; art.GetData(src);
            var dst = new Color[(w / 2) * (h / 2)];
            for (int y = 0; y < h / 2; y++)
                for (int x = 0; x < w / 2; x++)
                {
                    // a pixel only when the whole 2x2 block is solid: the small silhouette stays inside the big art,
                    // so the 2x drawing on top covers it completely (no jagged rim around the house)
                    // the game draws this texture from the footprint's left edge, bottom-aligned; our 2x art sits ArtOffsetX
                    // to the side and ArtDrop lower. Sample the art where it really is over each small pixel, so it stays covered.
                    int ax = (4 * x - ArtOffsetX(w)) / 2, ay = (4 * y - ArtDrop) / 2;
                    bool solid = ax >= 0 && ay >= 0 && ax + 1 < w && ay + 1 < h;
                    if (solid)
                        foreach (var (ox, oy) in new[] { (0, 0), (1, 0), (0, 1), (1, 1) })
                            if (src[(ay + oy) * w + ax + ox].A < 255) solid = false;
                    dst[y * (w / 2) + x] = solid ? src[ay * w + ax] : Color.Transparent;
                }
            var tex = new Texture2D(Game1.graphics.GraphicsDevice, w / 2, h / 2);
            tex.SetData(dst);
            return tex;
        }

        private static Building FindHouse(Farm farm) => farm?.buildings.FirstOrDefault(b => b.buildingType.Value is HouseId or HouseCopperId);

        /// <summary>
        /// The golem's tier comes from its house: Robin's upgrade finishes overnight, so each morning looks at it. A change
        /// reloads the golem's art; the first morning as copper says so once. Saves where Robin finished studying before
        /// the upgrade existed get the flag that opens it in her menu.
        /// </summary>
        private void UpdateTierFromHouse()
        {
            if (Context.IsMainPlayer && this.data.RobinStudyFinished && !Game1.MasterPlayer.mailReceived.Contains(StudyDoneMail))
                Game1.MasterPlayer.mailReceived.Add(StudyDoneMail);
            string before = this.TierNow;
            Building house = FindHouse(Game1.getFarm());
            this.houseTier = house?.buildingType.Value == HouseCopperId ? "cobre" : "pedra";
            if (this.TierNow != before)
            {
                this.frames.Clear();
                this.LoadArt();
                this.Monitor.Log($"[TIER] o golem agora é {this.TierNow}", LogLevel.Info);
            }
            if (this.houseTier == "cobre" && this.data.HouseTierSeen != "cobre" && this.exists)
            {
                this.deferred = () => Game1.drawObjectDialogue(this.Helper.Translation.Get("upgrade.copper.done", new { name = this.GolemName }));
            }
            this.data.HouseTierSeen = this.houseTier;
        }

        /// <summary>The 2x art of the stone house or of the copper one (design/art/pixellab/casinha/v2/).</summary>
        private Texture2D HouseArt(bool copper) => copper
            ? this.houseCopperArt ??= this.Helper.ModContent.Load<Texture2D>("assets/house/house-copper.png")
            : this.houseArt ??= this.Helper.ModContent.Load<Texture2D>("assets/house/house.png");

        /// <summary>The tile in front of the house door, where the golem comes out in the morning and goes in at night.</summary>
        private static Point HouseDoor(Building b) => new(b.tileX.Value + 1, b.tileY.Value + b.tilesHigh.Value);

        /// <summary>
        /// The starting house, glued to the main farmhouse (user decision 2026-12-04): tries the right side, then the left,
        /// bottom-aligned with the farmhouse, then moving up and away a little. Works on farm maps changed by other mods
        /// because it only looks at where the farmhouse is and which tiles are free.
        /// </summary>
        private Building PlaceHouse(Farm farm)
        {
            Building home = farm.GetMainFarmHouse();
            if (home == null) return null;
            int hx = home.tileX.Value, hy = home.tileY.Value, hw = home.tilesWide.Value, hh = home.tilesHigh.Value;
            for (int gap = 0; gap <= 2; gap++)
                for (int up = 0; up <= hh; up++)
                    foreach (var at in new[] { new Point(hx + hw + 1 + gap, hy + hh - HouseH - up), new Point(hx - HouseW - 1 - gap, hy + hh - HouseH - up) })
                    {
                        if (!this.FootprintFree(farm, at)) continue;
                        for (int x = at.X; x < at.X + HouseW; x++)
                            for (int y = at.Y; y < at.Y + HouseH; y++)
                            { var v = new Vector2(x, y); farm.objects.Remove(v); farm.terrainFeatures.Remove(v); }
                        Building b = Building.CreateInstanceFromId(HouseId, new Vector2(at.X, at.Y));
                        farm.buildings.Add(b);
                        this.Monitor.Log($"[CASA] casa posta em {at}, colada à casa principal ({hx},{hy} {hw}x{hh}).", LogLevel.Info);
                        return b;
                    }
            this.Monitor.Log("[CASA] não achei 4x3 tiles livres ao lado da casa principal; o golem fica sem casa até a Robin pôr uma.", LogLevel.Warn);
            return null;
        }

        private bool FootprintFree(Farm farm, Point at)
        {
            var area = new Rectangle(at.X * 64 - 32, at.Y * 64, HouseW * 64 + 64, (HouseH + 1) * 64);   // the footprint plus the row in front of the door
            if (farm.largeTerrainFeatures.Any(l => l.getBoundingBox().Intersects(area))) return false;
            for (int x = at.X; x < at.X + HouseW; x++)
                for (int y = at.Y; y < at.Y + HouseH + 1; y++)
                {
                    var v = new Vector2(x, y);
                    if (!farm.isTileOnMap(v) || farm.isWaterTile(x, y) || !farm.isTilePassable(v) || farm.getBuildingAt(v) != null) return false;
                    if (farm.resourceClumps.Any(r => r.occupiesTile(x, y))) return false;
                    if (farm.objects.TryGetValue(v, out SObject o) && DebrisKind(o) == null) return false;   // only weeds, twigs and stones are cleared
                    if (farm.terrainFeatures.TryGetValue(v, out TerrainFeature tf) && tf is not Grass) return false;
                }
            return true;
        }

        private void DrawHouse(SpriteBatch b)
        {
            if (Game1.currentLocation is not Farm farm || FindHouse(farm) is not Building house || house.daysOfConstructionLeft.Value > 0) return;
            Texture2D art = this.HouseArt(house.buildingType.Value == HouseCopperId);
            float footBottom = (house.tileY.Value + house.tilesHigh.Value) * 64f;
            float bottom = footBottom + ArtDrop;   // the art's base sits on the game's shadow, in the row in front
            var at = new Vector2(house.tileX.Value * 64f + ArtOffsetX(art.Width), bottom - art.Height * 2);
            b.Draw(art, Game1.GlobalToLocal(Game1.viewport, at), null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None,
                Math.Clamp((footBottom - 16) / 10000f + 0.0001f, 0f, 1f));
        }

        /// <summary>How far left of the footprint the 2x art starts, so it is centred over it (half a tile each side).</summary>
        private static int ArtOffsetX(int artWidth) => -(artWidth * 2 - HouseW * 64) / 2;

        // ---------------------------------------------------------------- talking to the golem (system 25, MVP)
        private bool CursorOnGolem(ICursorPosition cursor, bool needNear)
        {
            if (!this.exists || this.inside || Game1.currentLocation?.NameOrUniqueName != this.golemLoc) return false;
            if (needNear && Manhattan(Game1.player.TilePoint, this.Tile) > 3) return false;
            var body = new Rectangle((int)this.pixel.X - 8, (int)this.pixel.Y - 88, 80, 152);   // the 2x sprite is about two tiles tall
            Vector2 px = cursor.AbsolutePixels;
            if (body.Contains((int)px.X, (int)px.Y)) return true;
            // with a controller there is no pointer: the tile you face counts. With a mouse it does not, or a right click on
            // something out of reach would open the golem's dialogue whenever you stand facing it.
            return Game1.options.gamepadControls && cursor.GrabTile == new Vector2(this.Tile.X, this.Tile.Y);
        }

        private string GolemName => string.IsNullOrEmpty(this.data.GolemName) ? "O golem" : this.data.GolemName;

        private void Talk()
        {
            this.FaceTowards(Game1.player.TilePoint);
            if (string.IsNullOrEmpty(this.data.GolemName)) { this.IntroduceGolem(); return; }
            if (this.askingHelp) { this.AskHelpDialogue(); return; }
            if (this.plotEdit) { this.FinishPlotEdit(); return; }   // talking to it while you mark = done
            if (this.plot != null) { this.AskPlotDialogue(); return; }
            var r = new List<Response>
            {
                this.following ? new Response("work", "Pode trabalhar sozinho agora.") : new Response("follow", "Me siga e veja como eu faço."),
                new Response("area", this.editArea ? "Pronto, terminei de marcar a sua área." : this.data.UseArea ? "Vamos mudar a sua área." : "Quero marcar uma área só para você."),
                new Response("know", "O que você já sabe fazer?"),
                new Response("name", "Quero te dar outro nome."),
                new Response("bye", "Nada, só passei para dar oi."),
            };
            // free mode is the default; with an area marked, this puts it back to the whole farm
            if (this.data.UseArea && !this.editArea) r.Insert(2, new Response("free", "Pode trabalhar em qualquer lugar da fazenda."));
            Game1.currentLocation.createQuestionDialogue($"{this.GolemName} olha para você, o núcleo brilhando.", r.ToArray(), (_, key) => this.OnAnswer(key));
        }

        private void OnAnswer(string key)
        {
            switch (key)
            {
                case "follow": this.SetFollow(true); break;
                case "work": this.demoGoal = null; this.SetFollow(false); break;
                case "area": this.ToggleEditArea(); break;
                case "free":
                    this.data.UseArea = false;
                    this.SaveData();
                    this.deferred = () => Game1.drawObjectDialogue($"{this.GolemName} vai trabalhar em qualquer lugar da fazenda.");
                    break;
                case "name": this.deferred = () => this.AskName(first: false); break;
                case "know":
                    string knows = this.data.Unlocked.Count == 0
                        ? $"{this.GolemName} ainda não sabe fazer nada. Peça para ele te seguir e mostre como você faz."
                        : $"{this.GolemName} já sabe: {string.Join(", ", this.data.Unlocked.Select(u => Enum.TryParse<Act>(u, out var a) ? Name(a) : u))}. Viu {this.data.Demos.Count} exemplos e treinou {this.data.Nights} noites.";
                    this.deferred = () => Game1.drawObjectDialogue(knows);
                    break;
                default: this.Say("curioso", 60); break;
            }
        }

        // A primeira parte da história é opcional e reaproveita a casa já existente.
        private void IntroduceGolem()
        {
            Response[] choices =
            {
                new("hello", this.Helper.Translation.Get("intro.hello")),
                new("hand", this.Helper.Translation.Get("intro.hand"))
            };
            Game1.currentLocation.createQuestionDialogue(this.Helper.Translation.Get("intro.text"), choices,
                (_, _) => this.deferred = () => { if (string.IsNullOrEmpty(this.data.GolemName)) this.AskName(first: true); else this.ShowTutorial(); });
        }

        // A sequência é salva a cada confirmação e pode continuar após recarregar o save.
        private void ShowTutorial()
        {
            if (this.data.LoreTutorialStep >= 5 || string.IsNullOrEmpty(this.data.GolemName)) return;
            string key = this.data.LoreTutorialStep switch
            {
                0 => "history.plaque.text",
                1 => "tutorial.look",
                2 => "history.grandpa.text",
                3 => "history.artisan.text",
                _ => "history.learn.text"
            };
            string option = this.data.LoreTutorialStep == 0 ? "tutorial.look.option" : "tutorial.next";
            Response[] responses = { new("next", this.Helper.Translation.Get(option)) };
            Game1.currentLocation.createQuestionDialogue(this.Helper.Translation.Get(key), responses, (_, _) =>
            {
                this.data.LoreTutorialStep++;
                this.SaveData();
                if (this.data.LoreTutorialStep < 5) this.deferred = this.ShowTutorial;
                else this.deferred = () => Game1.drawObjectDialogue(this.Helper.Translation.Get("tutorial.robin.hint"));
            });
        }

        private void EnsureLoreQuest()
        {
            if (!Context.IsMainPlayer || this.data.LoreTutorialStep < 5 || SDate.Now().DaysSinceStart < 2) return;
            if (this.data.RobinStudyStartedDay == 0 && !Game1.player.hasQuest(NotesQuest)) Game1.player.addQuest(NotesQuest);
            else if (this.data.RobinStudyStartedDay > 0 && !this.data.RobinStudyFinished && !Game1.player.hasQuest(StudyQuest)) Game1.player.addQuest(StudyQuest);
        }

        /// <summary>The notes can be handed over now, or Robin's study is over and she has not said so yet.</summary>
        private bool RobinHasNotesTalk() =>
            Context.IsMainPlayer && this.data.LoreTutorialStep >= 5 && SDate.Now().DaysSinceStart >= 2 &&
            (this.data.RobinStudyStartedDay == 0 || (!this.data.RobinStudyFinished && SDate.Now().DaysSinceStart - this.data.RobinStudyStartedDay + 1 >= StudyDays));

        private const string NotesAnswer = "GolemancyNotes";

        /// <summary>
        /// Robin's counter menu (Loja, Aprimorar Casa, Construir...) gets one more line, "Entregar as cartas de Mara"
        /// (user 2026-12-12: at the counter the click opens this menu, so the notes could not be handed over). The game's
        /// box is rebuilt with the extra answer before "Sair"; every other answer goes back to the game as it was.
        /// </summary>
        private void OnMenuChanged(object sender, MenuChangedEventArgs e)
        {
            if (e.NewMenu is not DialogueBox box || !box.isQuestion || box.responses == null) return;
            GameLocation loc = Game1.currentLocation;
            if (loc?.NameOrUniqueName != "ScienceHouse" || loc.lastQuestionKey != "carpenter") return;
            if (box.responses.Any(r => r.responseKey == NotesAnswer) || !this.RobinHasNotesTalk()) return;
            var answers = box.responses.ToList();
            string label = this.Helper.Translation.Get(this.data.RobinStudyStartedDay == 0 ? "robin.counter.give" : "robin.counter.study");
            answers.Insert(Math.Max(0, answers.Count - 1), new Response(NotesAnswer, label));
            string question = string.Join(" ", box.dialogues);
            loc.createQuestionDialogue(question, answers.ToArray(), (who, key) =>
            {
                if (key == NotesAnswer)
                {
                    NPC robin = loc.characters.FirstOrDefault(n => n.Name == "Robin");
                    if (robin == null) return;
                    if (this.data.RobinStudyStartedDay == 0) this.deferred = () => this.BeginRobinScene(robin);
                    else this.deferred = () => this.TalkToRobinAboutNotes(robin);
                    return;
                }
                loc.lastQuestionKey = "carpenter";
                loc.answerDialogueAction("carpenter_" + key, new[] { "carpenter" });
            });
        }

        private void TalkToRobinAboutNotes(NPC robin)
        {
            int elapsed = this.data.RobinStudyStartedDay > 0 ? SDate.Now().DaysSinceStart - this.data.RobinStudyStartedDay + 1 : 0;
            if (this.data.RobinStudyStartedDay == 0)
            {
                Response[] answers = { new("yes", this.Helper.Translation.Get("robin.show.option")), new("later", this.Helper.Translation.Get("robin.later")) };
                Game1.currentLocation.createQuestionDialogue(this.Helper.Translation.Get("robin.offer"), answers, (_, key) =>
                {
                    if (key == "yes") this.deferred = () => this.BeginRobinScene(robin);
                    else
                    {
                        // "Depois": the normal talk with Robin; the next click asks again
                        this.deferred = () => robin.checkAction(Game1.player, Game1.currentLocation);
                    }
                });
            }
            else if (elapsed >= StudyDays && !this.data.RobinStudyFinished)
            {
                this.data.RobinStudyFinished = true;
                Game1.MasterPlayer.mailReceived.Add(StudyDoneMail);   // opens the copper upgrade in Robin's menu
                this.SaveData();
                if (Game1.player.hasQuest(StudyQuest)) Game1.player.completeQuest(StudyQuest);
                Game1.drawObjectDialogue(this.Helper.Translation.Get("robin.finished"));
            }
        }

        /// <summary>The day the study ends: StudyDays counting the delivery day (3 days: delivered on day 2 -> day 4).</summary>
        private string StudyDoneDate()
        {
            if (this.data.RobinStudyStartedDay <= 0) return "?";
            return SDate.FromDaysSinceStart(this.data.RobinStudyStartedDay + StudyDays - 1).ToLocaleString(withYear: false);
        }

        // Rebuilds the quest text with the right day; a quest already in the journal is re-added to show it.
        private void RefreshStudyQuest()
        {
            // by name without locale: the game caches "Data/Quests.pt-BR", and invalidating "Data/Quests" alone missed it (bug 2026-12-08: "dia ?")
            this.Helper.GameContent.InvalidateCache(a => a.NameWithoutLocale.IsEquivalentTo("Data/Quests"));
            if (Game1.player.hasQuest(StudyQuest))
            {
                Game1.player.removeQuest(StudyQuest);
                Game1.player.addQuest(StudyQuest);
            }
        }

        private void BeginRobinScene(NPC robin)
        {
            // A entrega é confirmada antes do evento para continuar válida mesmo se a cena for pulada.
            this.data.RobinStudyStartedDay = SDate.Now().DaysSinceStart;
            this.SaveData();
            if (Game1.player.hasQuest(NotesQuest)) Game1.player.completeQuest(NotesQuest);
            this.RefreshStudyQuest();
            if (!Game1.player.hasQuest(StudyQuest)) Game1.player.addQuest(StudyQuest);
            try
            {
                Point playerTile = Game1.player.TilePoint;
                Point robinTile = robin.TilePoint;
                string line1 = this.Helper.Translation.Get("robin.scene.1");
                string line2 = this.Helper.Translation.Get("robin.scene.2");
                string line3 = this.Helper.Translation.Get("robin.scene.3");
                string script = $"continue/{playerTile.X} {playerTile.Y}/farmer {playerTile.X} {playerTile.Y} 0 Robin {robinTile.X} {robinTile.Y} 2/skippable/pause 300/speak Robin \"{line1}\"/pause 300/speak Robin \"{line2}\"/emote Robin 20/pause 500/speak Robin \"{line3}\"/end";
                Game1.currentLocation.startEvent(new StardewValley.Event(script));
            }
            catch (Exception error)
            {
                this.Monitor.Log($"[HISTÓRIA] A cena da Robin não pôde começar: {error.Message}", LogLevel.Warn);
                Game1.drawObjectDialogue(this.Helper.Translation.Get("robin.started"));
            }
        }
        private void ShowHistory()
        {
            Response[] choices =
            {
                new("plaque", this.Helper.Translation.Get("history.plaque")),
                new("grandpa", this.Helper.Translation.Get("history.grandpa")),
                new("artisan", this.Helper.Translation.Get("history.artisan")),
                new("learn", this.Helper.Translation.Get("history.learn")),
                new("back", this.Helper.Translation.Get("history.back"))
            };
            Game1.currentLocation.createQuestionDialogue(this.Helper.Translation.Get("history.title"), choices, (_, key) =>
            {
                if (key == "back") return;
                if (key is not ("plaque" or "grandpa" or "artisan" or "learn")) return;
                string text = this.Helper.Translation.Get("history." + key + ".text");
                this.deferred = () => Game1.drawObjectDialogue(text);
            });
        }
        private void AskName(bool first)
        {
            Game1.activeClickableMenu = new NamingMenu(name =>
            {
                string n = name?.Trim();
                if (!string.IsNullOrEmpty(n))
                {
                    this.data.GolemName = n; this.SaveData();
                    this.Monitor.Log($"[NOME] o golem agora se chama {n}.", LogLevel.Info);
                    this.Say("atento", 60);
                }
                Game1.exitActiveMenu();
                if (first && !string.IsNullOrEmpty(this.data.GolemName)) this.deferred = this.ShowTutorial;
            }, first ? "Um golem de pedra acordou. Como ele vai se chamar?" : $"Novo nome para {this.GolemName}:", this.data.GolemName ?? "");
        }

        private void SetFollow(bool on)
        {
            this.following = on;
            this.goingHome = false;
            this.ResetAction();
            this.Say(on ? "atento" : null, 60);
            this.Monitor.Log(on ? $"[SEGUIR] ligado: {this.GolemName} observa o que você faz." : $"[SEGUIR] desligado: {this.GolemName} trabalha sozinho.", LogLevel.Info);
        }

        /// <summary>The rectangle of tiles between the drag start and the tile under the mouse.</summary>
        private Rectangle DragRect()
        {
            Point a = this.dragStart ?? Point.Zero;
            Vector2 cur = this.Helper.Input.GetCursorPosition().Tile;
            Point b = new((int)cur.X, (int)cur.Y);
            int x0 = Math.Min(a.X, b.X), y0 = Math.Min(a.Y, b.Y);
            return new Rectangle(x0, y0, Math.Abs(a.X - b.X) + 1, Math.Abs(a.Y - b.Y) + 1);
        }

        private void OnButtonReleased(object sender, ButtonReleasedEventArgs e)
        {
            // the drag does NOT end here: suppressing the press makes SMAPI report the button as released on the next frame,
            // while you still hold it (user test 2026-12-11: a fast diagonal drag only marked 2x2). CheckDragRelease reads the
            // real mouse every frame and ends the drag when the button is really up.
            if (e.Button != SButton.MouseLeft || this.dragStart == null) return;
            this.Helper.Input.Suppress(e.Button);
        }

        /// <summary>
        /// The mouse went up: every tile of the rectangle from where it went down to where it is now is added (or removed).
        /// Also checked every frame from the raw mouse (CheckDragRelease): the press is suppressed so the farmer does not swing
        /// a tool, and the release event did not always arrive after that (user test 2026-12-11: dragging did nothing).
        /// </summary>
        private void FinishDrag()
        {
            if (this.dragStart == null) return;
            if (this.editArea || this.plotEdit)
            {
                Rectangle r = this.DragRect();
                var set = this.EditSet;
                for (int x = r.Left; x < r.Right; x++)
                    for (int y = r.Top; y < r.Bottom; y++)
                        if (this.dragAdd) set.Add(new Point(x, y)); else set.Remove(new Point(x, y));
                Game1.playSound(this.dragAdd ? "smallSelect" : "cancel");
                this.Monitor.Log($"[AREA] {(this.dragAdd ? "marcou" : "tirou")} {r.Width}x{r.Height} quadrados de {r.Location} a {new Point(r.Right - 1, r.Bottom - 1)}. " +
                    $"{(this.plotEdit ? "Lavoura nova" : "Área")}: {set.Count}.", LogLevel.Debug);
            }
            this.dragStart = null;
        }

        private void CheckDragRelease()
        {
            if (this.dragStart != null && Microsoft.Xna.Framework.Input.Mouse.GetState().LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Released)
                this.FinishDrag();
        }

        private void ToggleEditArea()
        {
            this.dragStart = null;
            this.editArea = !this.editArea;
            if (!this.editArea)
            {
                // finishing the marking turns on area mode (an empty area keeps it free)
                this.data.UseArea = this.area.Count > 0;
                this.SaveData();
            }
            this.Monitor.Log(this.editArea ? $"[ÁREA] modo de edição: clique nos tiles para pôr ou tirar ({this.area.Count} tiles). Fale com o golem para terminar." : $"[ÁREA] edição fechada: {this.area.Count} tiles; modo {(this.data.UseArea ? "na área" : "livre")}.", LogLevel.Info);
        }

        private const string DoneLabel = "Pronto, terminar a área";

        /// <summary>The on-screen "done" button while marking the area, in UI coordinates (top centre of the screen).</summary>
        private string PlotDoneLabel => this.Helper.Translation.Get("plot.edit.done");

        private Rectangle DoneButton(string label = null)
        {
            label ??= this.plotEdit ? this.PlotDoneLabel : DoneLabel;
            Vector2 size = Game1.dialogueFont.MeasureString(label);
            int w = (int)size.X + 48, h = (int)size.Y + 32;
            return new Rectangle(Game1.uiViewport.Width / 2 - w / 2, 24, w, h);
        }

        /// <summary>While marking (the area or a field): the tile under the mouse, and the rectangle being dragged (green adds, red removes).</summary>
        private void DrawDragAndCursor(SpriteBatch b)
        {
            Vector2 cur = this.Helper.Input.GetCursorPosition().Tile;
            Vector2 c = Game1.GlobalToLocal(Game1.viewport, new Vector2((int)cur.X * 64, (int)cur.Y * 64));
            var hr = new Rectangle((int)c.X, (int)c.Y, 64, 64);
            foreach (var edge in new[] { new Rectangle(hr.X, hr.Y, 64, 2), new Rectangle(hr.X, hr.Bottom - 2, 64, 2), new Rectangle(hr.X, hr.Y, 2, 64), new Rectangle(hr.Right - 2, hr.Y, 2, 64) })
                b.Draw(Game1.staminaRect, edge, null, new Color(0x2E, 0x2C, 0x3A), 0f, Vector2.Zero, SpriteEffects.None, 0.0003f);
            if (this.dragStart == null) return;
            Rectangle dr = this.DragRect();
            Vector2 s = Game1.GlobalToLocal(Game1.viewport, new Vector2(dr.X * 64, dr.Y * 64));
            var sr = new Rectangle((int)s.X, (int)s.Y, dr.Width * 64, dr.Height * 64);
            Color tint = this.dragAdd ? new Color(0x7F, 0xC8, 0x6A) : new Color(0xD9, 0x5B, 0x4A);
            b.Draw(Game1.staminaRect, sr, null, tint * 0.35f, 0f, Vector2.Zero, SpriteEffects.None, 0.0006f);
            foreach (var edge in new[] { new Rectangle(sr.X, sr.Y, sr.Width, 3), new Rectangle(sr.X, sr.Bottom - 3, sr.Width, 3), new Rectangle(sr.X, sr.Y, 3, sr.Height), new Rectangle(sr.Right - 3, sr.Y, 3, sr.Height) })
                b.Draw(Game1.staminaRect, edge, null, tint, 0f, Vector2.Zero, SpriteEffects.None, 0.0007f);
        }

        /// <summary>What a drag changes: the field you are marking for its idea, or else its work area.</summary>
        private HashSet<Point> EditSet => this.plotEdit ? this.plotSel : this.area;

        private void DrawEditHud(SpriteBatch b)
        {
            if ((!this.editArea && !this.plotEdit) || !Context.IsWorldReady) return;
            string label = this.plotEdit ? PlotDoneLabel : DoneLabel;
            Rectangle r = this.DoneButton(label);
            bool hover = r.Contains(Game1.getMouseX(true), Game1.getMouseY(true));
            IClickableMenu.drawTextureBox(b, r.X, r.Y, r.Width, r.Height, hover ? Color.Wheat : Color.White);
            Utility.drawTextWithShadow(b, label, Game1.dialogueFont, new Vector2(r.X + 24, r.Y + 18), Game1.textColor);
            string hint = this.plotEdit && this.plot != null
                ? this.Helper.Translation.Get("plot.edit.hint", new { name = this.GolemName, tiles = this.plotSel.Count, seeds = this.plot.Spare }).ToString()
                : $"Clique nos tiles para pôr ou tirar da área de {this.GolemName} ({this.area.Count} tiles)";
            Vector2 hs = Game1.smallFont.MeasureString(hint);
            Utility.drawTextWithShadow(b, hint, Game1.smallFont, new Vector2(Game1.uiViewport.Width / 2 - hs.X / 2, r.Bottom + 8), Color.White);
        }

        private void DrawHoverName(SpriteBatch b)
        {
            this.DrawEditHud(b);
            this.DrawGoalMarker(b);
            if (Game1.activeClickableMenu != null || string.IsNullOrEmpty(this.data.GolemName) || !Context.IsWorldReady) return;
            if (this.CursorOnGolem(this.Helper.Input.GetCursorPosition(), needNear: false))
                IClickableMenu.drawHoverText(b, this.data.GolemName, Game1.smallFont);
        }

        private bool Has(Act a) => this.data.Unlocked.Contains(a.ToString());
        private static string Name(Act a) => a switch { Act.Water => "regar", Act.Harvest => "colher", Act.Clear => "limpar", Act.Refill => "pegar água", Act.Store => "guardar no baú", Act.Till => "arar", Act.Plant => "plantar", Act.Forage => "forragear", _ => a.ToString() };

        private void OnTestBrainCommand(string command, string[] args)
        {
            if (!Context.IsWorldReady || !Context.IsMainPlayer)
            {
                this.Monitor.Log("Abra um save como anfitrião para comparar os cérebros.", LogLevel.Info);
                return;
            }
            if (args.Length != 1 || args[0] is not ("dia1" or "dia30" or "original"))
            {
                this.Monitor.Log("Use golem_cerebro_teste dia1, dia30 ou original.", LogLevel.Info);
                return;
            }
            if (args[0] == "original")
            {
                this.testActionNet = null;
                this.Monitor.Log("A rede de ações original voltou para as próximas decisões.", LogLevel.Info);
                return;
            }

            string filename = args[0] == "dia1" ? "dia-01.json" : "dia-30.json";
            try
            {
                Mlp checkpoint = this.Helper.Data.ReadJsonFile<Mlp>($"brain-preview/{filename}");
                if (!ValidTestBrain(checkpoint))
                {
                    this.Monitor.Log($"O arquivo {filename} não contém pesos compatíveis com o protótipo.", LogLevel.Warn);
                    return;
                }
                this.testActionNet = checkpoint;
                this.Monitor.Log($"Cérebro de teste {filename} carregado só para as próximas decisões de trabalho.", LogLevel.Info);
            }
            catch (Exception error)
            {
                this.Monitor.Log($"Não consegui ler {filename}: {error.Message}", LogLevel.Warn);
            }
        }

        private static bool ValidTestBrain(Mlp net) =>
            net != null && net.F == Features.Count && net.H == 16
            && net.W1?.Length == net.F * net.H && net.B1?.Length == net.H && net.W2?.Length == net.H
            && net.W1.All(float.IsFinite) && net.B1.All(float.IsFinite) && net.W2.All(float.IsFinite)
            && float.IsFinite(net.B2);

        // ---------------------------------------------------------------- data
        private string DataPath => $"data/{Constants.SaveFolderName}.json";

        private void LoadData()
        {
            this.data = this.Helper.Data.ReadJsonFile<SaveModel>(this.DataPath) ?? new SaveModel();
            this.data.Net ??= Mlp.Create(Features.Count, 16, 7);
            // saves from before the leisure rule (2026-12-14): a golem that already learned some work keeps its leisure
            if (this.data.FirstWorkDemoDay == 0 && this.data.Demos.Any(d => d.Act != nameof(Act.Clear))) this.data.FirstWorkDemoDay = 1;
            if (this.data.Net.F < Features.Count)
            {
                // features were added: grow the net with zero weights and pad old demonstrations (no learning lost)
                this.data.Net.ExpandInputs(Features.Count);
                foreach (Demo d in this.data.Demos)
                    for (int i = 0; i < d.X.Count; i++)
                        if (d.X[i].Length < Features.Count) { var f = new float[Features.Count]; Array.Copy(d.X[i], f, d.X[i].Length); d.X[i] = f; }
                this.Monitor.Log($"[DATA] cérebro ampliado para {Features.Count} entradas, sem perder o que aprendeu.", LogLevel.Info);
            }
            this.study.Clear();   // lessons for the old brain
            this.stepPolicy.ResetNet();
            this.data.Steps ??= new List<StepDemo>();
            this.data.Steps.RemoveAll(d => d.Q == null || d.X.Count != d.Q.Length || d.X.Any(x => x.Length != Senses.F));
            if (this.data.Steps.Count > 0)
            {
                this.stepPolicy.Learn(this.data.Steps.Select(d => new Sample(d.X, d.Q)).ToList(), 3);
                this.Monitor.Log($"[PASSO] relembrou {this.data.Steps.Count} passos seus.", LogLevel.Info);
            }
            this.area.Clear();
            foreach (string s in this.data.AreaTiles)
            {
                string[] xy = s.Split(',');
                if (xy.Length == 2 && int.TryParse(xy[0], out int x) && int.TryParse(xy[1], out int y)) this.area.Add(new Point(x, y));
            }
            if (this.area.Count == 0 && this.data.AreaX0 != int.MaxValue)
                for (int x = this.data.AreaX0; x <= this.data.AreaX1; x++) for (int y = this.data.AreaY0; y <= this.data.AreaY1; y++) this.area.Add(new Point(x, y));
            this.trails.Clear();
            foreach (string s in this.data.Trails)
            {
                string[] parts = s.Split('|');
                if (parts.Length != 2) continue;
                var pts = new List<Point>();
                foreach (string xy in parts[1].Split(';', StringSplitOptions.RemoveEmptyEntries))
                {
                    string[] c = xy.Split(',');
                    if (c.Length == 2 && int.TryParse(c[0], out int x) && int.TryParse(c[1], out int y)) pts.Add(new Point(x, y));
                }
                if (pts.Count >= 2) this.trails.Add(new Trail { Loc = parts[0], Pts = pts });
            }
            this.Monitor.Log($"[DATA] {this.data.Demos.Count} demonstrações, sabe: {string.Join(", ", this.data.Unlocked)}, área: {this.area.Count} tiles, noites: {this.data.Nights}.", LogLevel.Info);
        }

        // Only syncs the in-memory model. The file is written when the game saves (WriteData on Saving),
        // so reloading a day without sleeping also undoes what the golem learned and the lore steps, as in the game.
        private void SaveData()
        {
            this.data.AreaTiles = this.area.Select(p => $"{p.X},{p.Y}").ToList();
            this.data.Trails = this.trails.Select(t => t.Loc + "|" + string.Join(";", t.Pts.Select(p => $"{p.X},{p.Y}"))).ToList();
        }

        private void WriteData()
        {
            this.SaveData();
            this.Helper.Data.WriteJsonFile(this.DataPath, this.data);
        }

        // ---------------------------------------------------------------- art
        private void LoadArt()
        {
            bool cobre = this.Cobre;
            foreach (string a in new[] { "idle", "walk", "dig", "water", "sit", "idlewater", "walkwater", "waterpartial", "refill", "stuck", "sleepintro", "standintro",
                         // copper only (design/art/aseprite/golem-cobre): work, bucket, carrying and the sit/stand transitions
                         "till", "plant", "sitdown", "standup", "think", "celebrate", "pickbucket", "dropbucket", "stuckwater", "idleempty", "walkempty", "idlecarry", "walkcarry" })
                foreach (string d in new[] { "south", "east", "north", "west" })
                {
                    string dir = cobre ? Path.Combine(this.Helper.DirectoryPath, "assets", "cobre", a, d) : Path.Combine(this.Helper.DirectoryPath, "assets", a, d);
                    if (!Directory.Exists(dir)) continue;
                    var list = new List<(Texture2D, int, float)>();
                    foreach (string file in Directory.GetFiles(dir, "*.png").OrderBy(x => x))
                    {
                        var tex = this.Helper.ModContent.Load<Texture2D>(Path.GetRelativePath(this.Helper.DirectoryPath, file));
                        var px = new Color[tex.Width * tex.Height]; tex.GetData(px);
                        int feet = 0, top = tex.Height, minX = tex.Width, maxX = 0;
                        for (int y = 0; y < tex.Height; y++) for (int x = 0; x < tex.Width; x++)
                            if (px[y * tex.Width + x].A > 0) { feet = Math.Max(feet, y); top = Math.Min(top, y); minX = Math.Min(minX, x); maxX = Math.Max(maxX, x); }
                        // the Cobre frames are 76x76 with the feet always on row 64 and the body centred (LEIAME of the art);
                        // measuring them would make the bucket and the dirt shift the golem
                        if (cobre) list.Add((tex, 64, 37.5f));
                        else list.Add((tex, feet, (minX + maxX) / 2f));
                        this.headRow[tex] = top;
                    }
                    if (cobre) list = this.TrimRepeats($"{a}/{d}", list);
                    this.frames[$"{a}/{d}"] = list;
                }
            if (cobre)
            {
                this.bucketFull = this.Helper.ModContent.Load<Texture2D>("assets/cobre/bucket/full.png");
                this.bucketEmpty = this.Helper.ModContent.Load<Texture2D>("assets/cobre/bucket/empty.png");
            }
            // expression balloons (design/art/pedidos/baloes-expressao.md): 32x32, drawn at 2x above the head
            string bdir = Path.Combine(this.Helper.DirectoryPath, "assets", "baloes");
            if (Directory.Exists(bdir))
                foreach (string file in Directory.GetFiles(bdir, "*.png"))
                    this.balloons[Path.GetFileNameWithoutExtension(file)] = this.Helper.ModContent.Load<Texture2D>(Path.GetRelativePath(this.Helper.DirectoryPath, file));
        }

        /// <summary>
        /// Copper work animations repeat the same gesture 2-3 times (dig, till) or hold frames (plant); each act should be one
        /// gesture, so keep only these frames: going down, one gesture, coming back up. Only applied when the frame count is
        /// the one the table was measured on, so redrawn art is never cut wrong.
        /// </summary>
        private static readonly Dictionary<string, (int count, int[] keep)> CopperTrim = new()
        {
            ["dig/south"] = (16, new[] { 0, 1, 2, 3, 4, 13, 14, 15 }),
            ["dig/east"] = (16, new[] { 0, 1, 2, 3, 4, 5, 6, 7, 11, 12, 13 }),   // side: right forearm swings down like the stone golem, two pats, back up (2026-12-11)
            ["dig/west"] = (16, new[] { 0, 1, 2, 3, 4, 5, 6, 7, 11, 12, 13 }),
            ["dig/north"] = (16, new[] { 0, 1, 2, 3, 4, 13, 14, 15 }),
            ["till/south"] = (16, new[] { 0, 1, 2, 3, 4, 5, 12, 13, 14, 15 }),
            ["till/east"] = (16, new[] { 0, 1, 2, 3, 4, 5, 6, 7, 11, 12, 13 }),
            ["till/west"] = (16, new[] { 0, 1, 2, 3, 4, 5, 6, 7, 11, 12, 13 }),
            ["till/north"] = (16, new[] { 0, 1, 2, 3, 4, 5, 12, 13, 14, 15 }),
            ["plant/east"] = (15, new[] { 0, 1, 2, 3, 4, 5, 6, 7, 11, 12, 13 }),
            ["plant/west"] = (15, new[] { 0, 1, 2, 3, 4, 5, 6, 7, 11, 12, 13 }),
            ["plant/north"] = (15, new[] { 0, 1, 2, 3, 4, 6, 7, 8, 10, 12, 13, 14 }),
        };

        private List<(Texture2D, int, float)> TrimRepeats(string key, List<(Texture2D, int, float)> list)
        {
            if (!CopperTrim.TryGetValue(key, out var t)) return list;
            if (list.Count != t.count) { this.Monitor.Log($"[ARTE] {key} tem {list.Count} quadros (esperado {t.count}); sem corte", LogLevel.Debug); return list; }
            return t.keep.Select(i => list[i]).ToList();
        }

        // ---------------------------------------------------------------- input
        private void OnButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            if (this.TryNoTouchButton(e)) return;
            if (!Context.IsPlayerFree) return;
            if (Context.IsMainPlayer && e.Button.IsActionButton() && this.data.LoreTutorialStep >= 5 && SDate.Now().DaysSinceStart >= 2 &&
                Game1.currentLocation.NameOrUniqueName == "ScienceHouse" &&
                (this.data.RobinStudyStartedDay == 0 || (!this.data.RobinStudyFinished && SDate.Now().DaysSinceStart - this.data.RobinStudyStartedDay + 1 >= StudyDays)))
            {
                // like the game: a click on her head (the tile above her feet) also counts
                Point target = new((int)e.Cursor.GrabTile.X, (int)e.Cursor.GrabTile.Y);
                Point below = new(target.X, target.Y + 1);
                NPC robin = Game1.currentLocation.characters.FirstOrDefault(n => n.Name == "Robin" && (n.TilePoint == target || n.TilePoint == below));
                if (robin != null && Manhattan(Game1.player.TilePoint, robin.TilePoint) <= 2)
                {
                    this.Helper.Input.Suppress(e.Button);
                    this.TalkToRobinAboutNotes(robin);
                    return;
                }
            }
            if (this.introStage > 0 && e.Button.IsActionButton() && this.CursorOnGolem(e.Cursor, needNear: true)) { this.Helper.Input.Suppress(e.Button); return; }
            if (e.Button.IsActionButton() && !this.CursorOnGolem(e.Cursor, needNear: true) && Game1.currentLocation is Farm loreFarm && FindHouse(loreFarm) is Building loreHouse)
            {
                Point t = new((int)e.Cursor.GrabTile.X, (int)e.Cursor.GrabTile.Y);
                bool onHouse = t.X >= loreHouse.tileX.Value && t.X < loreHouse.tileX.Value + loreHouse.tilesWide.Value
                    && t.Y >= loreHouse.tileY.Value && t.Y < loreHouse.tileY.Value + loreHouse.tilesHigh.Value;
                Point door = HouseDoor(loreHouse);
                if (onHouse && Manhattan(Game1.player.TilePoint, door) <= 3)
                {
                    this.Helper.Input.Suppress(e.Button);
                    if (this.data.LoreTutorialStep < 5) this.ShowTutorial(); else this.ShowHistory();
                    return;
                }
            }
            if (e.Button.IsActionButton() && this.CursorOnGolem(e.Cursor, needNear: true))
            {
                this.Helper.Input.Suppress(e.Button);
                this.Talk();
                return;
            }
            // the golem has no keys of its own: everything goes through talking to it. Test shortcuts
            // (ripen, reset brain, summary, clock) live in the personal debug mod, through DebugApi.
            switch (e.Button)
            {
                case SButton.MouseLeft:
                    if (!this.editArea && !this.plotEdit) return;
                    if (this.DoneButton().Contains(Game1.getMouseX(true), Game1.getMouseY(true)))
                    {
                        if (this.plotEdit) this.FinishPlotEdit(); else this.ToggleEditArea();
                        Game1.playSound("smallSelect");
                        break;
                    }
                    {
                        // start a drag (user request 2026-12-04, like selecting on the desktop): starting on a tile outside the
                        // area adds the whole rectangle; starting inside removes it. A click without dragging toggles one tile.
                        var t = new Point((int)e.Cursor.Tile.X, (int)e.Cursor.Tile.Y);
                        this.dragStart = t;
                        this.dragAdd = !this.EditSet.Contains(t);
                    }
                    break;
                default: return;
            }
            this.Helper.Input.Suppress(e.Button);
        }

        /// <summary>Test helper for the personal debug mod: blank brain, no demonstrations, no area (name and story kept).</summary>
        internal void ResetBrain()
        {
            this.data = new SaveModel { Net = Mlp.Create(Features.Count, 16, 7), GolemExists = this.exists, GolemName = this.data.GolemName, HousePlaced = this.data.HousePlaced, LoreIntroSeen = this.data.LoreIntroSeen, LoreTutorialStep = this.data.LoreTutorialStep, RobinStudyStartedDay = this.data.RobinStudyStartedDay, RobinStudyFinished = this.data.RobinStudyFinished, HouseTierSeen = this.data.HouseTierSeen };
            this.area.Clear();
            this.study.Clear();   // lessons for the old brain
            this.stepPolicy.ResetNet();
            this.SaveData();
            this.Monitor.Log("[DEBUG] cérebro, demonstrações e área apagados: o golem nasce em branco de novo.", LogLevel.Info);
        }

        /// <summary>The API the personal debug mod reads with ModRegistry.GetApi.</summary>
        public override object GetApi() => new DebugApi(this);

        private void ResetAction()
        {
            if (this.stepOrigin is Point origin)
                this.pixel = new Vector2(origin.X * 64, origin.Y * 64);
            this.stepOrigin = this.stepDestination = this.walkGoal = this.teacherWalkTile = null;
            this.stepPolicy.Reset();
            this.clearWait = 0;
            this.tripVisited.Clear();
            this.unreachableUntil.Clear();
            this.nextStepTick = 0;
            this.teacherHeading = -1;
            this.pending = null; this.pendingScripted = false; this.anim = "idle"; this.actTicksLeft = 0;
            this.refilling = this.spilling = false; this.stuckReason = null;
            this.errand = null; this.errandBusy = false; this.feelTripOn = false; this.feelTrip.Clear();
        }

        /// <param name="exact">Stand on <paramref name="near"/> itself when it is free (the house door); otherwise beside it (beside you).</param>
        private void Spawn(GameLocation loc, Point near, bool exact = false)
        {
            Point at = near;
            if (!exact || !this.Passable(loc, near))
                foreach (Point d in Dirs) { var n = new Point(near.X + d.X, near.Y + d.Y); if (this.Passable(loc, n)) { at = n; break; } }
            // a bucket left on the ground of another map: the golem is back for it (prototype simplification)
            if (this.bucketAt == BucketAt.Ground && this.bucketLoc != loc.NameOrUniqueName) this.bucketAt = BucketAt.Home;
            this.exists = true; this.data.GolemExists = true; this.golemLoc = loc.NameOrUniqueName;
            this.ResetAction();
            this.pixel = new Vector2(at.X * 64, at.Y * 64);
            this.Monitor.Log("[GOLEM] criado ao seu lado. K para ele te seguir.", LogLevel.Info);
        }

        // ---------------------------------------------------------------- day cycle
        private void OnDayStarted(object sender, DayStartedEventArgs e)
        {
            this.UpdateTierFromHouse();
            this.teacherLast = this.teacherPrev = this.golemLast = this.golemPrev = null;
            this.demosToday = this.decisionsToday = this.doubtfulToday = 0;
            this.soilLoc = null;
            // stone: the day starts with empty hands; copper: the bucket waits at home with the water left from last time
            this.water = this.Cobre ? Math.Clamp(this.data.BucketWater, 0, this.WaterMax) : 0;
            this.bucketAt = BucketAt.Home;
            this.tillsToday = 0; this.pose = null; this.poseTicks = 0;
            // a stone golem that became copper: what it saw you do as stone (till, plant, forage) is now something it can do
            if (this.Cobre)
                foreach (Act a in new[] { Act.Till, Act.Plant, Act.Forage })
                    if (!this.Has(a) && this.data.Demos.Any(d => d.Act == a.ToString())) this.data.Unlocked.Add(a.ToString());
            this.introStage = this.introTicks = 0;
            this.inside = this.goingHome = false;
            this.askingHelp = false; this.demoGoal = null;
            this.plot = null; this.plotEdit = false; this.plotSel.Clear(); this.plotsToday = 0; this.plotLooked = -1;
            Farm farm = Game1.getFarm();
            Building house = FindHouse(farm);
            if (house != null && (house.tilesWide.Value != HouseW || house.tilesHigh.Value != HouseH))
            {
                // a house placed by an older build of this prototype (4x3): shrink it to the current footprint
                house.tilesWide.Value = HouseW; house.tilesHigh.Value = HouseH;
                this.Monitor.Log($"[CASA] casa ajustada para {HouseW}x{HouseH} tiles.", LogLevel.Info);
            }
            // one golem from the start (user decision 2026-12-04): the first day with the mod puts its house by the farmhouse.
            // With no free space it tries again every morning (Robin cannot build it: it is not in her list).
            if (house == null && Context.IsMainPlayer && !this.data.HousePlaced)
            {
                house = this.PlaceHouse(farm);
                this.data.GolemExists = true;
                this.data.HousePlaced = house != null;
                this.SaveData();
            }
            if (this.data.GolemExists)
            {
                // the golem comes out of its house in the morning (or, with no house, by the farmhouse door)
                Point entry = farm.GetMainFarmHouseEntry();
                Point door = house != null ? HouseDoor(house) : new Point(entry.X, entry.Y + 2);
                this.Spawn(farm, door, exact: house != null);
                this.following = false;
                this.facing = "south";
                if (!this.data.LoreIntroSeen && house != null && this.frames.ContainsKey("sleepintro/south") && this.frames.ContainsKey("standintro/south"))
                { this.introStage = 1; this.anim = "sleepintro"; this.animTick = 0; }
            }
        }

        private void OnDayEnding(object sender, DayEndingEventArgs e)
        {
            if (!Context.IsMainPlayer) return;
            if (this.data.Demos.Count > 0)
            {
                // the night covers what was waiting; whole rounds over every lesson until the time is up (at most 30 rounds)
                this.study.Clear();
                var sw = System.Diagnostics.Stopwatch.StartNew();
                int rounds = 0, done = 0;
                var one = new List<Demo> { null };
                while (rounds < 30 && sw.ElapsedMilliseconds < this.config.NightStudyMs)
                {
                    foreach (Demo d in this.data.Demos.OrderBy(_ => this.rng.Next()).ToList())
                    {
                        one[0] = d; Learn.Clone(this.data.Net, one, 1, this.rng); done++;
                        if (sw.ElapsedMilliseconds >= this.config.NightStudyMs) break;
                    }
                    if (sw.ElapsedMilliseconds < this.config.NightStudyMs) rounds++;
                }
                // how often it now picks what you picked, over up to 100 lessons
                int hits = 0, seen = 0;
                foreach (Demo d in this.data.Demos.OrderBy(_ => this.rng.Next()).Take(100))
                {
                    if (d.X.Count < 2) continue;
                    double[] p = this.data.Net.Probs(d.X, 1.0, 0);
                    seen++; if (Array.IndexOf(p, p.Max()) == d.Label) hits++;
                }
                this.data.Nights++;
                this.Monitor.Log($"[NOITE] estudou {done} lições ({rounds} voltas completas em {this.data.Demos.Count}) em {sw.ElapsedMilliseconds} ms; acerta a sua escolha em {(seen == 0 ? 0 : hits / (double)seen):P0} delas.", LogLevel.Info);
            }
            this.NoteFieldShapes();
            if (this.bag.Count > 0)
            {
                Chest ch = this.Chests(Game1.getFarm()).Select(p => p.Chest).FirstOrDefault();
                if (ch != null) this.PutInChest(ch);
                this.Monitor.Log(this.bag.Count == 0 ? "[GUARDAR] fim do dia: o que sobrou na bolsa foi para um baú (roteirizado)." : $"[GUARDAR] fim do dia: {this.bag.Count} pilhas continuam com o golem.", LogLevel.Info);
            }
            if (this.Cobre)
            {
                // wherever it was, the bucket spends the night at home with its water
                if (this.bucketAt != BucketAt.Home) this.Monitor.Log("[BALDE] fim do dia: o balde voltou para a casinha.", LogLevel.Trace);
                this.bucketAt = BucketAt.Home;
                this.data.BucketWater = this.water;
            }
            this.SaveData();
        }

        // ---------------------------------------------------------------- tick
        private void OnUpdateTicked(object sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady) return;
            this.CheckDragRelease();
            // Match the single-player pause check in Game1._update: SMAPI ticks still arrive
            // while the world is stopped when the window loses focus.
            if (!Context.IsMultiplayer && (Game1.paused ||
                (Game1.options.pauseWhenOutOfFocus && !Game1.game1.IsActiveNoOverlay))) return;
            if (this.deferred != null && Game1.activeClickableMenu == null && Context.IsPlayerFree)
            { Action a = this.deferred; this.deferred = null; a(); }
            this.StudySome();
            if (this.data.LoreIntroSeen && this.data.LoreTutorialStep < 5 && !string.IsNullOrEmpty(this.data.GolemName)
                && this.introStage == 0 && Game1.currentLocation is Farm && Context.IsPlayerFree && this.deferred == null)
            { this.ShowTutorial(); return; }
            this.EnsureLoreQuest();
            if (this.openedGate != null && Game1.shouldTimePass()) this.CloseGateBehind();
            this.BlockPlayer();
            if (!this.exists || this.inside || !Game1.shouldTimePass()) return;
            // Count simulated ticks only, so pending actions do not age while paused.
            this.tick++;
            this.animTick++;
            if (this.bubbleTicks > 0) { this.bubbleTicks--; this.bubbleAge++; }
            if (this.poseTicks > 0 && --this.poseTicks == 0) this.pose = null;

            Farmer p = Game1.player;
            if (this.introStage > 0)
            {
                if (p.currentLocation?.NameOrUniqueName != this.golemLoc) return;
                if (this.introStage == 1)
                {
                    if (Context.IsPlayerFree && Manhattan(p.TilePoint, this.Tile) <= 4)
                    { this.introStage = 2; this.introTicks = 0; }
                    return;
                }
                if (!Context.IsPlayerFree) return;
                this.introTicks++;
                if (this.introStage == 2 && this.introTicks >= 24)
                { this.introStage = 3; this.introTicks = 0; this.anim = "standintro"; }
                else if (this.introStage == 3 && this.introTicks >= this.frames["standintro/south"].Count * FrameTicks)
                {
                    this.introStage = 0; this.anim = "idle"; this.animTick = 0;
                    this.data.LoreIntroSeen = true; this.SaveData();
                    this.IntroduceGolem();
                }
                return;
            }
            if (!this.following) this.Watch(p);   // copper: it learns from you without being called
            else this.lastWatchTick = this.tick;
            this.TrackPlayerSteps(p, this.following || this.seesYou);
            if (this.following)
            {
                if (p.currentLocation?.NameOrUniqueName != this.golemLoc) this.Spawn(p.currentLocation, p.TilePoint);
                this.Capture(p);
                if (Manhattan(p.TilePoint, this.Tile) > 7) this.SayQuiet("chamando", 90, 300);
                if (this.teacherWalkTile != p.TilePoint)
                {
                    this.teacherHeading = this.teacherWalkTile is Point last
                        ? Array.IndexOf(Nav.Moves, new P(p.TilePoint.X - last.X, p.TilePoint.Y - last.Y))
                        : -1;
                    this.teacherWalkTile = p.TilePoint;
                }
                this.TrackHelpWalk(p);
            }
            else if (Game1.timeOfDay >= CurfewTime && this.GoHome()) { }
            else if (this.askingHelp) this.WaitForHelp();
            else if (this.plot != null) this.WaitWithPlot();
            else if (this.ThinkOfPlot()) { }
            else
                this.Work();
            this.Move();
        }

        /// <summary>
        /// Curfew: at 7 pm the golem finishes what it is doing, spills the water and walks into its house. Returns false when
        /// there is no house to go to (then it keeps its normal day). Following you overrides the curfew.
        /// </summary>
        private bool GoHome()
        {
            Farm farm = Game1.getFarm();
            Building house = FindHouse(farm);
            if (house == null) return false;
            if (this.golemLoc != farm.NameOrUniqueName)
            {
                // released away from the farm after 7 pm: it heads home on its own (prototype: straight into the house)
                this.ResetAction();
                if (!this.Cobre) this.water = 0;
                this.bucketAt = BucketAt.Home;
                this.golemLoc = farm.NameOrUniqueName;
                Point d = HouseDoor(house);
                this.pixel = new Vector2(d.X * 64, d.Y * 64);
                this.inside = true;
                this.Monitor.Log($"[CASA] {this.GolemName} estava fora da fazenda depois das 19h e voltou para a casinha.", LogLevel.Info);
                return true;
            }
            if (!this.goingHome)
            {
                this.askingHelp = false;
                this.plot = null; this.plotEdit = false;   // an idea nobody answered waits for another day
                if (this.actTicksLeft > 0 || this.pauseTicks > 0) { this.Work(); return true; }   // finish the current action first
                // copper: a bucket left on the ground is picked up on the way home
                if (this.Cobre && this.bucketAt == BucketAt.Ground && this.bucketLoc == this.golemLoc)
                {
                    this.pending = null;
                    if (this.errand != "getbucket") this.StartErrand("getbucket", this.bucketTile);
                    this.Work();
                    return true;
                }
                this.ResetAction();
                this.goingHome = true;
                this.homeTries = 0;
                this.Say("sono", 120);
                if (this.water > 0 && !this.Cobre) { this.StartSpill("vai para casa"); }   // the bucket does not spill
                this.Monitor.Log($"[CASA] {Game1.timeOfDay}: hora de recolher; {this.GolemName} vai para a casinha.", LogLevel.Info);
                return true;
            }
            if (this.actTicksLeft > 0) { if (--this.actTicksLeft == 0 && this.spilling) this.FinishSpill(); return true; }
            if (this.IsWalking) return true;
            Point door = HouseDoor(house);
            if (this.Tile != door)
            {
                if (this.tick < this.nextStepTick) return true;
                this.PathTo(door, 0);
                // door unreachable, or the step net gave up a few times: it goes in anyway (as before the step net)
                if (this.IsWalking && ++this.homeTries <= 3) return true;
                this.ResetAction();
                this.pixel = new Vector2(door.X * 64, door.Y * 64);
            }
            this.inside = true;
            if (this.Cobre) { this.bucketAt = BucketAt.Home; this.data.BucketWater = this.water; }
            this.Monitor.Log($"[CASA] {this.GolemName} entrou na casinha. Sai de novo de manhã.", LogLevel.Info);
            return true;
        }

        // ---------------------------------------------------------------- world reads
        private static Dictionary<Vector2, Soil> ReadSoil(GameLocation loc)
        {
            var world = new Dictionary<Vector2, Soil>();
            foreach (var pair in loc.terrainFeatures.Pairs)
                if (pair.Value is HoeDirt dirt)
                    world[pair.Key] = new Soil { HasCrop = dirt.crop != null, Watered = dirt.isWatered(), Ready = dirt.readyForHarvest(), HarvestId = dirt.crop?.indexOfHarvest.Value, SeedId = dirt.crop?.netSeedIndex.Value };
            return world;
        }

        /// <summary>Forage the game spawned (spring onions, leeks, ...): what the copper golem picks up (A7).</summary>
        private static Dictionary<Vector2, string> ReadForage(GameLocation loc)
        {
            var d = new Dictionary<Vector2, string>();
            foreach (var pair in loc.objects.Pairs)
                if (pair.Value is SObject o && o.IsSpawnedObject && o.isForage()) d[pair.Key] = o.ItemId;
            return d;
        }

        private static Dictionary<Vector2, string> ReadDebris(GameLocation loc)
        {
            var d = new Dictionary<Vector2, string>();
            foreach (var pair in loc.objects.Pairs)
                if (pair.Value is SObject o && DebrisKind(o) is string kind) d[pair.Key] = kind;
            return d;
        }

        /// <summary>
        /// What the stone golem can clear in its free time: weeds, twigs and the plain small stones the most basic
        /// pickaxe breaks (not ore nodes, not big boulders, which are resource clumps).
        /// </summary>
        private static string DebrisKind(SObject o)
        {
            if (o.IsWeeds()) return "weeds";
            if (o.IsTwig()) return "twig";
            if (o.IsBreakableStone() && o.Name == "Stone") return "stone";
            return null;
        }

        /// <summary>The farm's plain player chests. Stamped ones ("Não mexa") are left out unless <paramref name="withStamped"/>.</summary>
        private IEnumerable<(Point Tile, Chest Chest)> Chests(GameLocation loc, bool withStamped = false)
        {
            foreach (var pair in loc.objects.Pairs)
                if (pair.Value is Chest ch && ch.playerChest.Value && ch.SpecialChestType == Chest.SpecialChestTypes.None && (withStamped || !IsStamped(ch)))
                    yield return (new Point((int)pair.Key.X, (int)pair.Key.Y), ch);
        }

        private static bool IsStamped(SObject o) => o.modData.ContainsKey(NoTouchKey);

        /// <summary>The stamp item of the first try (2026-12-06) is gone; take it out of the inventory so no error item stays.</summary>
        private void RemoveOldStamp()
        {
            for (int i = 0; i < Game1.player.Items.Count; i++)
                if (Game1.player.Items[i]?.QualifiedItemId == OldStampQid) Game1.player.Items[i] = null;
        }

        // ---------------------------------------------------------------- risk lock (before the brain)
        /// <summary>
        /// The hard lock that runs before the net (quick spec action-risk-and-stamp): returns why the golem may not take this
        /// candidate, or null. The net only ever chooses among what passes, so it can never learn its way past a lock.
        /// </summary>
        private string Locked(Cand c, GameLocation loc)
        {
            if (!ActRisk.TryGetValue(c.Act, out int risk) || risk > this.TierMaxRisk) return "risco";
            if (loc != null && loc.objects.TryGetValue(new Vector2(c.Tile.X, c.Tile.Y), out SObject o) && IsStamped(o)) return "carimbo";
            return null;
        }

        /// <summary>Drops the locked candidates. True when the stamp stopped something the golem wanted.</summary>
        private bool ApplyLock(List<Cand> cands, GameLocation loc)
        {
            bool stamped = false;
            cands.RemoveAll(c =>
            {
                string why = this.Locked(c, loc);
                if (why == null) return false;
                stamped |= why == "carimbo";
                this.Monitor.Log($"[TRAVA] {Name(c.Act)} em {c.Tile} cortado: {why}.", LogLevel.Trace);
                return true;
            });
            return stamped;
        }

        /// <summary>The nearest chest the golem may store into, or default; shows "nao-mexa" when only stamped ones are left.</summary>
        private (Point Tile, Chest Chest) StoreChest(GameLocation loc)
        {
            var all = this.Chests(loc, withStamped: true).Where(x => !this.OnWalkCooldown(Act.Store, x.Tile))
                .Select(x => new Cand(Act.Store, x.Tile, false, false)).ToList();
            bool stamped = this.ApplyLock(all, loc);
            // copper: the chest where most of what it carries belongs; then the nearest
            Cand best = all.Where(x => this.HasLootFor(loc, x.Tile))
                .OrderByDescending(x => this.bag.Count(i => !this.data.SeedsSeen.Contains(i.ItemId) && this.ChestWeight(loc, x.Tile, this.KindOf(i).Kind) >= ChestKnowAt))
                .ThenBy(x => Manhattan(x.Tile, this.Tile)).FirstOrDefault()
                ?? all.OrderBy(x => Manhattan(x.Tile, this.Tile)).FirstOrDefault();
            if (best == null) { if (stamped) this.SayQuiet("nao-mexa", 90, 600); return default; }
            return this.Chests(loc).First(x => x.Tile == best.Tile);
        }

        // ---------------------------------------------------------------- the "Não mexa" mark (a button in the chest menu)
        /// <summary>The chest whose menu is open, if it is one the golems could use (plain player chest).</summary>
        private static Chest OpenGolemChest(out ItemGrabMenu menu)
        {
            menu = Game1.activeClickableMenu as ItemGrabMenu;
            return menu?.context is Chest ch && ch.playerChest.Value && ch.SpecialChestType == Chest.SpecialChestTypes.None ? ch : null;
        }

        /// <summary>
        /// Where the button sits (user request 2026-12-06): in its own little box on the left of the chest's grid, under the
        /// chest tab, so it reads as part of the chest and not of the game's buttons on the right.
        /// </summary>
        private static Rectangle NoTouchBounds(ItemGrabMenu menu)
        {
            IClickableMenu grid = menu.ItemsToGrabMenu;
            // the same side tab the game draws for the chest (ItemGrabMenu.draw), 100 px left of the grid; measured on a
            // screenshot (2026-12-08): 64 wide, 76 tall, the chest's tab sits from 4 to 80 px below the grid's top
            int x = (grid?.xPositionOnScreen ?? menu.xPositionOnScreen) - 100;
            int y = (grid?.yPositionOnScreen ?? menu.yPositionOnScreen) + 88;   // under the chest tab
            return new Rectangle(x, y, 64, 76);
        }

        /// <summary>A click on the button marks the open chest "Não mexa", or takes the mark off.</summary>
        private bool TryNoTouchButton(ButtonPressedEventArgs e)
        {
            if (e.Button != SButton.MouseLeft || OpenGolemChest(out ItemGrabMenu menu) is not Chest ch) return false;
            // menus are laid out at the UI scale; during input the plain getMouseX() reads at the world zoom, so ask for UI scale
            if (!NoTouchBounds(menu).Contains(Game1.getMouseX(true), Game1.getMouseY(true))) return false;
            this.Helper.Input.Suppress(e.Button);
            bool on = !IsStamped(ch);
            if (on) ch.modData[NoTouchKey] = "1"; else ch.modData.Remove(NoTouchKey);
            Game1.playSound(on ? "stoneStep" : "smallSelect");
            this.stampShowTicks = StampShowTicks;   // the mark shows on the chest for a moment once the menu closes
            this.Monitor.Log($"[NÃO MEXA] baú em {ch.TileLocation} {(on ? "marcado: os golens não mexem nele" : "liberado")}.", LogLevel.Info);
            return true;
        }

        /// <summary>Draws the button over the chest menu: full colour when marked, faded when not; the tooltip says which.</summary>
        private void DrawNoTouchButton(SpriteBatch b)
        {
            if (OpenGolemChest(out ItemGrabMenu menu) is not Chest ch || !this.balloons.TryGetValue("nao-mexa", out Texture2D icon)) return;
            Rectangle r = NoTouchBounds(menu);
            bool on = IsStamped(ch), hover = r.Contains(Game1.getMouseX(), Game1.getMouseY());
            // the game's own side tab (user 2026-12-08: look like the vanilla tabs), drawn as the game draws the chest's:
            // the tab sprite in Cursors opens downward, so it is turned a quarter left to open toward the chest (user 2026-12-08);
            // turned about its top-left corner, a piece w px long covers [y - 4w, y] and 64 px to the right.
            // marked = icon at full colour, not marked = faded
            const float quarterLeft = -MathF.PI / 2f;
            b.Draw(Game1.mouseCursors, new Vector2(r.X, r.Y + 44), new Rectangle(21, 368, 11, 16), Color.White, quarterLeft, Vector2.Zero, 4f, SpriteEffects.None, 1f);
            b.Draw(Game1.mouseCursors, new Vector2(r.X, r.Bottom), new Rectangle(16, 368, 12, 16), Color.White, quarterLeft, Vector2.Zero, 4f, SpriteEffects.None, 1f);
            float scale = hover ? 1.35f : 1.25f;
            b.Draw(icon, new Vector2(r.X + 36, r.Y + 38), null, Color.White * (on ? 1f : 0.4f), 0f,
                new Vector2(icon.Width / 2f, icon.Height / 2f), scale, SpriteEffects.None, 1f);
            if (hover) IClickableMenu.drawHoverText(b, this.Helper.Translation.Get(on ? "notouch.on" : "notouch.off"), Game1.smallFont);
            menu.drawMouse(b);
        }

        /// <summary>The marks show only for a moment after you close a chest you marked (a tidy farm, quick spec section 2).</summary>
        private void DrawStampMarks(SpriteBatch b)
        {
            if (this.stampShowTicks > 0 && Game1.activeClickableMenu == null) this.stampShowTicks--;
            if (this.stampShowTicks == 0 || Game1.currentLocation == null
                || !this.balloons.TryGetValue("nao-mexa", out Texture2D mark)) return;
            foreach (var pair in Game1.currentLocation.objects.Pairs)
            {
                if (pair.Value is not Chest || !IsStamped(pair.Value)) continue;
                Vector2 at = Game1.GlobalToLocal(Game1.viewport, new Vector2(pair.Key.X * 64 + 32, pair.Key.Y * 64 - 56));
                float fade = Math.Min(1f, this.stampShowTicks / 20f);
                b.Draw(mark, at, null, Color.White * fade, 0f, new Vector2(mark.Width / 2f, mark.Height), 2f, SpriteEffects.None, 0.99f);
            }
        }

        private static Point? NearestWaterTile(GameLocation loc, Point from)
        {
            // scan a box around the viewpoint for a refillable water tile (enough for a farm)
            Point? best = null; int bd = int.MaxValue;
            for (int x = from.X - 30; x <= from.X + 30; x++)
                for (int y = from.Y - 30; y <= from.Y + 30; y++)
                {
                    int d = Math.Abs(x - from.X) + Math.Abs(y - from.Y);
                    if (d >= bd || !loc.CanRefillWateringCanOnTile(x, y)) continue;
                    bd = d; best = new Point(x, y);
                }
            return best;
        }

        private int BagItems() => this.bag.Sum(i => i.Stack);
        /// <summary>Something to put away: anything but the seeds it plants, which stay with it.</summary>
        private bool HasLoot() => this.bag.Any(i => !this.data.SeedsSeen.Contains(i.ItemId));
        private float BagFrac() => Math.Min(1f, this.BagItems() / (float)this.BagMax);

        /// <summary>Your bag as the golem reads it: what you gathered since your last chest trip, against its own bag size.</summary>
        private float PlayerBagFrac() => Math.Min(1f, this.playerLoot / (float)Math.Max(1, this.BagMax));

        // ---------------------------------------------------------------- capture (Spike 1)
        private void OnInventoryChanged(object sender, InventoryChangedEventArgs e)
        {
            if (!e.IsLocalPlayer) return;
            foreach (Item item in e.Added) if (item is not Tool) this.playerLoot += item.Stack;
            foreach (Item item in e.Removed) if (item is not Tool) this.playerLoot -= item.Stack;
            foreach (ItemStackSizeChange c in e.QuantityChanged) this.playerLoot += c.NewSize - c.OldSize;
            this.playerLoot = Math.Max(0, this.playerLoot);
            foreach (Item item in e.Added) this.recentAdds.Add((this.tick, item.ItemId));
            foreach (Item item in e.Removed) this.recentRemoves.Add((this.tick, item.ItemId));
            foreach (ItemStackSizeChange c in e.QuantityChanged)
            {
                if (c.NewSize > c.OldSize) this.recentAdds.Add((this.tick, c.Item.ItemId));
                else if (c.NewSize < c.OldSize) this.recentRemoves.Add((this.tick, c.Item.ItemId));
            }
            foreach (Item item in e.Removed.Concat(e.QuantityChanged.Where(c => c.NewSize < c.OldSize).Select(c => c.Item)))
                if (item is StardewValley.Object o && o.Category == StardewValley.Object.SeedsCategory) this.recentSeedUse.Add((this.tick, item.ItemId));
        }

        private void Capture(Farmer p)
        {
            GameLocation loc = p.currentLocation;
            if (loc == null) return;
            if (p.UsingTool) this.lastToolTick = this.tick;

            bool rebuild = this.soilLoc != loc.NameOrUniqueName;
            // your seeds, counted each look: a stack that shrank is a seed you just used (the inventory event alone missed it)
            var seedsNow = new Dictionary<string, int>();
            foreach (Item it in p.Items)
                if (it is StardewValley.Object so && so.Category == StardewValley.Object.SeedsCategory)
                    seedsNow[it.ItemId] = seedsNow.GetValueOrDefault(it.ItemId) + it.Stack;
            if (!rebuild && this.seedCounts != null)
                foreach (var (id, n) in this.seedCounts)
                    if (seedsNow.GetValueOrDefault(id) < n) this.recentSeedUse.Add((this.tick, id));
            this.seedCounts = seedsNow;
            Dictionary<Vector2, Soil> before = rebuild ? null : new Dictionary<Vector2, Soil>(this.soil);
            Dictionary<Vector2, string> debrisBefore = rebuild ? null : new Dictionary<Vector2, string>(this.debris);
            Dictionary<Vector2, string> forageBefore = rebuild ? null : new Dictionary<Vector2, string>(this.forage);
            float canFracBefore = this.lastCanFrac;

            // the watering can: pours (water) and refills
            if (p.CurrentTool is WateringCan can)
            {
                int w = can.WaterLeft;
                if (this.lastWater >= 0 && w < this.lastWater) { this.lastCanDropTick = this.tick; this.canDropBudget += this.lastWater - w; }
                if (this.lastWater >= 0 && w > this.lastWater && before != null)
                {
                    Vector2 grab = p.GetGrabTile();
                    if (loc.CanRefillWateringCanOnTile((int)grab.X, (int)grab.Y))
                    {
                        View v = this.BuildTeacherView(loc, before, debrisBefore, p, canFracBefore);
                        this.RecordDemo(Act.Refill, new Point((int)grab.X, (int)grab.Y), v);
                    }
                }
                this.lastWater = w;
                this.lastCanFrac = can.waterCanMax > 0 ? Math.Clamp(w / (float)can.waterCanMax, 0f, 1f) : 1f;
            }
            else this.lastWater = -1;

            if (rebuild) { this.soil.Clear(); this.debris.Clear(); this.forage.Clear(); this.chestSnap.Clear(); this.soilLoc = loc.NameOrUniqueName; }

            var soilNow = ReadSoil(loc);
            var debrisNow = ReadDebris(loc);
            var forageNow = ReadForage(loc);
            foreach (var (k, s) in soilNow) this.soil[k] = s;
            foreach (var k in this.soil.Keys.Where(k => !soilNow.ContainsKey(k)).ToList()) this.soil.Remove(k);
            this.debris.Clear(); foreach (var (k, s) in debrisNow) this.debris[k] = s;
            this.forage.Clear(); foreach (var (k, s) in forageNow) this.forage[k] = s;
            if (before == null) { this.SnapChests(loc); return; }
            this.teacherForage = forageBefore;

            // copper tier (A5, A6, A7): tilling, planting and foraging. The demonstrations are recorded in any tier (a stone
            // golem that becomes copper keeps what it saw), but only a copper golem offers them as candidates.
            bool hoeing = p.CurrentTool is Hoe && this.tick - this.lastToolTick <= MatchWindow * 2;
            foreach (var (tile, now) in soilNow)
            {
                var pt = new Point((int)tile.X, (int)tile.Y);
                if (!before.TryGetValue(tile, out Soil was))
                {
                    if (hoeing && Vector2.Distance(tile, p.Tile) <= WaterReach)
                    {
                        this.NoteTillSeen(loc, pt, before);
                        this.RememberField(loc, pt);
                        this.RecordDemo(Act.Till, pt, this.BuildTeacherView(loc, before, debrisBefore, p, canFracBefore));
                    }
                    continue;
                }
                if (!was.HasCrop && now.HasCrop)
                {
                    // the seed you spent: the crop's own seed if it left your hands, else any seed that just did (mixed seeds
                    // turn into another crop's seed when planted, so the crop's id does not match what you held)
                    string used = now.SeedId != null && this.recentSeedUse.Any(r => r.Id == now.SeedId && this.tick - r.Tick <= MatchWindow * 4)
                        ? now.SeedId
                        : this.recentSeedUse.Where(r => this.tick - r.Tick <= MatchWindow * 4).Select(r => r.Id).LastOrDefault();
                    if (used == null || Vector2.Distance(tile, p.Tile) > WaterReach)
                    {
                        // the golem's own planting is not a lesson and not worth a line
                        if (Vector2.Distance(tile, p.Tile) <= WaterReach && Manhattan(pt, this.Tile) > 1) this.Monitor.Log($"[PLANTAR] nasceu planta em {pt} mas não vi semente sair da sua mão (semente da planta: {now.SeedId ?? "?"}).", LogLevel.Trace);
                        continue;
                    }
                    this.RecordDemo(Act.Plant, pt, this.BuildTeacherView(loc, before, debrisBefore, p, canFracBefore));
                    if (!this.data.SeedsSeen.Contains(used)) this.data.SeedsSeen.Add(used);
                    this.data.LastSeed = used;
                }
            }
            foreach (var (tile, id) in forageBefore)
            {
                if (forageNow.ContainsKey(tile) || Vector2.Distance(tile, p.Tile) > HandReach) continue;
                int hit = this.recentAdds.FindIndex(a => a.Id == id && this.tick - a.Tick <= MatchWindow);
                if (hit < 0) continue;
                this.recentAdds.RemoveAt(hit);
                this.RecordDemo(Act.Forage, new Point((int)tile.X, (int)tile.Y), this.BuildTeacherView(loc, before, debrisBefore, p, canFracBefore));
            }

            // watering and harvesting
            foreach (var (tile, now) in soilNow)
            {
                if (!before.TryGetValue(tile, out Soil was)) continue;
                var pt = new Point((int)tile.X, (int)tile.Y);
                if (!was.Watered && now.Watered)
                {
                    bool near = Vector2.Distance(tile, p.Tile) <= WaterReach;
                    bool evidence = this.tick - this.lastCanDropTick <= MatchWindow && this.canDropBudget > 0;
                    if (near && evidence)
                    {
                        this.canDropBudget--;
                        // the extra (2026-12-10): it sees your water land away from you, in a straight line
                        Point you = p.TilePoint;
                        if (you.X == pt.X || you.Y == pt.Y) this.NoticeReach(new[] { Manhattan(you, pt) }, "a sua água");
                        this.RecordDemo(Act.Water, pt, this.BuildTeacherView(loc, before, debrisBefore, p, canFracBefore));
                    }
                }
                if (was.Ready && !now.Ready)
                    this.pendingHarvests.Add((this.tick, pt, was.HarvestId, this.BuildTeacherView(loc, before, debrisBefore, p, canFracBefore)));
            }
            if (this.tick - this.lastCanDropTick > MatchWindow) this.canDropBudget = 0;

            for (int i = this.pendingHarvests.Count - 1; i >= 0; i--)
            {
                var h = this.pendingHarvests[i];
                int hit = this.recentAdds.FindIndex(a => a.Id == h.Id && Math.Abs(a.Tick - h.Tick) <= MatchWindow);
                if (hit >= 0) { this.recentAdds.RemoveAt(hit); this.pendingHarvests.RemoveAt(i); this.RecordDemo(Act.Harvest, h.Tile, h.View); }
                else if (this.tick - h.Tick > PendingExpiry) this.pendingHarvests.RemoveAt(i);
            }

            // clearing a weed, twig or small stone next to you (user decision 2026-12-10: leisure is a decision of the net,
            // so your clearing teaches when it is worth it, against storing and the rest)
            if (debrisBefore != null)
                foreach (var (tile, _) in debrisBefore)
                {
                    var pt = new Point((int)tile.X, (int)tile.Y);
                    if (this.debris.ContainsKey(tile)) continue;
                    this.clearedAt[pt] = this.tick;   // your next step through here was a step through debris
                    if (Manhattan(pt, p.TilePoint) > HandReach || Manhattan(pt, this.Tile) <= 1) continue;
                    this.RecordDemo(Act.Clear, pt, this.BuildTeacherView(loc, before, debrisBefore, p, canFracBefore));
                }

            // storing in a chest: a chest gains an item the player just lost, and the player is next to it
            foreach (var (ctile, chest) in this.Chests(loc))
            {
                var key = new Vector2(ctile.X, ctile.Y);
                var now = ChestCounts(chest);
                if (this.chestSnap.TryGetValue(key, out var was) && Manhattan(p.TilePoint, ctile) <= HandReach)
                {
                    foreach (var (id, qty) in now)
                        if (qty > was.GetValueOrDefault(id) && this.recentRemoves.Any(r => r.Id == id && this.tick - r.Tick <= MatchWindow * 2))
                            this.NoteChestPut(loc, ctile, id);
                    foreach (var (id, qty) in was)
                        if (qty > now.GetValueOrDefault(id) && this.recentAdds.Any(r => r.Id == id && this.tick - r.Tick <= MatchWindow * 2))
                            this.chestTakes.Add((this.tick, id, ctile));
                    foreach (var (id, qty) in now)
                        if (qty > was.GetValueOrDefault(id) && this.recentRemoves.Any(r => r.Id == id && this.tick - r.Tick <= MatchWindow * 2))
                        {
                            this.RecordDemo(Act.Store, ctile, this.BuildTeacherView(loc, before, debrisBefore, p, canFracBefore));
                            this.playerLoot = 0;
                            break;
                        }
                }
                this.chestSnap[key] = now;
            }

            this.recentAdds.RemoveAll(a => this.tick - a.Tick > PendingExpiry);
            this.recentRemoves.RemoveAll(a => this.tick - a.Tick > PendingExpiry * 2);
            this.recentSeedUse.RemoveAll(a => this.tick - a.Tick > PendingExpiry * 2);
        }

        private void SnapChests(GameLocation loc)
        {
            foreach (var (ctile, chest) in this.Chests(loc)) this.chestSnap[new Vector2(ctile.X, ctile.Y)] = ChestCounts(chest);
        }

        private static Dictionary<string, int> ChestCounts(Chest chest)
        {
            var d = new Dictionary<string, int>();
            foreach (Item i in chest.Items) if (i != null) d[i.ItemId] = d.GetValueOrDefault(i.ItemId) + i.Stack;
            return d;
        }

        // ---------------------------------------------------------------- what goes in each chest (copper watches, iron will move)
        /// <summary>The kind of an item: its category (vegetables, fruit, resources...) or, without one, the item itself.</summary>
        private (string Kind, string Name) KindOf(Item i)
        {
            if (this.kindOf.TryGetValue(i.ItemId, out var k)) return k;
            string cat = i.Category != 0 ? i.getCategoryName() : "";
            k = i.Category != 0 && !string.IsNullOrEmpty(cat) ? ($"c{i.Category}", cat) : ($"i{i.ItemId}", i.DisplayName);
            this.kindOf[i.ItemId] = k;
            return k;
        }

        private (string Kind, string Name)? KindOfId(string id)
        {
            if (this.kindOf.TryGetValue(id, out var k)) return k;
            Item i = ItemRegistry.Create(id, 1, 0, allowNull: true);
            return i == null ? null : this.KindOf(i);
        }

        private string ChestKey(GameLocation loc, Point t) => $"{loc.NameOrUniqueName}|{t.X},{t.Y}";

        private float ChestWeight(GameLocation loc, Point t, string kind) =>
            this.data.ChestKinds.TryGetValue(this.ChestKey(loc, t), out var m) ? m.GetValueOrDefault(kind) : 0f;

        private void AddChestWeight(GameLocation loc, Point t, (string Kind, string Name) k, float delta, string why)
        {
            string key = this.ChestKey(loc, t);
            if (!this.data.ChestKinds.TryGetValue(key, out var m)) this.data.ChestKinds[key] = m = new();
            float was = m.GetValueOrDefault(k.Kind), now = Math.Max(0f, Math.Min(10f, was + delta));
            m[k.Kind] = now;
            if (was < ChestKnowAt && now >= ChestKnowAt)
            {
                this.Monitor.Log($"[BAÚ] {this.GolemName} percebeu que {k.Name} vai no baú em {t} ({why}).", LogLevel.Info);
                this.SayQuiet("curioso", 90, 300);
            }
        }

        /// <summary>You put something in a chest: that kind goes there. If you just took it out of another chest, it does not go there.</summary>
        private void NoteChestPut(GameLocation loc, Point chest, string id)
        {
            if (!this.Cobre || this.KindOfId(id) is not { } k) return;
            this.chestTakes.RemoveAll(x => this.tick - x.Tick > 1800);
            int from = this.chestTakes.FindLastIndex(x => x.Id == id && x.From != chest);
            if (from >= 0)
            {
                Point a = this.chestTakes[from].From;
                this.chestTakes.RemoveAt(from);
                this.AddChestWeight(loc, a, k, -1f, "você tirou de lá");
                this.Monitor.Log($"[BAÚ] {this.GolemName} viu você mudar {k.Name} do baú em {a} para o baú em {chest}.", LogLevel.Debug);
            }
            this.AddChestWeight(loc, chest, k, 1f, from >= 0 ? "você mudou de baú" : "você guarda lá");
        }

        /// <summary>It opens a chest: what is inside, it takes as that chest's (a little: at least 1 for each kind present).</summary>
        private void LookInChest(GameLocation loc, Point t, Chest ch)
        {
            if (!this.Cobre) return;
            foreach (var k in ch.Items.Where(i => i != null).Select(this.KindOf).Distinct())
                if (this.ChestWeight(loc, t, k.Kind) < 1f) this.AddChestWeight(loc, t, k, 1f - this.ChestWeight(loc, t, k.Kind), "viu lá dentro");
        }

        /// <summary>The chest where this kind belongs, if it is not this one: one it is sure of, clearly more than this, with room.</summary>
        private Point? BelongsElsewhere(GameLocation loc, Item item, Point here)
        {
            if (!this.Cobre) return null;
            var k = this.KindOf(item);
            float mine = this.ChestWeight(loc, here, k.Kind);
            Point? best = null; float top = Math.Max(ChestKnowAt, mine + 1f) - 0.001f;
            foreach (var (t, ch) in this.Chests(loc))
            {
                if (t == here) continue;
                float w = this.ChestWeight(loc, t, k.Kind);
                if (w <= top) continue;
                if (ch.Items.Count(i => i != null) >= ch.GetActualCapacity() && !ch.Items.Any(i => i != null && i.canStackWith(item))) continue;
                best = t; top = w;
            }
            return best;
        }

        /// <summary>Whether it has anything to leave in this chest (something of its own that does not belong in another).</summary>
        private bool HasLootFor(GameLocation loc, Point chest) =>
            this.bag.Any(i => !this.data.SeedsSeen.Contains(i.ItemId) && this.BelongsElsewhere(loc, i, chest) == null);

        /// <summary>The teacher's viewpoint (condition C6): the world before the action, seen from the teacher.</summary>
        private View BuildTeacherView(GameLocation loc, Dictionary<Vector2, Soil> before, Dictionary<Vector2, string> debrisBefore, Farmer p, float canFrac)
        {
            return this.BuildView(loc, before, debrisBefore, p.TilePoint, this.teacherLast, this.teacherPrev, canFrac, this.PlayerBagFrac(), forTeacher: true);
        }

        private void RecordDemo(Act act, Point tile, View v)
        {
            int label = v.Cands.FindIndex(c => c.Act == act && (act == Act.Refill || c.Tile == tile));
            if (act is Act.Water or Act.Harvest or Act.Till or Act.Plant) { this.teacherPrev = this.teacherLast; this.teacherLast = tile; }
            if (act != Act.Clear) this.NoteHabit(tile);   // a loose weed is not where you farm
            if (label < 0)
            {
                // the area grew with this action: rebuild the candidates once so the acted tile is in them
                v = this.BuildView(Game1.getLocationFromName(this.soilLoc), this.soil, this.debris, v.From, v.Last, v.Prev, v.WaterFrac, v.BagFrac, forTeacher: true);
                label = v.Cands.FindIndex(c => c.Act == act && (act == Act.Refill || c.Tile == tile));
            }
            if (label < 0) { this.Monitor.Log($"[DEMO] {Name(act)} em {tile}: sem candidato correspondente (descartada).", LogLevel.Trace); return; }
            if (act != Act.Clear && this.data.FirstWorkDemoDay == 0)
            {
                this.data.FirstWorkDemoDay = SDate.Now().DaysSinceStart;
                this.Monitor.Log($"[LAZER] primeira aula de trabalho hoje; o lazer começa amanhã.", LogLevel.Info);
            }
            var x = Features.Extract(v);
            // did it already know? If its own guess was this same choice, with confidence, there is nothing new to learn:
            // it only keeps one in every few of those (so the night still remembers the easy ones) and does not train now.
            // Before, every repeat (planting potatoes it already plants well) trained on 200 lessons on the spot and froze the game.
            bool knew = false;
            if (x.Count >= 2 && this.Has(act))
            {
                double[] guess = this.data.Net.Probs(x, 1.0, 0);
                knew = Array.IndexOf(guess, guess.Max()) == label && guess[label] >= KnewConfidence;
            }
            if (knew)
            {
                if (++this.knewInARow % KeepOneKnownIn == 0) this.data.Demos.Add(new Demo { X = x, Label = label, Act = act.ToString() });
                this.Monitor.Log($"[DEMO] {Name(act)} em {tile}: já sabia (pensou o mesmo que você).", LogLevel.Trace);
                return;
            }
            this.knewInARow = 0;
            this.data.Demos.Add(new Demo { X = x, Label = label, Act = act.ToString() });
            this.demosToday++;
            bool tierCan = !(act is Act.Till or Act.Plant or Act.Forage) || this.Cobre;
            if (!this.Has(act) && tierCan && act != Act.Clear)
            {
                this.data.Unlocked.Add(act.ToString());
                this.Say("aprendeu", 120);
                this.SetPose("celebrate");
                this.Monitor.Log($"[APRENDEU] o golem viu você {Name(act)} e agora pode fazer isso.", LogLevel.Info);
            }
            else if (!tierCan && this.data.Demos.Count(d => d.Act == act.ToString()) == 1)
                this.Monitor.Log($"[DEMO] o golem de pedra viu você {Name(act)}; guarda a lição para quando for de cobre.", LogLevel.Info);
            // a light lesson now (the new one a few times, plus a few recent ones so it does not forget); the full study is at night
            // studied a little each frame (StudySome): the new one three times, mixed with up to 30 recent ones so it does not forget
            Demo fresh = this.data.Demos[^1];
            var lessons = this.data.Demos.Skip(Math.Max(0, this.data.Demos.Count - 31)).Take(30).ToList();
            lessons.AddRange(new[] { fresh, fresh, fresh });
            foreach (Demo d in lessons.OrderBy(_ => this.rng.Next()).ToList())
                this.ToStudy(() => Learn.Clone(this.data.Net, new List<Demo> { d }, 1, this.rng));
            this.Monitor.Log($"[DEMO] {Name(act)} em {tile}: aprendeu algo novo ({v.Cands.Count} candidatos). Total: {this.data.Demos.Count}. Para estudar: {this.study.Count}.", LogLevel.Info);
        }

        /// <summary>Free mode (default): any tile. Area mode: only inside the marked area.</summary>
        private bool InWork(Point t) => !this.data.UseArea || this.area.Contains(t);


        /// <summary>
        /// Candidates from one viewpoint. For the teacher: every activity (the matcher ignores unlocks and the golem's
        /// own limits). For the golem: only what it has learned, with the hard rules (no wet tiles, no water without
        /// water when refill is learned, no picking up with a full bag, clearing only when there is nothing else to do).
        /// </summary>
        private View BuildView(GameLocation loc, Dictionary<Vector2, Soil> world, Dictionary<Vector2, string> deb, Point from, Point? last, Point? prev, float waterFrac, float bagFrac, bool forTeacher)
        {
            var v = new View { From = from, Last = last, Prev = prev, TimeOfDay = Game1.timeOfDay, WaterFrac = waterFrac, BagFrac = bagFrac, Habit = loc != null ? this.HabitTiles(loc) : null };
            bool bagFull = !forTeacher && this.BagItems() >= this.BagMax;
            bool canWater = forTeacher || (this.Has(Act.Water) && (!this.Has(Act.Refill) || this.water > 0));
            bool canHarvest = forTeacher || (this.Has(Act.Harvest) && !bagFull);
            foreach (var (tile, s) in world)
            {
                var pt = new Point((int)tile.X, (int)tile.Y);
                if (!this.InWork(pt)) continue;
                if (s.HasCrop) v.CropTiles++;
                if (canWater && (forTeacher || !s.Watered)) v.Cands.Add(new Cand(Act.Water, pt, !s.Watered, s.Ready));
                if (canHarvest && s.HasCrop && s.Ready) v.Cands.Add(new Cand(Act.Harvest, pt, !s.Watered, true));
            }
            // clearing: for the teacher, the weeds around; for the golem, Decide adds them when the chores are done (leisure)
            // (the nearest 13: every tile within your reach fits, and a weedy farm does not flood the choice)
            if (forTeacher && deb != null)
                foreach (Point pt in deb.Keys.Select(k => new Point((int)k.X, (int)k.Y)).Where(t => Manhattan(t, from) <= LeisureRadius)
                             .OrderBy(t => Manhattan(t, from)).Take(13))
                    v.Cands.Add(new Cand(Act.Clear, pt, false, false));
            if (loc != null && (forTeacher ? waterFrac < 1f : this.Has(Act.Refill) && this.water < this.WaterMax))
            {
                Point? w = NearestWaterTile(loc, from);
                if (w.HasValue) v.Cands.Add(new Cand(Act.Refill, w.Value, false, false));
            }
            // storing is always on the table while it carries something: when to go is the net's call, learned from when you go
            if (loc != null && (forTeacher || (this.Has(Act.Store) && this.HasLoot())))
                foreach (var (ctile, _) in this.Chests(loc, withStamped: true))
                    if (forTeacher || this.HasLootFor(loc, ctile))   // the right chest for what it carries (copper learns which)
                        v.Cands.Add(new Cand(Act.Store, ctile, false, false));
            if (loc != null && (forTeacher || this.Cobre)) this.AddCopperCands(v, loc, world, from, bagFull, forTeacher);
            return v;
        }

        /// <summary>
        /// Copper tier (A5 till, A6 plant, A7 forage). For the teacher: the tiles around you that could be tilled, every empty
        /// tilled tile and every forage. For the golem: only what it learned, inside the safety rules of the quick spec
        /// action-risk-and-stamp: it tills only in a tidy shape (B3: tiles it saw tilled, or a gap between tilled tiles in a
        /// row or a column) and only when it has seeds for them; it plants only seeds it saw you plant (B5).
        /// </summary>
        private void AddCopperCands(View v, GameLocation loc, Dictionary<Vector2, Soil> world, Point from, bool bagFull, bool forTeacher)
        {
            string seed = null; int seeds;
            if (forTeacher) seeds = Game1.player.Items.Where(i => i != null && i.Category == SObject.SeedsCategory).Sum(i => i.Stack);
            else seed = this.SeedToPlant(loc, out seeds);
            v.SeedFrac = Math.Min(1f, seeds / 10f);

            // plant: empty tilled tiles where the seed grows now
            var empty = new List<Point>();
            if (forTeacher || (this.Has(Act.Plant) && seed != null && (!bagFull || this.SeedsInBag(seed) > 0)))
                foreach (var (tile, s) in world)
                {
                    var pt = new Point((int)tile.X, (int)tile.Y);
                    if (s.HasCrop || !this.InWork(pt)) continue;
                    if (!forTeacher && !(loc.terrainFeatures.TryGetValue(tile, out TerrainFeature f) && f is HoeDirt hd && hd.crop == null && hd.canPlantThisSeedHere(seed))) continue;
                    empty.Add(pt);
                    v.Cands.Add(new Cand(Act.Plant, pt, !s.Watered, false));
                }

            // till: only when the tilled tiles waiting for a seed are fewer than the seeds it has
            if (forTeacher)
            {
                for (int dx = -4; dx <= 4; dx++)
                    for (int dy = -4; dy <= 4; dy++)
                    {
                        var t = new Point(from.X + dx, from.Y + dy);
                        var tv = new Vector2(t.X, t.Y);
                        // the tile you just tilled is dirt now: it still counts as one you could have tilled
                        bool justTilled = loc.terrainFeatures.TryGetValue(tv, out TerrainFeature jf) && jf is HoeDirt;
                        if (Math.Abs(dx) + Math.Abs(dy) <= 4 && !world.ContainsKey(tv) && (justTilled || this.Tillable(loc, t))) v.Cands.Add(new Cand(Act.Till, t, true, false));
                    }
            }
            else if (this.Has(Act.Till) && this.Has(Act.Plant) && seed != null && this.tillsToday < this.config.TillPerDay
                     && seeds > empty.Count && SeedGrowsNow(loc, seed))
                foreach (Point t in this.TillTiles(loc, world).OrderBy(t => Manhattan(t, from)).Take(Math.Min(40, seeds - empty.Count)))
                    v.Cands.Add(new Cand(Act.Till, t, true, false));
            // a field you approved (iron's idea, quick spec proposals 2a): every tile of it is tilled, even where no seed is left
            if (!forTeacher && this.Has(Act.Till) && this.data.PlotTodo.Count > 0 && loc is Farm)
                foreach (Point t in this.PlotTodoTiles(loc, world).OrderBy(t => Manhattan(t, from)).Take(40))
                    if (!v.Cands.Any(c => c.Act == Act.Till && c.Tile == t)) v.Cands.Add(new Cand(Act.Till, t, true, false));

            // forage: what the game spawned on the ground
            if (forTeacher || (this.Has(Act.Forage) && !bagFull))
                foreach (var (tile, _) in forTeacher && this.teacherForage != null ? this.teacherForage : ReadForage(loc))
                {
                    var pt = new Point((int)tile.X, (int)tile.Y);
                    if (this.InWork(pt)) v.Cands.Add(new Cand(Act.Forage, pt, false, false));
                }
        }

        /// <summary>Ground the copper golem may till: diggable, free of objects and terrain features, and walkable.</summary>
        private bool Tillable(GameLocation loc, Point t)
        {
            var v = new Vector2(t.X, t.Y);
            return loc.doesTileHaveProperty(t.X, t.Y, "Diggable", "Back") != null && !loc.objects.ContainsKey(v)
                && !loc.terrainFeatures.ContainsKey(v) && GateAt(loc, t) == null && this.Passable(loc, t);
        }

        /// <summary>
        /// Rule B3 ("arar só em forma arrumada"): tiles it saw tilled that went back to grass, and gaps between tilled tiles
        /// (tilled dirt on both sides in the same row or column, up to 3 tiles away). Never a loose hole in the lawn, and it
        /// never pushes a field out on its own: a new field is always yours first.
        /// </summary>
        private HashSet<Point> TillTiles(GameLocation loc, Dictionary<Vector2, Soil> world)
        {
            var hoed = world.Keys.Select(k => new Point((int)k.X, (int)k.Y)).ToHashSet();
            var result = new HashSet<Point>();
            if (loc is Farm)
                foreach (Point t in this.FieldTiles())
                    if (!hoed.Contains(t) && this.InWork(t) && this.Tillable(loc, t)) result.Add(t);
            bool Side(Point n, Point step) { for (int k = 1; k <= 3; k++) if (hoed.Contains(new Point(n.X + step.X * k, n.Y + step.Y * k))) return true; return false; }
            foreach (Point h in hoed)
                foreach (Point d in Dirs)
                {
                    var n = new Point(h.X + d.X, h.Y + d.Y);
                    if (hoed.Contains(n) || result.Contains(n) || !this.InWork(n) || !this.Tillable(loc, n)) continue;
                    if ((Side(n, new Point(1, 0)) && Side(n, new Point(-1, 0))) || (Side(n, new Point(0, 1)) && Side(n, new Point(0, -1)))) result.Add(n);
                }
            return result;
        }

        private IEnumerable<Point> FieldTiles()
        {
            foreach (string s in this.data.Field)
            {
                string[] xy = s.Split(',');
                if (xy.Length == 2 && int.TryParse(xy[0], out int x) && int.TryParse(xy[1], out int y)) yield return new Point(x, y);
            }
        }

        /// <summary>Remembers a tilled farm tile (yours or its own), so it can till it again when the dirt goes back to grass.</summary>
        private void RememberField(GameLocation loc, Point t)
        {
            if (loc is not Farm) return;
            string key = $"{t.X},{t.Y}";
            if (!this.data.Field.Contains(key)) this.data.Field.Add(key);
        }

        private int SeedsInBag(string seed) => this.bag.Where(i => i.ItemId == seed).Sum(i => i.Stack);

        /// <summary>
        /// The seed it would plant and how many it can get: first the seed you planted last, then any other seed it saw you
        /// plant; first from its bag, then from a chest (rule B5: it only takes from a chest what it saw you use for this).
        /// </summary>
        private string SeedToPlant(GameLocation loc, out int count)
        {
            count = 0;
            if (this.data.SeedsSeen.Count == 0) return null;
            var order = this.data.SeedsSeen.OrderByDescending(s => s == this.data.LastSeed).ToList();
            foreach (string s in order)
            {
                int n = this.SeedsInBag(s) + this.Chests(loc).Sum(c => c.Chest.Items.Where(i => i?.ItemId == s).Sum(i => i.Stack));
                if (n > 0 && SeedGrowsNow(loc, s)) { count = n; return s; }
            }
            return null;
        }

        private static bool SeedGrowsNow(GameLocation loc, string seed) =>
            Crop.TryGetData(seed, out var crop) && (loc.SeedsIgnoreSeasonsHere() || crop.Seasons.Contains(loc.GetSeason()));

        /// <summary>A chest it may take this seed from (not stamped), nearest first.</summary>
        private (Point Tile, Chest Chest) SeedChest(GameLocation loc, string seed) =>
            this.Chests(loc).Where(c => c.Chest.Items.Any(i => i?.ItemId == seed) && !this.OnWalkCooldown(Act.Plant, c.Tile))
                .OrderBy(c => Manhattan(c.Tile, this.Tile)).FirstOrDefault();

        // ---------------------------------------------------------------- working alone
        private void Work()
        {
            if (this.pauseTicks > 0) { this.pauseTicks--; return; }
            if (this.actTicksLeft > 0)
            {
                if (--this.actTicksLeft == 0)
                {
                    if (this.errandBusy) this.FinishErrand();
                    else if (this.spilling) this.FinishSpill();
                    else if (this.refilling) this.FinishRefill();
                    else this.Finish();
                }
                return;
            }
            if (this.IsWalking) return;
            if (this.errand != null) { this.RunErrand(); return; }
            if (this.pending != null)
            {
                if (this.refilling) this.StartRefill();
                else if (this.pending.Act == Act.Water && this.WaterStand(this.pending.Tile) is Point stand)
                {
                    if (this.Tile == stand) this.StartAct(); else this.PathTo(stand, 0);
                }
                else if (Manhattan(this.Tile, this.pending.Tile) > 1 || !this.Passable(Game1.getLocationFromName(this.golemLoc), this.Tile)) this.PathTo(this.pending.Tile, 1);
                else this.StartAct();
                return;
            }
            if (this.tick < this.nextStepTick || this.tick % DecideEvery != 0) return;
            this.Decide();
        }

        private void Decide()
        {
            GameLocation loc = Game1.getLocationFromName(this.golemLoc);
            if (loc == null) return;
            if (this.data.Unlocked.Count == 0)
            {
                // knows nothing yet: curious when you come close, as if asking to be shown
                this.anim = "idle";
                if (Game1.player.currentLocation?.NameOrUniqueName == this.golemLoc && Manhattan(Game1.player.TilePoint, this.Tile) <= 4) this.SayQuiet("curioso", 90, 900);
                return;
            }
            this.stuckReason = null;

            // a full bag has no room left: it stores first (user decision Q4; since 2026-12-10 also when storing is learned,
            // the one hard rule left on storing)
            if (this.BagItems() >= this.BagMax && this.HasLoot())
            {
                var c = this.StoreChest(loc);
                if (c.Chest != null) { this.Begin(new Cand(Act.Store, c.Tile, false, false), loc, scripted: true); return; }
            }

            var world = ReadSoil(loc);
            var deb = ReadDebris(loc);
            View v = this.BuildView(loc, world, deb, this.Tile, this.golemLast, this.golemPrev, this.water / (float)this.WaterMax, this.BagFrac(), forTeacher: false);
            v.Cands.RemoveAll(c => !Features.Needed(c, v) || this.OnWalkCooldown(c.Act, c.Tile));
            // the risk lock and the stamp, before the net: the brain only chooses among what passes
            bool wantedStore = v.Cands.Any(c => c.Act == Act.Store);
            if (this.ApplyLock(v.Cands, loc) && wantedStore && !v.Cands.Any(c => c.Act == Act.Store)) this.SayQuiet("nao-mexa", 90, 600);

            // a refill alone is not work: with nothing to water, it would only go fill up
            bool hasWork = v.Cands.Any(c => c.Act is Act.Water or Act.Harvest or Act.Till or Act.Plant or Act.Forage);
            bool leisure = false;
            bool dryTiles = this.Has(Act.Water) && world.Any(kv => !kv.Value.Watered && this.InWork(new Point((int)kv.Key.X, (int)kv.Key.Y)));
            if (!hasWork && !(dryTiles && v.Cands.Any(c => c.Act == Act.Refill)))
            {
                if (this.StuckCheck(loc, world, dryTiles)) return;
                // copper: the work is done, so the bucket goes back home (with the water left in it) before anything else
                if (this.Cobre && this.bucketAt != BucketAt.Home)
                {
                    this.StartErrand("homebucket", this.bucketAt == BucketAt.Ground ? this.bucketTile : this.Tile);
                    return;
                }
                // leisure is a decision too (user decision 2026-12-10): the weeds around go on the table next to storing,
                // and the net weighs "pick up one more" against "go to the chest now"
                if (this.LeisureAllowed) v.Cands.AddRange(this.LeisureTargets(loc, deb));
                leisure = v.Cands.Any(c => c.Act is Act.Clear or Act.Store);
                if (!leisure)
                {
                    // the end of leisure: what it picked up on its own it also puts away on its own, before resting
                    // (only when storing is not learned or the chests are stamped: otherwise the net already had that choice)
                    if (this.HasLoot())
                    {
                        var c = this.StoreChest(loc);
                        if (c.Chest != null)
                        {
                            this.Monitor.Log($"[LAZER] acabou o lazer; leva o que juntou ({this.BagItems()} itens) para o baú em {c.Tile}.", LogLevel.Trace);
                            this.Begin(new Cand(Act.Store, c.Tile, false, false), loc, scripted: true);
                            return;
                        }
                    }
                    if (this.water > 0 && !this.Cobre) { this.StartSpill("vai sentar"); return; }
                    if (this.anim != "sit" && this.anim != "sitdown")
                    {
                        this.SayQuiet("sono", 90, 1800);
                        // copper: it sits down first (Sentando), then rests sitting (Sentado)
                        if (this.frames.ContainsKey($"sitdown/{this.facing}")) { this.anim = "sitdown"; this.animTick = 0; this.pauseTicks = this.AnimTicks("sitdown"); return; }
                    }
                    this.anim = "sit";
                    return;
                }
            }
            // there is work again: a sitting copper golem stands up first (Levantando)
            if (this.anim is "sit" or "sitdown" && this.frames.ContainsKey("standup/south"))
            {
                this.anim = "standup"; this.animTick = 0; this.pauseTicks = this.AnimTicks("standup");
                return;
            }
            if (this.anim == "standup") this.anim = "idle";

            var xs = Features.Extract(v);
            double[] p = (this.testActionNet ?? this.data.Net).Probs(xs, Temperature, MinP);
            var sorted = p.OrderByDescending(x => x).ToArray();
            double doubt = sorted.Length < 2 ? 0 : 1 - (sorted[0] - sorted[1]);
            double u = this.rng.NextDouble(), acc = 0; int pick = p.Length - 1;
            for (int i = 0; i < p.Length; i++) { acc += p[i]; if (acc > u) { pick = i; break; } }
            this.decisionsToday++;
            if (doubt > DoubtEmote) { this.doubtfulToday++; this.Say("pensativo", 60); this.pauseTicks = (int)(doubt * 60); this.SetPose("think", this.pauseTicks); }
            this.Monitor.Log($"[{(leisure ? "LAZER" : "DECIDE")}] {Name(v.Cands[pick].Act)} {v.Cands[pick].Tile} entre {v.Cands.Count} (p={p[pick]:F2}, dúvida={doubt:F2}, água={this.water}, bolsa={this.BagItems()}/{this.BagMax}).", LogLevel.Trace);
            this.Begin(v.Cands[pick], loc, scripted: false);
        }

        /// <summary>
        /// Leisure (user decisions 2026-12-04 and 2026-12-10): once the chores are done, the weeds, twigs and small stones
        /// nearby, inside or outside its area. Since 2026-12-10 they are candidates of the net, next to storing, so it weighs
        /// picking up one more against going to the chest; a full bag offers none.
        /// </summary>
        /// <summary>
        /// Leisure starts the day after the first day you showed it a work activity (concept, fourth review, 2026-12-14):
        /// before that the golem was born blank and only follows, watches and rests.
        /// </summary>
        private bool LeisureAllowed => this.data.FirstWorkDemoDay > 0 && SDate.Now().DaysSinceStart > this.data.FirstWorkDemoDay;

        private List<Cand> LeisureTargets(GameLocation loc, Dictionary<Vector2, string> deb)
        {
            if (this.BagItems() >= this.BagMax || deb.Count == 0) return new List<Cand>();
            return deb.Keys.Select(k => new Point((int)k.X, (int)k.Y))
                .Where(t => Manhattan(t, this.Tile) <= LeisureRadius && !this.OnWalkCooldown(Act.Clear, t) && this.Locked(new Cand(Act.Clear, t, false, false), loc) == null)
                .OrderBy(t => Manhattan(t, this.Tile)).Take(8)
                .Select(t => new Cand(Act.Clear, t, false, false)).ToList();
        }

        /// <summary>Travado: there is work, but a resolvable problem hides it (no water reachable, no chest with a full bag).</summary>
        private bool StuckCheck(GameLocation loc, Dictionary<Vector2, Soil> world, bool dryTiles)
        {
            string reason = null;
            if (dryTiles && this.water == 0 && (!this.Has(Act.Refill) || NearestWaterTile(loc, this.Tile) == null) && !this.PathToWater(loc, dryRun: true))
                reason = "sem água";
            bool ripe = this.Has(Act.Harvest) && world.Any(kv => kv.Value.Ready && this.InWork(new Point((int)kv.Key.X, (int)kv.Key.Y)));
            if (reason == null && this.BagItems() >= this.BagMax && ripe && !this.Chests(loc).Any())
                reason = "sem baú";
            // there are chests, but it could not reach any of them lately: hands and bag full, nowhere to put it
            if (reason == null && this.BagItems() >= this.BagMax && ripe && this.Chests(loc).All(x => this.OnWalkCooldown(Act.Store, x.Tile)))
                reason = "bolsa cheia";
            if (reason == null) return false;
            if (this.stuckReason != reason) this.Monitor.Log($"[TRAVADO] {reason}: quer trabalhar e não pode.", LogLevel.Info);
            this.stuckReason = reason;
            this.anim = "stuck";
            if (this.bubbleTicks == 0) this.Say(reason switch { "sem água" => "sem-agua", "bolsa cheia" => "bolsa-cheia", _ => "sem-bau" }, 120);
            return true;
        }

        private void Begin(Cand c, GameLocation loc, bool scripted)
        {
            this.waterStand = null; this.waterTry = 0; this.waterAim = false; this.waterStandFor = new Point(-1, -1);
            this.pending = c; this.pendingScripted = scripted;
            if (this.Cobre)
            {
                // copper: the bucket (quick spec "Água por tier"). Watering fetches it (from home or from where it set it
                // down); anything that needs the hands sets it down first, so the water is never lost.
                bool bucketWork = c.Act is Act.Water or Act.Refill;
                if (bucketWork && this.bucketAt != BucketAt.Carried)
                {
                    this.StartErrand("getbucket", this.bucketAt == BucketAt.Ground ? this.bucketTile : this.Tile);
                    return;
                }
                if (!bucketWork && this.bucketAt == BucketAt.Carried)
                {
                    this.StartErrand("dropbucket", this.Tile);
                    return;
                }
                // planting with no seed in the bag: take some from a chest first (only seeds it saw you plant, rule B5)
                if (c.Act == Act.Plant && this.SeedToPlant(loc, out _) is string seed && this.SeedsInBag(seed) == 0)
                {
                    var ch = this.SeedChest(loc, seed);
                    if (ch.Chest == null) { this.pending = null; this.pendingScripted = false; return; }
                    this.StartErrand("seeds", ch.Tile);
                    return;
                }
            }
            // the stone golem carries water in cupped hands: anything else that needs the hands spills it first
            else if (c.Act is Act.Harvest or Act.Clear or Act.Store && this.water > 0) { this.StartSpill($"vai {Name(c.Act)}"); return; }
            if (c.Act == Act.Refill)
            {
                if (this.PathToWater(loc, dryRun: false)) this.refilling = true; else this.pending = null;
                return;
            }
            // watering with empty hands before refill is learned: fetch water first (scripted)
            if (c.Act == Act.Water && this.water == 0)
            {
                if (this.PathToWater(loc, dryRun: false)) this.refilling = true;
                else { this.pending = null; this.StuckCheck(loc, ReadSoil(loc), true); }
                return;
            }
            this.FaceTowards(c.Tile);
            if (Manhattan(this.Tile, c.Tile) > 1 || !this.Passable(loc, this.Tile)) this.PathTo(c.Tile, 1);
        }

        /// <summary>Finds the nearest reachable tile next to water. The step network handles movement.</summary>
        private bool PathToWater(GameLocation loc, bool dryRun)
        {
            Point start = this.Tile;
            var visited = new HashSet<Point> { start };
            var q = new Queue<Point>(); q.Enqueue(start); int nodes = 0;
            while (q.Count > 0 && nodes++ < 8000)
            {
                Point cur = q.Dequeue();
                foreach (Point d in Dirs)
                {
                    var w = new Point(cur.X + d.X, cur.Y + d.Y);
                    if (!loc.CanRefillWateringCanOnTile(w.X, w.Y)) continue;
                    if (dryRun) return true;
                    this.refillWater = w;
                    this.PathTo(cur, 0);
                    return true;
                }
                foreach (Point d in Dirs)
                {
                    var n = new Point(cur.X + d.X, cur.Y + d.Y);
                    if (this.Passable(loc, n) && visited.Add(n)) q.Enqueue(n);
                }
            }
            return false;
        }

        private void StartSpill(string why)
        {
            this.spilling = true;
            this.anim = "water"; this.animTick = 0;   // the "empty the hands" pour, onto its own tile
            this.actTicksLeft = ActFrames * FrameTicks;
            Game1.getLocationFromName(this.golemLoc)?.playSound("wateringCan", new Vector2(this.Tile.X, this.Tile.Y));
            this.Monitor.Log($"[ÁGUA] derrubou a água ({this.water}) porque {why}.", LogLevel.Trace);
        }

        private void FinishSpill() { this.spilling = false; this.water = 0; this.anim = "idle"; }

        private void StartRefill()
        {
            this.FaceTowards(this.refillWater);
            this.anim = "refill"; this.animTick = 0;
            this.actTicksLeft = ActFrames * FrameTicks;
            // the game's sounds (user request 2026-12-04): "slosh" is the watering can refilling
            Game1.getLocationFromName(this.golemLoc)?.playSound("slosh", new Vector2(this.refillWater.X, this.refillWater.Y));
        }

        private void FinishRefill()
        {
            this.refilling = false; this.water = this.WaterMax; this.anim = "idle";
            if (this.pending?.Act == Act.Refill) this.pending = null;   // a learned refill ends here; a scripted one goes on to water
        }

        private void StartAct()
        {
            GameLocation loc = Game1.getLocationFromName(this.golemLoc);
            if (this.pending.Act == Act.Water && !this.TryGetWaterTarget(loc, this.pending.Tile, out _))
            {
                this.pending = null;
                this.pendingScripted = false;
                return;
            }
            // the lock again on arrival: a chest stamped while it walked there is left alone
            if (this.Locked(this.pending, loc) is string why)
            {
                this.Monitor.Log($"[TRAVA] chegou para {Name(this.pending.Act)} em {this.pending.Tile}, mas está travado ({why}).", LogLevel.Info);
                if (why == "carimbo") this.Say("nao-mexa", 90);
                this.pending = null;
                this.pendingScripted = false;
                return;
            }
            if (this.pending.Act == Act.Plant && (this.SeedToPlant(loc, out _) is not string seed || this.SeedsInBag(seed) == 0))
            {
                this.pending = null;
                this.pendingScripted = false;
                return;
            }
            this.FaceTowards(this.pending.Tile);
            this.anim = this.pending.Act switch
            {
                Act.Water => this.Cobre || this.water <= 1 ? "water" : "waterpartial",
                Act.Till when this.frames.ContainsKey($"till/{this.facing}") || this.frames.ContainsKey("till/east") => "till",   // Cavando
                Act.Plant when this.frames.ContainsKey($"plant/{this.facing}") || this.frames.ContainsKey("plant/east") => "plant",   // Plantando
                _ => "dig",   // harvest, clear, store and forage use the hands
            };
            this.animTick = 0;
            this.actTicksLeft = this.Cobre ? this.AnimTicks(this.anim) : ActFrames * FrameTicks;
            var at = new Vector2(this.pending.Tile.X, this.pending.Tile.Y);
            if (this.pending.Act == Act.Water) loc?.playSound("wateringCan", at);      // the watering can's pour
            else if (this.pending.Act == Act.Store) loc?.playSound("openChest", at);   // the chest opening
            else if (this.pending.Act == Act.Till) loc?.playSound("hoeHit", at);       // the hoe on dirt
        }

        private bool TryGetWaterTarget(GameLocation loc, Point tile, out HoeDirt dirt)
        {
            dirt = null;
            if (loc == null || this.water <= 0 || !this.InWork(tile)
                || !loc.terrainFeatures.TryGetValue(new Vector2(tile.X, tile.Y), out TerrainFeature feature)
                || feature is not HoeDirt soil || soil.isWatered())
                return false;
            dirt = soil;
            return true;
        }

        private void Finish()
        {
            Cand c = this.pending; this.pending = null; this.pendingScripted = false; this.anim = "idle";
            GameLocation loc = Game1.getLocationFromName(this.golemLoc);
            if (loc == null || c == null) return;
            var v = new Vector2(c.Tile.X, c.Tile.Y);
            switch (c.Act)
            {
                case Act.Water:
                {
                    // one pour wets the row in front of it, as long as its can reaches (Tool.tilesAffected: copper 3, stone 1)
                    int pourFrom = Manhattan(this.Tile, c.Tile);
                    var row = this.PourRow(c.Tile);
                    if (!row.Contains(c.Tile))
                    {
                        if (pourFrom == 0)
                        {
                            // standing on the tile itself (log 2026-12-12: the stone golem "tried from 0 tiles" and failed 25
                            // times, throwing the water away): the water falls at its feet, on the tile
                            row = new List<Point> { c.Tile };
                        }
                        else if (this.waterTry > 0)
                        {
                            // a copper try from too far: the water falls on the ground, short of the tile
                            this.water--;
                            this.NoteReachTry(pourFrom, worked: false);
                            this.waterStand = null; this.waterTry = 0;
                            break;
                        }
                        else
                        {
                            // not a try, it just stopped in the wrong place: no water thrown away, no lesson; it walks up again
                            this.Monitor.Log($"[REGA] parou a {pourFrom} casas de {c.Tile}, fora do alcance; chega mais perto.", LogLevel.Trace);
                            this.waterStand = null; this.waterTry = 0;
                            return;
                        }
                    }
                    if (!this.TryGetWaterTarget(loc, c.Tile, out _)) { this.waterStand = null; this.waterTry = 0; return; }
                    var wet = new List<Point>();
                    foreach (Point t in row)
                        if (this.TryGetWaterTarget(loc, t, out HoeDirt d)) { d.state.Value = HoeDirt.watered; wet.Add(t); }
                    this.water--;
                    this.NoticeReach(wet.Select(t => Manhattan(this.Tile, t)), "sua água");
                    if (this.waterTry > 0) this.NoteReachTry(pourFrom, worked: true);
                    else this.NoteAim(wet.Count);
                    this.waterStand = null; this.waterTry = 0; this.waterAim = false;
                    this.golemPrev = this.golemLast; this.golemLast = c.Tile;
                    break;
                }
                case Act.Till:
                {
                    // copper: a row of 3 like the copper hoe; the other two only where rule B3 allows
                    var allowed = this.TillTiles(loc, ReadSoil(loc));
                    int made = 0;
                    foreach (Point t in this.RowAhead(c.Tile))
                    {
                        // a field you approved (iron's idea) is tilled whole, seed or not, and does not count against the daily limit
                        bool approved = this.data.PlotTodo.Contains($"{t.X},{t.Y}");
                        if (!approved && this.tillsToday >= this.config.TillPerDay) continue;
                        if ((t != c.Tile && !allowed.Contains(t) && !approved) || !this.Tillable(loc, t) || this.Locked(new Cand(Act.Till, t, false, false), loc) != null) continue;
                        if (loc.makeHoeDirt(new Vector2(t.X, t.Y)))
                        {
                            made++; this.RememberField(loc, t);
                            if (approved) this.data.PlotTodo.Remove($"{t.X},{t.Y}"); else this.tillsToday++;
                        }
                    }
                    if (made > 0) this.Monitor.Log($"[ARAR] arou {made} tile(s) a partir de {c.Tile} (hoje: {this.tillsToday}/{this.config.TillPerDay}).", LogLevel.Trace);
                    this.golemPrev = this.golemLast; this.golemLast = c.Tile;
                    break;
                }
                case Act.Plant:
                {
                    if (this.SeedToPlant(loc, out _) is not string seed || this.SeedsInBag(seed) == 0) return;
                    if (!loc.terrainFeatures.TryGetValue(v, out TerrainFeature pf) || pf is not HoeDirt pd || pd.crop != null) return;
                    if (!pd.plant(seed, Game1.player, false)) return;
                    this.TakeFromBag(seed, 1);
                    loc.playSound("dirtyHit", v);
                    this.Monitor.Log($"[PLANTAR] plantou {seed} em {c.Tile}; sobraram {this.SeedsInBag(seed)} na bolsa.", LogLevel.Trace);
                    this.golemPrev = this.golemLast; this.golemLast = c.Tile;
                    break;
                }
                case Act.Forage:
                {
                    if (!loc.objects.TryGetValue(v, out SObject fo) || !fo.IsSpawnedObject || !fo.isForage()) return;
                    loc.objects.Remove(v);
                    loc.playSound("pickUpItem", v);
                    this.AddToBag(ItemRegistry.Create(fo.QualifiedItemId, fo.Stack, fo.Quality));
                    break;
                }
                case Act.Harvest:
                    if (!loc.terrainFeatures.TryGetValue(v, out TerrainFeature tf) || tf is not HoeDirt dirt
                        || dirt.crop == null || !dirt.readyForHarvest()) return;
                    this.hands ??= new GolemHands();
                    this.hands.currentLocation = loc; this.hands.Position = v * 64f; this.hands.Got.Clear();
                    if (dirt.crop.harvest(c.Tile.X, c.Tile.Y, dirt, this.hands, false)) dirt.destroyCrop(false);
                    foreach (Item i in this.hands.Got) this.AddToBag(i);
                    this.golemPrev = this.golemLast; this.golemLast = c.Tile;
                    break;
                case Act.Clear:
                    if (!this.ClearDebris(loc, v)) return;
                    break;
                case Act.Store:
                    Chest ch = this.Chests(loc).Where(x => x.Tile == c.Tile).Select(x => x.Chest).FirstOrDefault();
                    if (ch == null) return;
                    int before = this.bag.Count;
                    this.LookInChest(loc, c.Tile, ch);
                    int kept = this.PutInChest(ch, loc, c.Tile);
                    this.Monitor.Log($"[GUARDAR] guardou {before - this.bag.Count} pilhas no baú em {c.Tile}" +
                        (kept > 0 ? $"; ficou com {kept} que vão em outro baú (aprendeu com você)." : "."), LogLevel.Info);
                    break;
            }
        }

        private void AddToBag(Item item)
        {
            foreach (Item b in this.bag)
                if (b.canStackWith(item))
                {
                    int left = b.addToStack(item);
                    if (left <= 0) return;
                    item.Stack = left;
                }
            this.bag.Add(item);   // may go over the cap by one stack in a multi-item harvest; the next decision stores
        }

        private void TakeFromBag(string id, int n)
        {
            for (int i = this.bag.Count - 1; i >= 0 && n > 0; i--)
            {
                if (this.bag[i].ItemId != id) continue;
                int k = Math.Min(n, this.bag[i].Stack);
                n -= k;
                if (this.bag[i].Stack - k <= 0) this.bag.RemoveAt(i); else this.bag[i].Stack -= k;
            }
        }

        /// <summary>The target tile and, for the copper tier, the next tiles in the same line away from the golem (row of 3).</summary>
        /// <summary>The tiles one pour from where it stands reaches: the row in front of it, toward the target, as long as its can.</summary>
        private List<Point> PourRow(Point target)
        {
            int dx = Math.Sign(target.X - this.Tile.X), dy = Math.Sign(target.Y - this.Tile.Y);
            if (dx != 0 && dy != 0) { if (Math.Abs(target.X - this.Tile.X) >= Math.Abs(target.Y - this.Tile.Y)) dy = 0; else dx = 0; }
            var row = new List<Point>();
            if (dx == 0 && dy == 0) return row;
            for (int k = 1; k <= this.Reach; k++) row.Add(new Point(this.Tile.X + dx * k, this.Tile.Y + dy * k));
            return row;
        }

        /// <summary>
        /// Watering from afar is discovered (user decision 2026-12-10, "e se eu regar daqui, dá certo?"): it notices the water
        /// reaching farther than it knows, from its own pours or from yours. After ReachIdeaAfter sightings of a distance it
        /// gets the idea of trying it.
        /// </summary>
        private void NoticeReach(IEnumerable<int> distances, string whose)
        {
            foreach (int d in distances.Where(d => d > this.data.ReachKnown && d <= ReachMaxIdea).Distinct())
            {
                int n = this.data.ReachSeen.GetValueOrDefault(d) + 1;
                this.data.ReachSeen[d] = n;
                this.Monitor.Log($"[ALCANCE] {this.GolemName} notou: {whose} chegou a {d} casas de distância (já viu {n} vez(es)).", LogLevel.Trace);
                if (n == ReachIdeaAfter && this.Cobre)
                {
                    this.Monitor.Log($"[ALCANCE] {this.GolemName} teve uma ideia: \"e se eu regar de {d} casas, dá certo?\"", LogLevel.Info);
                    this.Say("curioso", 90);
                }
            }
        }

        /// <summary>The distance it is curious to try: the nearest one above what it knows that it has seen often enough.</summary>
        private int ReachIdea()
        {
            if (!this.Cobre) return 0;
            // only the next distance above what it knows: it does not skip to a farther one
            int d = this.data.ReachKnown + 1;
            if (d > ReachMaxIdea) return 0;
            int seen = this.data.ReachSeen.GetValueOrDefault(d), failed = this.data.ReachFailed.GetValueOrDefault(d);
            return seen >= ReachIdeaAfter * (1 + failed) ? d : 0;   // each failure: it wants to see it again before trying
        }

        /// <summary>
        /// Where to pour from (copper). Each stand is a tile in line with the target, up to the reach it knows, from any side;
        /// its value is the dry tiles its row would catch, times what an extra tile is worth to it (learned, starts at 0),
        /// minus the walk. Before it learns that, it just takes the nearest stand. On an idea it tries: the distance it is
        /// curious about, or the stand that catches the most dry tiles. Null: walk up next to the tile, as always.
        /// </summary>
        private Point? WaterStand(Point target)
        {
            if (this.waterStand is Point keep && this.waterStandFor == target) return keep;
            this.waterStand = null; this.waterTry = 0; this.waterAim = false; this.waterStandFor = target;
            if (!this.Cobre) return null;
            GameLocation loc = Game1.getLocationFromName(this.golemLoc);
            int idea = this.ReachIdea();
            bool trying = idea > 0 && this.rng.NextDouble() < 0.5;
            bool aimIdea = !trying && this.data.AimWeight <= 0 && this.data.AimSeen >= ReachIdeaAfter;
            this.waterAim = aimIdea && this.rng.NextDouble() < 0.5;
            float worth = this.data.AimWeight > 0 ? this.data.AimWeight : this.waterAim ? 50f : 0f;
            var cands = new List<(Point S, int D, int Wet, int Cost, double Score)>();
            foreach (Point dir in Dirs)
                for (int d = 1; d <= (trying ? idea : this.data.ReachKnown); d++)
                {
                    if (trying && d != idea) continue;
                    var st = new Point(target.X - dir.X * d, target.Y - dir.Y * d);
                    if (st != this.Tile && !this.Passable(loc, st)) continue;
                    int wet = 0;
                    for (int k = 1; k <= this.Reach; k++)
                        if (this.TryGetWaterTarget(loc, new Point(st.X + dir.X * k, st.Y + dir.Y * k), out _)) wet++;
                    int cost = Manhattan(this.Tile, st);
                    cands.Add((st, d, wet, cost, worth * wet - cost - (d == 1 ? 0 : 0.01)));
                }
            foreach (var c in cands.OrderByDescending(c => c.Score))
            {
                if (c.S != this.Tile && this.FindWalkAccess(this.Tile, c.S, 0, t => this.WalkPassable(loc, t), 200) == null) continue;
                this.waterStand = c.S; this.waterWalk = c.Cost;
                if (trying)
                {
                    this.waterTry = c.D;
                    this.Say("pensativo", 60);
                    this.Monitor.Log($"[ALCANCE] {this.GolemName} vai testar regar {target} de {c.D} casas, de {c.S}: \"e se eu regar daqui?\"", LogLevel.Info);
                }
                else if (this.waterAim)
                {
                    this.Say("pensativo", 60);
                    this.Monitor.Log($"[MIRA] {this.GolemName} testa ficar em {c.S} para a fileira pegar {c.Wet} quadrado(s) seco(s) ({c.Cost} passos).", LogLevel.Info);
                }
                else if (this.data.AimWeight > 0)
                    this.Monitor.Log($"[MIRA] fica em {c.S}: pega {c.Wet} seco(s) com {c.Cost} passos (cada quadrado a mais vale {this.data.AimWeight:F1} passos para ele).", LogLevel.Trace);
                return c.S;
            }
            this.waterAim = false;
            return null;
        }

        /// <summary>
        /// After each copper pour: how many tiles it wet. A pour that wet several by chance is noticed; after a few, the idea;
        /// then it compares its tries against its usual pours, and if trying wets clearly more, it knows, and an extra tile
        /// becomes worth about the walk of one pour (what it would cost to come back for that tile later).
        /// </summary>
        private void NoteAim(int wet)
        {
            if (!this.Cobre) return;
            this.data.AimStepsN++; this.data.AimSteps += this.waterWalk;
            float walkPerPour = this.data.AimSteps / this.data.AimStepsN;
            if (this.data.AimWeight > 0) { this.data.AimWeight = Math.Clamp(walkPerPour, 2f, 8f); return; }
            if (this.waterAim) { this.data.AimTryN++; this.data.AimTryWet += wet; }
            else if (this.data.AimSeen >= ReachIdeaAfter) { this.data.AimPlainN++; this.data.AimPlainWet += wet; }
            else if (wet >= 2)
            {
                this.data.AimSeen++;
                this.Monitor.Log($"[MIRA] {this.GolemName} notou: essa rega molhou {wet} quadrados de uma vez ({this.data.AimSeen}/{ReachIdeaAfter}).", LogLevel.Trace);
                if (this.data.AimSeen == ReachIdeaAfter)
                {
                    this.Say("curioso", 90);
                    this.Monitor.Log($"[MIRA] {this.GolemName} teve uma ideia: \"e se eu parar num lugar onde a fileira pega mais quadrados secos?\"", LogLevel.Info);
                }
                return;
            }
            if (this.data.AimTryN < 4 || this.data.AimPlainN < 3) return;
            float tryAvg = this.data.AimTryWet / this.data.AimTryN, plainAvg = this.data.AimPlainWet / this.data.AimPlainN;
            if (tryAvg >= plainAvg + 0.5f)
            {
                this.data.AimWeight = Math.Clamp(walkPerPour, 2f, 8f);
                this.Say("aprendeu", 120);
                this.Monitor.Log($"[MIRA] {this.GolemName} aprendeu a se posicionar: testando, molhou {tryAvg:F1} por rega, contra {plainAvg:F1} do jeito de antes. Agora cada quadrado a mais vale {this.data.AimWeight:F1} passos para ele.", LogLevel.Info);
            }
            else if (this.data.AimTryN >= 8)
            {
                this.Monitor.Log($"[MIRA] {this.GolemName} não viu diferença ({tryAvg:F1} contra {plainAvg:F1} por rega); deixa a ideia de lado até notar de novo.", LogLevel.Info);
                this.data.AimSeen = 0; this.data.AimTryN = 0; this.data.AimTryWet = 0; this.data.AimPlainN = 0; this.data.AimPlainWet = 0;
            }
        }

        /// <summary>The result of a try: it worked (confidence; after ReachLearnAfter it knows) or the water fell short.</summary>
        private void NoteReachTry(int d, bool worked)
        {
            if (worked)
            {
                int n = this.data.ReachWorked.GetValueOrDefault(d) + 1;
                this.data.ReachWorked[d] = n;
                if (n >= ReachLearnAfter && d > this.data.ReachKnown)
                {
                    this.data.ReachKnown = d;
                    this.Say("aprendeu", 120);
                    this.Monitor.Log($"[ALCANCE] {this.GolemName} aprendeu: rega de até {d} casas de distância, sem chegar perto.", LogLevel.Info);
                }
                else this.Monitor.Log($"[ALCANCE] regou de {d} casas e deu certo ({n}/{ReachLearnAfter}).", LogLevel.Info);
            }
            else
            {
                int n = this.data.ReachFailed.GetValueOrDefault(d) + 1;
                this.data.ReachFailed[d] = n;
                this.Say("confuso", 90);
                this.Monitor.Log($"[ALCANCE] tentou regar de {d} casas e a água caiu no chão, antes do quadrado (falhou {n} vez(es)); quer ver de novo antes de tentar.", LogLevel.Info);
            }
        }

        private IEnumerable<Point> RowAhead(Point target)
        {
            yield return target;
            int dx = Math.Sign(target.X - this.Tile.X), dy = Math.Sign(target.Y - this.Tile.Y);
            if (dx != 0 && dy != 0) dy = 0;   // diagonal: keep the main axis
            if (dx == 0 && dy == 0) yield break;
            for (int k = 1; k < this.Reach; k++) yield return new Point(target.X + dx * k, target.Y + dy * k);
        }

        // ---------------------------------------------------------------- copper errands (bucket and seeds)
        /// <summary>Something it does before the action it chose: fetch the bucket, set it down, take it home, take seeds.</summary>
        private void StartErrand(string kind, Point tile)
        {
            this.errand = kind; this.errandTile = tile; this.errandBusy = false;
            this.Monitor.Log($"[BALDE] {kind switch { "getbucket" => "vai pegar o balde", "dropbucket" => "deixa o balde no chão para usar as mãos", "homebucket" => "leva o balde para casa", _ => "vai pegar sementes no baú" }}" +
                (this.pending != null ? $" (para {Name(this.pending.Act)})" : "") + ".", LogLevel.Trace);
        }

        private void RunErrand()
        {
            GameLocation loc = Game1.getLocationFromName(this.golemLoc);
            if (loc == null) { this.errand = null; return; }
            Building house = FindHouse(Game1.getFarm());
            bool onFarm = loc is Farm && house != null;
            switch (this.errand)
            {
                case "getbucket" or "homebucket" when this.bucketAt == BucketAt.Ground:
                    if (this.Tile != this.bucketTile) { this.PathTo(this.bucketTile, 0); return; }
                    this.facing = this.bucketFacing;
                    this.PlayErrand("pickbucket");
                    return;
                case "getbucket":
                    // at home: it walks to its house and takes it (off the farm, or with no house, it just has it)
                    if (onFarm && this.Tile != HouseDoor(house)) { this.PathTo(HouseDoor(house), 0); return; }
                    this.bucketAt = BucketAt.Carried;
                    this.errand = null;
                    this.Monitor.Log($"[BALDE] pegou o balde em casa ({this.water}/{this.WaterMax} de água).", LogLevel.Trace);
                    this.ContinuePending(loc);
                    return;
                case "homebucket":
                    if (this.bucketAt == BucketAt.Home) { this.errand = null; return; }
                    if (onFarm && this.Tile != HouseDoor(house)) { this.PathTo(HouseDoor(house), 0); return; }
                    this.facing = "north";
                    this.PlayErrand("dropbucket");
                    return;
                case "dropbucket":
                    this.PlayErrand("dropbucket");
                    return;
                case "seeds":
                    if (Manhattan(this.Tile, this.errandTile) > 1) { this.PathTo(this.errandTile, 1); return; }
                    this.FaceTowards(this.errandTile);
                    loc.playSound("openChest", new Vector2(this.errandTile.X, this.errandTile.Y));
                    this.PlayErrand("dig");
                    return;
                default:
                    this.errand = null;
                    return;
            }
        }

        private void PlayErrand(string anim)
        {
            this.anim = anim; this.animTick = 0;
            this.actTicksLeft = this.AnimTicks(anim);
            this.errandBusy = true;
        }

        private void FinishErrand()
        {
            this.errandBusy = false; this.anim = "idle";
            GameLocation loc = Game1.getLocationFromName(this.golemLoc);
            switch (this.errand)
            {
                case "getbucket" when this.bucketAt == BucketAt.Ground:
                    this.bucketAt = BucketAt.Carried; this.errand = null;
                    this.Monitor.Log("[BALDE] pegou o balde do chão.", LogLevel.Trace);
                    break;
                case "homebucket" when this.bucketAt == BucketAt.Ground:
                    this.bucketAt = BucketAt.Carried;   // keeps the errand: now to the house
                    return;
                case "homebucket":
                    this.bucketAt = BucketAt.Home; this.data.BucketWater = this.water; this.errand = null;
                    this.Monitor.Log($"[BALDE] guardou o balde em casa com {this.water} de água.", LogLevel.Trace);
                    return;
                case "dropbucket":
                    this.bucketAt = BucketAt.Ground; this.bucketTile = this.Tile; this.bucketFacing = this.facing; this.bucketLoc = this.golemLoc;
                    this.errand = null;
                    break;
                case "seeds":
                    this.errand = null;
                    this.TakeSeeds(loc);
                    if (this.StoreWhileHere(loc)) return;
                    break;
                default:
                    this.errand = null;
                    break;
            }
            this.ContinuePending(loc);
        }

        /// <summary>Back to the action the errand was for: Begin runs its checks again (water, seeds, bucket).</summary>
        private void ContinuePending(GameLocation loc)
        {
            if (this.pending is Cand c && loc != null) this.Begin(c, loc, this.pendingScripted);
        }

        /// <summary>
        /// At the open chest for seeds (user decision 2026-12-10): the net chooses between putting away what it carries here,
        /// at no walk at all, and going back to planting. Only once storing is learned, with something besides seeds in the
        /// bag and a chest without the stamp. True when it chose to store.
        /// </summary>
        private bool StoreWhileHere(GameLocation loc)
        {
            if (loc == null || this.pending is not Cand plant || !this.Has(Act.Store)) return false;
            if (!this.HasLoot()) return false;
            View v = this.BuildView(loc, ReadSoil(loc), ReadDebris(loc), this.Tile, this.golemLast, this.golemPrev, this.water / (float)this.WaterMax, this.BagFrac(), forTeacher: false);
            v.Cands.RemoveAll(c => !((c.Act == Act.Store && c.Tile == this.errandTile) || (c.Act == plant.Act && c.Tile == plant.Tile)));
            this.ApplyLock(v.Cands, loc);
            if (!v.Cands.Any(c => c.Act == Act.Store) || !v.Cands.Any(c => c.Act == plant.Act)) return false;
            double[] p = (this.testActionNet ?? this.data.Net).Probs(Features.Extract(v), Temperature, MinP);
            double u = this.rng.NextDouble(), acc = 0; int pick = p.Length - 1;
            for (int i = 0; i < p.Length; i++) { acc += p[i]; if (acc > u) { pick = i; break; } }
            int si = v.Cands.FindIndex(c => c.Act == Act.Store);
            this.Monitor.Log($"[BAÚ] no baú das sementes: {(pick == si ? "guarda o que carrega aqui" : "volta a plantar")} (guardar p={p[si]:F2}, bolsa={this.BagItems()}/{this.BagMax}).", LogLevel.Trace);
            if (pick != si) return false;
            this.pending = null; this.pendingScripted = false;
            this.Begin(v.Cands[si], loc, scripted: false);
            return true;
        }

        /// <summary>Takes from the chest only the seed it saw you plant, as many as the empty tilled tiles and its bag allow.</summary>
        private void TakeSeeds(GameLocation loc)
        {
            if (loc == null || this.SeedToPlant(loc, out _) is not string seed) return;
            Chest ch = this.Chests(loc).Where(x => x.Tile == this.errandTile).Select(x => x.Chest).FirstOrDefault();
            if (ch == null) return;
            int empty = ReadSoil(loc).Count(kv => !kv.Value.HasCrop && this.InWork(new Point((int)kv.Key.X, (int)kv.Key.Y)));
            int want = Math.Max(1, Math.Min(this.BagMax - this.BagItems(), Math.Max(empty, 1) + (this.Has(Act.Till) ? this.config.TillPerDay : 0)));
            int got = 0;
            for (int i = 0; i < ch.Items.Count && got < want; i++)
            {
                Item it = ch.Items[i];
                if (it?.ItemId != seed) continue;
                int k = Math.Min(want - got, it.Stack);
                Item taken = it.getOne(); taken.Stack = k;
                it.Stack -= k;
                if (it.Stack <= 0) ch.Items[i] = null;
                this.AddToBag(taken);
                got += k;
            }
            ch.clearNulls();
            this.Monitor.Log($"[PLANTAR] pegou {got} sementes ({seed}) no baú em {this.errandTile}.", LogLevel.Info);
        }

        private int AnimTicks(string key)
        {
            string dir = SouthOnly(key) ? "south" : this.facing;
            if (!this.frames.TryGetValue($"{key}/{dir}", out var list) && !this.frames.TryGetValue($"{key}/east", out list)) return ActFrames * FrameTicks;
            return Math.Max(1, list.Count) * FrameTicks;
        }

        private static bool SouthOnly(string key) => key is "sit" or "sleepintro" or "standintro" or "standup" or "think" or "celebrate";

        /// <summary>A short animation over everything else (copper only: think, celebrate).</summary>
        private void SetPose(string key, int ticks = 0)
        {
            if (!this.frames.ContainsKey($"{key}/south")) return;
            this.pose = key;
            this.poseTicks = this.poseTotal = ticks > 0 ? ticks : this.AnimTicks(key);
        }

        /// <summary>Puts its things in the chest. With the chest's place (copper), what belongs in another chest stays with it; returns how many.</summary>
        private int PutInChest(Chest ch, GameLocation loc = null, Point? at = null)
        {
            int kept = 0;
            for (int i = this.bag.Count - 1; i >= 0; i--)
            {
                if (this.data.SeedsSeen.Contains(this.bag[i].ItemId)) continue;   // the seeds it plants stay with it (work, not loot)
                if (loc != null && at is Point here && this.BelongsElsewhere(loc, this.bag[i], here) != null) { kept++; continue; }
                Item left = ch.addItem(this.bag[i]);
                if (left == null) this.bag.RemoveAt(i); else this.bag[i] = left;
            }
            return kept;
        }

        // ---------------------------------------------------------------- movement (Spike 4)
        private bool IsWalking => this.walkGoal.HasValue || this.stepDestination.HasValue;

        private void Move()
        {
            GameLocation loc = Game1.getLocationFromName(this.golemLoc);
            if (loc == null) return;
            if (!this.stepDestination.HasValue)
            {
                if (this.anim == "walk") this.anim = "idle";
                if (this.tick < this.nextStepTick) return;
                Point? goal = this.following ? Game1.player.TilePoint : this.walkGoal;
                int stopDistance = this.following ? (this.demoGoal.HasValue ? 1 : FollowStop) : 0;   // showing it the way: it comes right next to you
                Point at = this.Tile;
                if (goal is not Point target) return;
                Point aim = target;

                int distance = Manhattan(at, target);
                if (distance <= stopDistance)
                {
                    this.walkGoal = null;
                    if (this.feelTripOn) this.KeepFeltTrail();
                    return;
                }
                if (!this.following)
                {
                    bool firstVisit = this.tripVisited.Add(at);
                    Point aimTrail = this.TrailAim(loc, at, target);
                    if (aimTrail != target) aim = aimTrail;
                    else if (this.feelSteps > 0) aim = this.FeelAim(loc, at, target);
                    if (distance < this.bestWalkDistance) this.repeatedSteps = 0;
                    else if (!firstVisit) this.repeatedSteps++;
                    this.bestWalkDistance = Math.Min(distance, this.bestWalkDistance);
                    if (this.repeatedSteps >= 16 || this.walkBudget-- <= 0)
                    {
                        if (this.helpTries < this.config.ExtraTriesBeforeHelp + (this.Cobre ? 1 : 0) && this.TryAgain(loc, at, target)) return;
                        if (this.activeTrail != null) this.activeTrail.Fails++;
                        if (this.config.AskForHelp && !this.goingHome) this.AskForHelp(target);
                        else this.AbandonWalk("confuso");
                        return;
                    }
                }

                Point next = this.stepPolicy.Choose(at, aim, aim == target ? stopDistance : 0,
                    tile => this.ReadWalkTile(loc, tile), this.following ? this.teacherHeading : -1);
                if (this.feelSteps > 0 && this.feelTouching && next != at) this.feelHand = ClockwiseTowards(at, next);
                if (next == at)
                {
                    this.nextStepTick = this.tick + 12;
                    return;
                }
                this.stepOrigin = at;
                this.stepDestination = next;
                if (this.feelTripOn) this.feelTrip.Add(next);
            }

            Point destination = this.stepDestination.Value;
            if (this.gateWait > 0) { this.gateWait--; return; }
            // a closed gate ahead: stop in front of it, open it (the game's own sound), wait a moment, then go through
            if (GateAt(loc, destination) is Fence gate && gate.gatePosition.Value != Fence.gateOpenedPosition)
            {
                Point origin = this.stepOrigin.Value;
                this.pixel = new Vector2(origin.X * 64, origin.Y * 64);
                this.FaceTowards(destination);
                this.anim = "idle";
                gate.toggleGate(true, false, Game1.player);
                if (gate.gatePosition.Value != Fence.gateOpenedPosition)
                {
                    // a gate that will not open (broken): give up this way for now
                    this.stepOrigin = this.stepDestination = null;
                    this.AbandonWalk("sem-caminho");
                    return;
                }
                if (this.openedGate is Point earlier && earlier != destination) this.CloseGateBehind(force: true);
                this.openedGate = destination;
                this.openedGateLoc = loc.NameOrUniqueName;
                this.gateWait = 20;
                this.Monitor.Log($"[PORTÃO] abriu o portão em {destination}.", LogLevel.Trace);
                return;
            }
            // debris in the way (2026-12-10): the step net chose to go through it, so it stops, clears it and goes on
            if (this.clearWait > 0)
            {
                if (--this.clearWait == 0)
                {
                    if (this.ClearDebris(loc, new Vector2(destination.X, destination.Y)))
                        this.Monitor.Log($"[CAMINHO] tirou o que estava no caminho em {destination} e seguiu.", LogLevel.Trace);
                    this.anim = "idle";
                }
                return;
            }
            if (this.CanClearOnWay(loc, destination))
            {
                Point origin = this.stepOrigin.Value;
                this.pixel = new Vector2(origin.X * 64, origin.Y * 64);
                this.FaceTowards(destination);
                this.anim = "dig"; this.animTick = 0;
                this.clearWait = this.AnimTicks("dig");
                return;
            }
            if (!this.Passable(loc, destination))
            {
                Point origin = this.stepOrigin.Value;
                this.pixel = new Vector2(origin.X * 64, origin.Y * 64);
                this.stepOrigin = this.stepDestination = null;
                return;
            }
            // a farmer stands in the way: wait, pushing, like the game's NPCs; after a moment walk through
            var ahead = new Rectangle(destination.X * 64 + 4, destination.Y * 64 + 4, 56, 56);
            if (loc.farmers.Any(f => f.GetBoundingBox().Intersects(ahead) && !f.GetBoundingBox().Intersects(this.GolemBox))
                && !this.golemIntoPlayer.Pushing(this.tick))
            {
                this.FaceTowards(destination);
                this.anim = "idle";
                return;
            }
            var pixelTarget = new Vector2(destination.X * 64, destination.Y * 64);
            Vector2 delta = pixelTarget - this.pixel;
            float dist = delta.Length();
            if (Math.Abs(delta.X) > Math.Abs(delta.Y)) this.facing = delta.X > 0 ? "east" : "west";
            else if (dist > 0) this.facing = delta.Y > 0 ? "south" : "north";
            this.anim = "walk";
            if (dist <= Speed)
            {
                this.pixel = pixelTarget;
                this.stepOrigin = this.stepDestination = null;
                if (this.walkGoal == destination)
                {
                    this.walkGoal = null;
                    if (this.feelTripOn) this.KeepFeltTrail();
                }
                if (!loc.farmers.Any(f => f.GetBoundingBox().Intersects(this.GolemBox))) this.golemIntoPlayer.Apart();
            }
            else this.pixel += delta / dist * Speed;
        }

        /// <summary>The ground the golem's body takes up (about one tile, like an NPC's).</summary>
        private Rectangle GolemBox => new((int)this.pixel.X + 4, (int)this.pixel.Y + 4, 56, 56);

        /// <summary>
        /// The golem takes up space: walking into it stops the local player, who slides along it like along any
        /// obstacle. Pushing on it for about a second lets the player through (the game's rule for animals and pets).
        /// Done by undoing the player's step after the game's own update, so no Harmony patch is needed.
        /// </summary>
        private void BlockPlayer()
        {
            Farmer p = Game1.player;
            string here = p.currentLocation?.NameOrUniqueName;
            bool same = this.exists && !this.inside && here == this.golemLoc && here == this.lastPlayerLoc;
            Vector2 before = this.lastPlayerPos, now = p.Position;
            this.lastPlayerPos = now;
            this.lastPlayerLoc = here;
            if (!same || p.ignoreCollisions || Game1.eventUp) { this.playerIntoGolem.Apart(); return; }
            Rectangle box = this.GolemBox;
            Rectangle At(Vector2 pos)
            {
                Vector2 real = p.Position;
                p.Position = pos;
                Rectangle r = p.GetBoundingBox();
                p.Position = real;
                return r;
            }
            if (!p.GetBoundingBox().Intersects(box)) { this.playerIntoGolem.Apart(); return; }
            // already touching last tick: the golem walked into the player, or the player is passing through
            if (At(before).Intersects(box)) return;
            if (this.playerIntoGolem.Pushing(Game1.ticks)) return;
            // blocked: keep the part of the step that does not run into the golem
            var onlyX = new Vector2(now.X, before.Y);
            var onlyY = new Vector2(before.X, now.Y);
            Vector2 fix = !At(onlyX).Intersects(box) ? onlyX : !At(onlyY).Intersects(box) ? onlyY : before;
            p.Position = fix;
            this.lastPlayerPos = fix;
        }

        private static Fence GateAt(GameLocation loc, Point t) =>
            loc != null && loc.objects.TryGetValue(new Vector2(t.X, t.Y), out SObject o) && o is Fence f && f.isGate.Value ? f : null;

        /// <summary>
        /// Closes the gate it opened once it is through (one tile past it, or standing still off it) and nobody stands in
        /// the gateway. A gate it found open is left open. <paramref name="force"/>: close now (it left the map, went home).
        /// </summary>
        private void CloseGateBehind(bool force = false)
        {
            if (this.openedGate is not Point g) return;
            GameLocation loc = Game1.getLocationFromName(this.openedGateLoc);
            bool away = force || loc == null || this.golemLoc != this.openedGateLoc || this.inside
                || Manhattan(this.Tile, g) >= 2 || (this.Tile != g && this.stepDestination != g && this.stepOrigin != g);
            if (!away) return;
            if (loc != null && loc.farmers.Any(f => f.TilePoint == g)) return;   // someone is in the gateway: wait
            if (GateAt(loc, g) is Fence gate && gate.gatePosition.Value == Fence.gateOpenedPosition)
            {
                gate.toggleGate(false, false, Game1.player);
                this.Monitor.Log($"[PORTÃO] fechou o portão em {g} depois de passar.", LogLevel.Trace);
            }
            this.openedGate = null;
            this.openedGateLoc = null;
        }

        private Tl ReadWalkTile(GameLocation loc, Point tile)
        {
            if (this.CanClearOnWay(loc, tile)) return Tl.Debris;
            if (!this.Passable(loc, tile)) return BlockKind(loc, tile);
            if (loc.terrainFeatures.TryGetValue(new Vector2(tile.X, tile.Y), out TerrainFeature feature))
            {
                if (feature is Flooring) return Tl.Path;
                if (feature is HoeDirt) return Tl.Crop;
            }
            return Tl.Grass;
        }

        /// <summary>
        /// What blocks a tile (2026-12-10: it tells apart what is around it). Fence: built by you, never touched (rule B1).
        /// Hard: trees, stumps, boulders and ore, not for its hands in this tier. Water. Block: anything else.
        /// </summary>
        private static Tl BlockKind(GameLocation loc, Point t)
        {
            var v = new Vector2(t.X, t.Y);
            if (loc == null || !loc.isTileOnMap(v)) return Tl.Block;
            if (loc.isWaterTile(t.X, t.Y)) return Tl.Water;
            if (loc.objects.TryGetValue(v, out SObject o))
            {
                if (o is Fence) return Tl.Fence;
                if (o.IsBreakableStone() || o.IsTwig() || o.IsWeeds()) return Tl.Hard;   // debris it cannot take right now
            }
            if (loc.terrainFeatures.TryGetValue(v, out TerrainFeature tf) && tf is Tree or FruitTree) return Tl.Hard;
            if (loc.resourceClumps.Any(r => r.occupiesTile(t.X, t.Y))) return Tl.Hard;
            return Tl.Block;
        }

        /// <summary>
        /// Debris it may clear when it stands in its way: what its hands clear in this tier (weeds, twigs, small stones), not
        /// stamped, and only with room in the bag for what comes out (weeds give nothing). The stone golem with water in its
        /// hands does not: clearing would spill it.
        /// </summary>
        private bool CanClearOnWay(GameLocation loc, Point t)
        {
            var v = new Vector2(t.X, t.Y);
            if (loc == null || !loc.objects.TryGetValue(v, out SObject o) || DebrisKind(o) is not string kind) return false;
            if (!this.Cobre && this.water > 0) return false;
            if (kind != "weeds" && this.BagItems() >= this.BagMax) return false;
            return this.Locked(new Cand(Act.Clear, t, false, false), loc) == null;
        }

        /// <summary>Walkable for planning a walk: free now, or free once it clears what it may clear.</summary>
        private bool WalkPassable(GameLocation loc, Point t) => this.Passable(loc, t) || this.CanClearOnWay(loc, t);

        /// <summary>Clears a weed, twig or small stone: the game's sound, and a twig gives wood and a stone gives stone.</summary>
        private bool ClearDebris(GameLocation loc, Vector2 v)
        {
            if (!loc.objects.TryGetValue(v, out SObject o) || DebrisKind(o) is not string kind) return false;
            loc.objects.Remove(v);
            // the game's own breaking sounds, at the tile (user request 2026-12-04)
            loc.playSound(kind switch { "weeds" => "cut", "twig" => "axchop", _ => "hammer" }, v);
            // what the golem picks up (user decisions 2026-12-04): a twig gives wood and a stone gives stone,
            // into the bag and later a chest; weeds give nothing
            if (kind == "twig") this.AddToBag(ItemRegistry.Create("(O)388"));
            else if (kind == "stone") this.AddToBag(ItemRegistry.Create("(O)390"));
            return true;
        }

        private void FaceTowards(Point t)
        {
            int dx = t.X - this.Tile.X, dy = t.Y - this.Tile.Y;
            if (dx == 0 && dy == 0) return;
            this.facing = Math.Abs(dx) > Math.Abs(dy) ? (dx > 0 ? "east" : "west") : (dy > 0 ? "south" : "north");
        }

        private void PathTo(Point goal, int stopDistance)
        {
            GameLocation loc = Game1.getLocationFromName(this.golemLoc);
            var access = this.FindWalkAccess(this.Tile, goal, stopDistance, tile => this.WalkPassable(loc, tile));
            if (access is not { } reachable)
            {
                this.AbandonWalk("sem-caminho");
                return;
            }
            this.walkGoal = reachable.Tile;
            this.bestWalkDistance = Manhattan(this.Tile, reachable.Tile);
            this.walkBudget = reachable.Cost * 3 + 16;
            this.trailFor = null; this.activeTrail = null;
            this.helpTries = 0;
            this.feelSteps = 0;
            this.feelTripOn = false;
            this.repeatedSteps = 0;
            this.tripVisited.Clear();
        }

        // Feasibility and budget only. The network is never given the visited
        // tiles, parent links, or the direction of the shortest route.
        private (Point Tile, int Cost)? FindWalkAccess(Point from, Point goal, int stopDistance, Func<Point, bool> passable, int maxCost = int.MaxValue)
        {
            var access = Dirs.Select(d => goal + d).Append(goal)
                .Where(tile => Manhattan(tile, goal) <= stopDistance && passable(tile)).ToHashSet();
            if (access.Count == 0) return null;

            var visited = new HashSet<Point> { from };
            var queue = new Queue<(Point Tile, int Cost)>();
            queue.Enqueue((from, 0));
            for (int nodes = 0; nodes < 8000 && queue.TryDequeue(out var current); nodes++)
            {
                if (access.Contains(current.Tile)) return current;
                if (current.Cost >= maxCost) continue;
                foreach (Point d in Dirs)
                {
                    Point next = current.Tile + d;
                    if (visited.Add(next) && passable(next))
                        queue.Enqueue((next, current.Cost + 1));
                }
            }
            return null;
        }

        private bool OnWalkCooldown(Act action, Point tile)
        {
            if (!this.unreachableUntil.TryGetValue((action, tile), out long until)) return false;
            if (this.tick < until) return true;
            this.unreachableUntil.Remove((action, tile));
            return false;
        }

        /// <summary>Gives up the target for now. <paramref name="balloon"/>: "sem-caminho" (no way there) or "confuso" (got lost on the way).</summary>
        private void AbandonWalk(string balloon)
        {
            this.SayQuiet(balloon, 90, 240);
            if (this.pending is Cand failed)
            {
                if (this.unreachableUntil.Count >= 256) this.unreachableUntil.Clear();
                this.unreachableUntil[(failed.Act, failed.Tile)] = this.tick + 600;
            }
            this.walkGoal = null;
            this.pending = null;
            this.pendingScripted = false;
            this.refilling = false;
            // the bucket it cannot reach stays put for now; it goes home with the golem at the end of the day (prototype)
            if (this.errand is "getbucket" or "homebucket" && this.bucketAt == BucketAt.Ground) { this.bucketAt = BucketAt.Home; this.Monitor.Log("[BALDE] não alcança o balde; fica para depois.", LogLevel.Debug); }
            else if (this.errand == "homebucket") this.bucketAt = BucketAt.Home;
            this.errand = null; this.errandBusy = false;   // an errand that cannot be reached is dropped with its action
            this.nextStepTick = this.tick + 90;
            this.Monitor.Log("[PASSO] O golem deixou o alvo de lado por enquanto.", LogLevel.Debug);
        }

        /// <summary>Felt lost, but tries again before asking for help: from where it is, with a fresh budget and forgetting where it went.
        /// Only the aim and the budget change; the net still picks every step.</summary>
        private bool TryAgain(GameLocation loc, Point at, Point target)
        {
            this.helpTries++;
            if (this.FindWalkAccess(at, target, 0, tile => this.WalkPassable(loc, tile)) is not { } reachable) return false;
            if (this.activeTrail != null) { this.activeTrail.Fails++; this.activeTrail = null; this.trailFor = null; }
            this.repeatedSteps = 0;
            this.tripVisited.Clear();
            this.bestWalkDistance = Manhattan(at, target);
            // a short try (user 2026-12-08: "um pouquinho, não muito"): the steps along the fence plus the way from there
            int feel = this.Cobre ? this.config.CopperFeelSteps : this.config.FeelSteps;
            this.walkBudget = reachable.Cost + feel;
            // this time it puts a hand on the fence and walks along it (2026-12-08: lost 2 tiles from the place, the gate one
            // tile down; simulator essay 4: "feel, then ask" solved it). Only the aim changes; the net still picks each step.
            this.feelSteps = feel; this.feelTouching = false;
            // copper: what it finds by feeling is kept as a trail (quick spec, walking table); the stone golem forgets it
            this.feelTripOn = this.Cobre; this.feelTrip.Clear(); this.feelTrip.Add(at);
            this.feelHand = ClockwiseTowards(at, target); this.feelStartDistance = Manhattan(at, target);
            this.SayQuiet("confuso", 90, 240);
            this.nextStepTick = this.tick + 30;
            this.Monitor.Log($"[PASSO] {this.GolemName} se sentiu perdido em {at}; tenta de novo ({this.helpTries}/{this.config.ExtraTriesBeforeHelp + (this.Cobre ? 1 : 0)}) antes de pedir ajuda.", LogLevel.Info);
            return true;
        }

        /// <summary>Where it aims while feeling the fence: straight at the place until it touches a fence, then the next tile with
        /// its right hand on the fence; it lets go once it is closer than when it started and the way to the place is free.</summary>
        private Point FeelAim(GameLocation loc, Point at, Point target)
        {
            this.feelSteps--;
            bool Free(Point t) => this.WalkPassable(loc, t);
            if (this.feelTouching && Manhattan(at, target) < this.feelStartDistance && Free(at + Clockwise[ClockwiseTowards(at, target)]))
            { this.feelSteps = 0; return target; }
            if (!this.feelTouching)
            {
                if (Free(at + Clockwise[this.feelHand])) return at + Clockwise[this.feelHand];
                this.feelTouching = true;
                for (int i = 0; i < 4 && !Free(at + Clockwise[this.feelHand]); i++) this.feelHand = (this.feelHand + 3) % 4;
                return at + Clockwise[this.feelHand];
            }
            for (int k = 1; k >= -2; k--)   // right hand on the fence: right, ahead, left, back
            {
                Point c = at + Clockwise[((this.feelHand + k) % 4 + 4) % 4];
                if (Free(c)) return c;
            }
            return target;
        }

        private static int ClockwiseTowards(Point from, Point to)
        {
            int dx = to.X - from.X, dy = to.Y - from.Y;
            if (Math.Abs(dx) >= Math.Abs(dy)) return dx >= 0 ? 1 : 3;
            return dy >= 0 ? 2 : 0;
        }

        /// <summary>Where it wants to go, while it waits for help or follows you there: a mark on the place, or an arrow at the screen edge.</summary>
        private void DrawGoalMarker(SpriteBatch b)
        {
            if (!this.config.ShowGoalMarker || !Context.IsWorldReady || !this.exists || this.inside) return;
            Point? g = this.askingHelp ? this.helpGoal : this.demoGoal;
            if (g is not Point goal || Game1.player.currentLocation?.NameOrUniqueName != this.golemLoc || Game1.eventUp) return;
            if (this.arrowArt == null)
            {
                // 16x16 arrow pointing right, white (tinted when drawn)
                var px = new Color[16 * 16];
                for (int y = 0; y < 16; y++)
                    for (int x = 0; x < 16; x++)
                    {
                        bool shaft = x <= 8 && y >= 6 && y <= 9;
                        bool head = x >= 7 && Math.Abs(y - 7.5f) <= 15 - x;
                        px[y * 16 + x] = shaft || head ? Color.White : Color.Transparent;
                    }
                this.arrowArt = new Texture2D(Game1.graphics.GraphicsDevice, 16, 16);
                this.arrowArt.SetData(px);
            }
            Color gold = new(255, 210, 60);
            float bob = (float)Math.Sin(Game1.currentGameTime.TotalGameTime.TotalMilliseconds / 200.0) * 6f;
            // world center of the goal tile, in UI pixels
            Vector2 world = new(goal.X * 64 + 32, goal.Y * 64 + 32);
            Vector2 screen = Utility.ModifyCoordinatesForUIScale(Game1.GlobalToLocal(Game1.viewport, world));
            int w = Game1.uiViewport.Width, h = Game1.uiViewport.Height, margin = 56;
            if (screen.X >= 0 && screen.X <= w && screen.Y >= 0 && screen.Y <= h)
            {
                // on screen: a pulsing frame on the tile and an arrow bouncing above it, pointing down
                float s = Game1.options.zoomLevel / Game1.options.uiScale;
                int size = (int)(64 * s), t = Math.Max(2, (int)(3 * s));
                var r = new Rectangle((int)(screen.X - size / 2f), (int)(screen.Y - size / 2f), size, size);
                Color c = gold * (0.6f + 0.4f * (float)Math.Sin(Game1.currentGameTime.TotalGameTime.TotalMilliseconds / 150.0));
                b.Draw(Game1.staminaRect, new Rectangle(r.X, r.Y, r.Width, t), c);
                b.Draw(Game1.staminaRect, new Rectangle(r.X, r.Bottom - t, r.Width, t), c);
                b.Draw(Game1.staminaRect, new Rectangle(r.X, r.Y, t, r.Height), c);
                b.Draw(Game1.staminaRect, new Rectangle(r.Right - t, r.Y, t, r.Height), c);
                Vector2 tip = new(screen.X, r.Y - 8 + bob);
                b.Draw(this.arrowArt, tip + new Vector2(2, 2), null, Color.Black * 0.5f, MathHelper.PiOver2, new Vector2(15, 7.5f), 3f, SpriteEffects.None, 1f);
                b.Draw(this.arrowArt, tip, null, gold, MathHelper.PiOver2, new Vector2(15, 7.5f), 3f, SpriteEffects.None, 1f);
                return;
            }
            // off screen: an arrow at the edge of the screen pointing at the place
            Vector2 center = new(w / 2f, h / 2f), dir = screen - center;
            float k = Math.Min((w / 2f - margin) / Math.Max(1f, Math.Abs(dir.X)), (h / 2f - margin) / Math.Max(1f, Math.Abs(dir.Y)));
            Vector2 edge = center + dir * k;
            float angle = (float)Math.Atan2(dir.Y, dir.X);
            Vector2 push = Vector2.Normalize(dir) * bob;
            b.Draw(this.arrowArt, edge + push + new Vector2(2, 2), null, Color.Black * 0.5f, angle, new Vector2(8, 7.5f), 4f, SpriteEffects.None, 1f);
            b.Draw(this.arrowArt, edge + push, null, gold, angle, new Vector2(8, 7.5f), 4f, SpriteEffects.None, 1f);
        }

        // ---------------------------------------------------------------- copper: a small field idea (quick spec proposals, 2a; user 2026-12-11)
        // It sees seeds waiting in a chest and no tilled ground for them, picks a 3x3 by what it learned of you, shows it on the
        // ground and asks. Yes: the 3x3 becomes part of your fields, so the net tills and plants it like any other. No: that
        // place is off and the preferences that made it pick there weigh less. It always asks before opening a new field.
        private sealed class PlotIdea { public Point TL; public int W = 3, H = 3; public string Seed; public int Spare; public float[] F; public float[] Mean; public int Time; }
        private PlotIdea plot;
        private int plotsToday;
        private long plotLooked = -1;
        private const int PlotSeedsMin = 9;
        /// <summary>You chose "another place": you are marking, by clicking and dragging, where it will till and plant.</summary>
        private bool plotEdit;
        private readonly HashSet<Point> plotSel = new();

        private static IEnumerable<Point> RectTiles(Point tl, int w, int h) { for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) yield return new Point(tl.X + x, tl.Y + y); }
        private IEnumerable<Point> PlotTiles(PlotIdea p) => RectTiles(p.TL, p.W, p.H);

        private IEnumerable<Point> PlotTodoTiles(GameLocation loc, Dictionary<Vector2, Soil> world)
        {
            foreach (string s in this.data.PlotTodo)
            {
                string[] xy = s.Split(',');
                if (xy.Length != 2 || !int.TryParse(xy[0], out int x) || !int.TryParse(xy[1], out int y)) continue;
                var t = new Point(x, y);
                if (!world.ContainsKey(new Vector2(x, y)) && this.Tillable(loc, t)) yield return t;
            }
        }

        /// <summary>
        /// Which tiles of a field get a seed: in reading order (left to right, then the next row down), the first ones that
        /// can be tilled or are tilled and empty, up to the seeds it has. The rest it tills anyway, without a seed.
        /// </summary>
        private HashSet<Point> SeededTiles(GameLocation loc, IEnumerable<Point> tiles, int seeds)
        {
            var seeded = new HashSet<Point>();
            foreach (Point t in tiles.OrderBy(t => t.Y).ThenBy(t => t.X))
            {
                if (seeded.Count >= seeds) break;
                if (this.Plantable(loc, t)) seeded.Add(t);
            }
            return seeded;
        }

        /// <summary>Can a seed go here: tilled and empty, or ground it can till.</summary>
        private bool Plantable(GameLocation loc, Point t)
        {
            bool emptyDirt = loc.terrainFeatures.TryGetValue(new Vector2(t.X, t.Y), out TerrainFeature tf) && tf is HoeDirt hd && hd.crop == null;
            return emptyDirt || this.Tillable(loc, t);
        }

        /// <summary>The size it proposes: the last you marked, else your usual field size it saw as copper, else about square for the seeds.</summary>
        private (int W, int H) PlotSize(int spare)
        {
            int w = this.data.PlotSizeW > 0 ? this.data.PlotSizeW : this.data.TillShapeW > 0 ? this.data.TillShapeW : (int)Math.Ceiling(Math.Sqrt(spare));
            w = Math.Clamp(w, 2, 12);
            int h = Math.Clamp((int)Math.Ceiling(spare / (double)w), 1, 12);
            return (w, h);
        }

        /// <summary>When it is idle now and then: does it have seeds with nowhere to go? Then it picks a place and goes to show you.</summary>
        private bool ThinkOfPlot()
        {
            // user 2026-12-11: this is the iron golem's (it can till more, and you can move the place); copper only watches how you
            // till (NoteTillSeen). There is no iron tier in the prototype yet, so this stays off until there is.
            if (!this.Ferro ||this.config.PlotProposalsPerDay <= 0 || !this.Has(Act.Till) || !this.Has(Act.Plant)) return false;
            if (this.pending != null || this.IsWalking || this.actTicksLeft > 0 || this.pauseTicks > 0 || this.errand != null || this.refilling) return false;
            if (this.tick - this.plotLooked < 600) return false;   // it thinks about it about every 10 seconds, not every frame
            this.plotLooked = this.tick;
            int today = Game1.Date.TotalDays;
            int used = this.data.PlotDay == today ? Math.Max(this.plotsToday, 1) : 0;
            if (used >= this.config.PlotProposalsPerDay || Game1.timeOfDay >= CurfewTime - 200) return false;
            if (Game1.getLocationFromName(this.golemLoc) is not Farm loc || Game1.player.currentLocation != loc) return false;

            if (this.SeedToPlant(loc, out int count) is not string seed) return false;
            var soil = ReadSoil(loc);
            int empty = soil.Count(kv => !kv.Value.HasCrop && this.InWork(new Point((int)kv.Key.X, (int)kv.Key.Y)));
            var hoed = soil.Keys.Select(k => new Point((int)k.X, (int)k.Y)).ToHashSet();
            int waiting = this.FieldTiles().Count(t => !hoed.Contains(t) && this.InWork(t) && this.Tillable(loc, t));
            int spare = count - empty - waiting;
            if (spare < PlotSeedsMin) return false;

            var (pw, ph) = this.PlotSize(spare);
            var idea = this.PickPlot(loc, hoed, pw, ph);
            this.plotsToday = used + 1;
            this.data.PlotDay = today;
            if (idea == null)
            {
                this.Monitor.Log($"[IDEIA] {this.GolemName} tem {spare} sementes ({seed}) sem lugar, mas não achou um {pw}x{ph} livre para propor hoje.", LogLevel.Info);
                return false;
            }
            idea.Seed = seed; idea.Spare = spare; idea.Time = Game1.timeOfDay;
            this.plot = idea;
            // it goes to stand next to the field, on the side nearest to it
            var inside = this.PlotTiles(idea).ToHashSet();
            Point stand = inside.SelectMany(t => Dirs.Select(d => new Point(t.X + d.X, t.Y + d.Y)))
                .Where(t => !inside.Contains(t) && this.Passable(loc, t))
                .OrderBy(t => Manhattan(t, this.Tile)).DefaultIfEmpty(this.Tile).First();
            if (stand != this.Tile) this.PathTo(stand, 0);
            this.Say("curioso", 150);
            Game1.addHUDMessage(new HUDMessage(this.Helper.Translation.Get("plot.hud", new { name = this.GolemName }), HUDMessage.newQuest_type));
            this.Monitor.Log($"[IDEIA] {this.GolemName} tem {spare} sementes ({seed}) sem lugar e quer plantar num {pw}x{ph} em {idea.TL} " +
                $"(perto da lavoura {idea.F[0]:F2}, da água {idea.F[1]:F2}, no caminho {idea.F[2]:F2}; pesos {string.Join("/", this.data.PlotW.Select(w => w.ToString("F2")))}).", LogLevel.Info);
            return true;
        }

        /// <summary>
        /// The 3x3 it would propose: every tile tillable, free and not tilled, away from places you said no to; the best by its
        /// learned weights over three preferences, each 0 (good) to 1 (bad): far from your fields, far from water, on your paths.
        /// </summary>
        private PlotIdea PickPlot(Farm loc, HashSet<Point> hoed, int pw, int ph)
        {
            if (this.data.PlotW == null || this.data.PlotW.Length != 3) this.data.PlotW = new[] { 1f, 0.5f, 1f };
            // before your first yes or no, it starts from what it saw as copper: how you choose where to till
            if (this.data.PlotYes + this.data.PlotNo == 0 && this.data.TillSeenN >= 10)
            {
                float[] pref = this.TillPreference();
                for (int k = 0; k < 3; k++) this.data.PlotW[k] = Math.Clamp(1f + 4f * pref[k], 0.05f, 5f);
            }
            var field = new HashSet<Point>(hoed);
            foreach (Point t in this.FieldTiles()) field.Add(t);
            Point anchor = field.Count > 0 ? field.First() : loc.GetMainFarmHouseEntry();
            // where to look: around your fields (or the farmhouse), 12 tiles beyond them
            int minX = field.Count > 0 ? field.Min(t => t.X) : anchor.X, maxX = field.Count > 0 ? field.Max(t => t.X) : anchor.X;
            int minY = field.Count > 0 ? field.Min(t => t.Y) : anchor.Y, maxY = field.Count > 0 ? field.Max(t => t.Y) : anchor.Y;
            int w = loc.Map.Layers[0].LayerWidth, h = loc.Map.Layers[0].LayerHeight;
            minX = Math.Max(1, minX - 12); minY = Math.Max(1, minY - 12); maxX = Math.Min(w - pw - 1, maxX + 12); maxY = Math.Min(h - ph - 1, maxY + 12);

            var paths = this.YourPaths(loc);
            var refused = this.data.PlotRefused.Select(s => s.Split(',')).Where(a => a.Length == 2 && int.TryParse(a[0], out _) && int.TryParse(a[1], out _))
                .Select(a => new Point(int.Parse(a[0]), int.Parse(a[1]))).ToList();

            var ok = new Dictionary<Point, bool>();
            bool Free(Point t) { if (!ok.TryGetValue(t, out bool f)) ok[t] = f = !hoed.Contains(t) && this.InWork(t) && this.Tillable(loc, t); return f; }
            var found = new List<(Point TL, float[] F)>();
            for (int y = minY; y <= maxY; y++)
                for (int x = minX; x <= maxX; x++)
                {
                    var tl = new Point(x, y);
                    var center = new Point(x + pw / 2, y + ph / 2);
                    if (refused.Any(r => Manhattan(r, center) <= 5)) continue;
                    if (!RectTiles(tl, pw, ph).All(Free)) continue;
                    float[] f = this.PlaceFeatures(loc, RectTiles(tl, pw, ph).ToList(), field, paths);
                    found.Add((tl, f));
                }
            if (found.Count == 0) return null;
            var mean = new float[3];
            foreach (var c in found) for (int k = 0; k < 3; k++) mean[k] += c.F[k] / found.Count;
            float Score(float[] f) => -(this.data.PlotW[0] * f[0] + this.data.PlotW[1] * f[1] + this.data.PlotW[2] * f[2]);
            var best = found.OrderByDescending(c => Score(c.F)).ThenBy(c => Manhattan(c.TL, this.Tile)).First();
            return new PlotIdea { TL = best.TL, W = pw, H = ph, F = best.F, Mean = mean };
        }

        /// <summary>The three preferences for a whole field: from its middle tile, and how much of it lies on your paths.</summary>
        private float[] PlaceFeatures(GameLocation loc, List<Point> tiles, HashSet<Point> field, HashSet<Point> paths)
        {
            var center = new Point((int)Math.Round(tiles.Average(t => t.X)), (int)Math.Round(tiles.Average(t => t.Y)));
            var others = new HashSet<Point>(field.Where(f => !tiles.Contains(f)));
            float[] f = this.TillFeatures(loc, center, others, paths);
            f[2] = tiles.Count(paths.Contains) / (float)Math.Max(1, tiles.Count);
            return f;
        }

        /// <summary>
        /// You said yes, as it was or in the place you marked: the field becomes yours (it tills all of it, seed or not, and
        /// plants what it has), and it learns. As it was: what made this place better than the others weighs more. Marked
        /// elsewhere: what made your place better than its own weighs more, and next time it proposes your size.
        /// </summary>
        private void AcceptPlot(PlotIdea idea, List<Point> tiles, bool moved)
        {
            GameLocation loc = Game1.getLocationFromName(this.golemLoc);
            var soil = ReadSoil(loc);
            float[] gain;
            if (moved)
            {
                var field = soil.Keys.Select(k => new Point((int)k.X, (int)k.Y)).ToHashSet();
                foreach (Point t in this.FieldTiles()) field.Add(t);
                float[] mine = this.PlaceFeatures(loc, tiles, field, this.YourPaths(loc));
                gain = new float[3];
                for (int k = 0; k < 3; k++) gain[k] = idea.F[k] - mine[k];
                this.data.PlotSizeW = tiles.Max(t => t.X) - tiles.Min(t => t.X) + 1;
                this.data.PlotSizeH = tiles.Max(t => t.Y) - tiles.Min(t => t.Y) + 1;
            }
            else
            {
                gain = new float[3];
                for (int k = 0; k < 3; k++) gain[k] = idea.Mean[k] - idea.F[k];
            }
            for (int k = 0; k < 3; k++) this.data.PlotW[k] = Math.Clamp(this.data.PlotW[k] + 0.5f * gain[k], 0.05f, 5f);
            this.data.PlotYes++;
            foreach (Point t in tiles)
            {
                this.RememberField(loc, t);
                string key = $"{t.X},{t.Y}";
                if (!soil.ContainsKey(new Vector2(t.X, t.Y)) && !this.data.PlotTodo.Contains(key)) this.data.PlotTodo.Add(key);
            }
            int seeded = this.SeededTiles(loc, tiles, idea.Spare).Count;
            this.SetPose("celebrate");
            this.SaveData();
            this.deferred = () => Game1.drawObjectDialogue(this.Helper.Translation.Get(seeded < tiles.Count ? "plot.ok.short" : "plot.ok",
                new { name = this.GolemName, tiles = tiles.Count, seeds = seeded }));
            this.Monitor.Log($"[IDEIA] você disse sim{(moved ? " num lugar que você marcou" : "")}: {tiles.Count} quadrados, semente para {seeded}. " +
                $"Pesos agora (lavoura/água/caminho): {string.Join("/", this.data.PlotW.Select(w => w.ToString("F2")))}. Sins: {this.data.PlotYes}, nãos: {this.data.PlotNo}.", LogLevel.Info);
        }

        /// <summary>While its idea stands: it waits by the 3x3, turned to you, calling now and then. After three hours it lets it go for today.</summary>
        private void WaitWithPlot()
        {
            if (this.IsWalking) return;
            this.anim = "idle";
            if (!this.plotEdit && Game1.timeOfDay >= this.plot.Time + 300)
            {
                this.Monitor.Log($"[IDEIA] ninguém respondeu; {this.GolemName} deixa a ideia do 3x3 em {this.plot.TL} para outro dia.", LogLevel.Info);
                this.plot = null;
                return;
            }
            bool near = Game1.player.currentLocation?.NameOrUniqueName == this.golemLoc && Manhattan(Game1.player.TilePoint, this.Tile) <= 8;
            if (near) this.FaceTowards(Game1.player.TilePoint);
            this.SayQuiet(near ? "curioso" : "chamando", 120, 600);
        }

        private void AskPlotDialogue()
        {
            this.FaceTowards(Game1.player.TilePoint);
            PlotIdea idea = this.plot;
            string seedName = ItemRegistry.Create(idea.Seed, 1, 0, allowNull: true)?.DisplayName ?? idea.Seed;
            Response[] answers =
            {
                new("yes", this.Helper.Translation.Get("plot.yes")),
                new("move", this.Helper.Translation.Get("plot.move")),
                new("no", this.Helper.Translation.Get("plot.no")),
                new("later", this.Helper.Translation.Get("plot.later")),
            };
            Game1.currentLocation.createQuestionDialogue(
                this.Helper.Translation.Get("plot.text", new { name = this.GolemName, count = idea.Spare, seed = seedName }), answers, (_, key) =>
            {
                if (this.plot != idea) return;
                switch (key)
                {
                    case "yes":
                        this.plot = null;
                        this.AcceptPlot(idea, this.PlotTiles(idea).ToList(), moved: false);
                        break;
                    case "move":
                        // you mark the place yourself, starting from its idea (click and drag adds, starting inside removes)
                        this.plotSel.Clear();
                        foreach (Point t in this.PlotTiles(idea)) this.plotSel.Add(t);
                        this.plotEdit = true;
                        this.dragStart = null;
                        this.Monitor.Log($"[IDEIA] você vai marcar outro lugar para as {idea.Spare} sementes.", LogLevel.Info);
                        break;
                    case "no":
                        this.plot = null;
                        // the preferences where this place was better than the others it saw weigh less
                        for (int k = 0; k < 3; k++)
                            this.data.PlotW[k] = Math.Clamp(this.data.PlotW[k] - 0.5f * (idea.Mean[k] - idea.F[k]), 0.05f, 5f);
                        this.data.PlotNo++;
                        this.data.PlotRefused.Add($"{idea.TL.X + idea.W / 2},{idea.TL.Y + idea.H / 2}");
                        this.SaveData();
                        this.Monitor.Log($"[IDEIA] você disse não ao lugar em {idea.TL}. Pesos agora (lavoura/água/caminho): " +
                            $"{string.Join("/", this.data.PlotW.Select(w => w.ToString("F2")))}. Sins: {this.data.PlotYes}, nãos: {this.data.PlotNo}.", LogLevel.Info);
                        break;
                    default:
                        this.plot = null;
                        this.Monitor.Log($"[IDEIA] você pediu para depois; a ideia em {idea.TL} fica para outro dia.", LogLevel.Info);
                        break;
                }
            });
        }

        /// <summary>The "done" button while you mark the place: an empty marking means "not now".</summary>
        private void FinishPlotEdit()
        {
            PlotIdea idea = this.plot;
            this.plotEdit = false;
            this.dragStart = null;
            this.plot = null;
            if (idea == null) return;
            if (this.plotSel.Count == 0) { this.Monitor.Log("[IDEIA] você não marcou nada; fica para outro dia.", LogLevel.Info); return; }
            this.AcceptPlot(idea, this.plotSel.ToList(), moved: true);
            this.plotSel.Clear();
        }

        /// <summary>
        /// The field on the ground: while it proposes, its idea in green; while you mark, your marking in chalk. Either way the
        /// tiles where nothing can be planted (grass, stone, objects, a crop already there) are red. Which tiles get a seed
        /// it decides itself while working (user 2026-12-11).
        /// </summary>
        private void DrawPlot(SpriteBatch b)
        {
            if (this.plot == null) return;
            GameLocation loc = Game1.currentLocation;
            var tiles = this.plotEdit ? this.plotSel.ToList() : this.PlotTiles(this.plot).ToList();
            var seeded = tiles.Where(t => this.Plantable(loc, t)).ToHashSet();
            var set = tiles.ToHashSet();
            var good = this.plotEdit ? new Color(0xED, 0xEB, 0xDD) : new Color(0x7F, 0xC8, 0x6A);
            var red = new Color(0xD9, 0x5B, 0x4A);
            float pulse = this.plotEdit ? 0.3f : 0.25f + 0.1f * (float)Math.Sin(Game1.currentGameTime.TotalGameTime.TotalMilliseconds / 250.0);
            foreach (Point t in tiles)
            {
                Color c = seeded.Contains(t) ? good : red;
                Vector2 tl = Game1.GlobalToLocal(Game1.viewport, new Vector2(t.X * 64, t.Y * 64));
                var r = new Rectangle((int)tl.X, (int)tl.Y, 64, 64);
                b.Draw(Game1.staminaRect, r, null, c * (seeded.Contains(t) ? pulse : 0.45f), 0f, Vector2.Zero, SpriteEffects.None, 0.0004f);
                if (!set.Contains(new Point(t.X, t.Y - 1))) b.Draw(Game1.staminaRect, new Rectangle(r.X, r.Y, 64, 4), null, good, 0f, Vector2.Zero, SpriteEffects.None, 0.0005f);
                if (!set.Contains(new Point(t.X, t.Y + 1))) b.Draw(Game1.staminaRect, new Rectangle(r.X, r.Bottom - 4, 64, 4), null, good, 0f, Vector2.Zero, SpriteEffects.None, 0.0005f);
                if (!set.Contains(new Point(t.X - 1, t.Y))) b.Draw(Game1.staminaRect, new Rectangle(r.X, r.Y, 4, 64), null, good, 0f, Vector2.Zero, SpriteEffects.None, 0.0005f);
                if (!set.Contains(new Point(t.X + 1, t.Y))) b.Draw(Game1.staminaRect, new Rectangle(r.Right - 4, r.Y, 4, 64), null, good, 0f, Vector2.Zero, SpriteEffects.None, 0.0005f);
            }
            if (this.plotEdit) this.DrawDragAndCursor(b);
        }

        // ---------------------------------------------------------------- copper: watching how you till (user 2026-12-11)
        // Stone does basic things and learns only when you call it; copper starts learning by watching from afar, even what
        // it does not use yet. Here: where you open ground (near your fields? near water? off your paths?) and how big your
        // fields are. The iron golem's small field idea starts from this instead of from fixed guesses.
        private int[,] waterDist; private int waterDistDay = -1; private string waterDistLoc;

        /// <summary>Walking distance-ish (4 directions, ignoring walls) from every tile to the nearest water, once per day.</summary>
        private int WaterDistance(GameLocation loc, Point t)
        {
            int w = loc.Map.Layers[0].LayerWidth, h = loc.Map.Layers[0].LayerHeight;
            if (this.waterDist == null || this.waterDistDay != Game1.Date.TotalDays || this.waterDistLoc != loc.NameOrUniqueName)
            {
                var d = new int[w, h];
                var q = new Queue<Point>();
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        if (loc.isWaterTile(x, y)) { d[x, y] = 0; q.Enqueue(new Point(x, y)); } else d[x, y] = int.MaxValue;
                while (q.Count > 0)
                {
                    Point c = q.Dequeue();
                    foreach (Point dir in Dirs)
                    {
                        int nx = c.X + dir.X, ny = c.Y + dir.Y;
                        if (nx < 0 || ny < 0 || nx >= w || ny >= h || d[nx, ny] != int.MaxValue) continue;
                        d[nx, ny] = d[c.X, c.Y] + 1; q.Enqueue(new Point(nx, ny));
                    }
                }
                this.waterDist = d; this.waterDistDay = Game1.Date.TotalDays; this.waterDistLoc = loc.NameOrUniqueName;
            }
            if (t.X < 0 || t.Y < 0 || t.X >= w || t.Y >= h) return int.MaxValue;
            return this.waterDist[t.X, t.Y];
        }

        /// <summary>The three things it watches, each 0 (close / off the path) to 1 (far / on the path).</summary>
        private float[] TillFeatures(GameLocation loc, Point t, HashSet<Point> field, HashSet<Point> paths)
        {
            float near = field.Count == 0 ? 0.5f : Math.Min(1f, field.Min(f => Manhattan(f, t)) / 20f);
            int wd = this.WaterDistance(loc, t);
            float wet = wd == int.MaxValue ? 1f : Math.Min(1f, wd / 20f);
            return new[] { near, wet, paths.Contains(t) ? 1f : 0f };
        }

        private HashSet<Point> YourPaths(GameLocation loc)
        {
            string name = loc.NameOrUniqueName;
            var paths = new HashSet<Point>(this.trails.Where(t => t.Loc == name).SelectMany(t => t.Pts));
            foreach (string s in this.data.Places)
            {
                string[] parts = s.Split('|');
                if (parts.Length < 2 || parts[0] != name) continue;
                string[] xy = parts[1].Split(',');
                if (xy.Length == 2 && int.TryParse(xy[0], out int px) && int.TryParse(xy[1], out int py)) paths.Add(new Point(px, py));
            }
            return paths;
        }

        /// <summary>
        /// You tilled a new tile on the farm: copper notes how that place was, and how the ground around you was (up to 24
        /// tiles you could have tilled within 8 tiles), so it learns what you prefer by the difference. It does nothing with it.
        /// </summary>
        private void NoteTillSeen(GameLocation loc, Point t, Dictionary<Vector2, Soil> before)
        {
            if (!this.Cobre || loc is not Farm) return;
            var field = before.Keys.Select(k => new Point((int)k.X, (int)k.Y)).ToHashSet();
            foreach (Point f in this.FieldTiles()) if (f != t) field.Add(f);
            var paths = this.YourPaths(loc);
            float[] seen = this.TillFeatures(loc, t, field, paths);
            var baseF = new float[3]; int n = 0;
            for (int k = 0; k < 60 && n < 24; k++)
            {
                var c = new Point(t.X + this.rng.Next(-8, 9), t.Y + this.rng.Next(-8, 9));
                if (c == t || field.Contains(c) || !this.Tillable(loc, c)) continue;
                float[] f = this.TillFeatures(loc, c, field, paths);
                for (int i = 0; i < 3; i++) baseF[i] += f[i];
                n++;
            }
            if (n == 0) return;
            this.data.TillSeenF ??= new float[3]; this.data.TillBaseF ??= new float[3];
            for (int i = 0; i < 3; i++) { this.data.TillSeenF[i] += seen[i]; this.data.TillBaseF[i] += baseF[i] / n; }
            this.data.TillSeenN++;
            if (this.data.TillSeenN % 10 == 0)
            {
                float[] pref = this.TillPreference();
                this.Monitor.Log($"[OBSERVA] {this.GolemName} já viu você arar {this.data.TillSeenN} quadrados. Você prefere (quanto maior, mais): " +
                    $"perto da lavoura {pref[0]:+0.00;-0.00}, perto da água {pref[1]:+0.00;-0.00}, fora dos caminhos {pref[2]:+0.00;-0.00}.", LogLevel.Info);
            }
        }

        /// <summary>How much more than the ground around you each thing was where you tilled (positive: you prefer it).</summary>
        private float[] TillPreference()
        {
            var p = new float[3];
            if (this.data.TillSeenN == 0) return p;
            for (int i = 0; i < 3; i++) p[i] = (this.data.TillBaseF[i] - this.data.TillSeenF[i]) / this.data.TillSeenN;
            return p;
        }

        /// <summary>At night: the usual size of your tilled patches on the farm (copper; median of the patches of 4 tiles or more).</summary>
        private void NoteFieldShapes()
        {
            if (!this.Cobre) return;
            Farm farm = Game1.getFarm();
            var hoed = ReadSoil(farm).Keys.Select(k => new Point((int)k.X, (int)k.Y)).ToHashSet();
            var seen = new HashSet<Point>();
            var sizes = new List<(int W, int H)>();
            foreach (Point s in hoed)
            {
                if (!seen.Add(s)) continue;
                var q = new Queue<Point>(); q.Enqueue(s);
                int minX = s.X, maxX = s.X, minY = s.Y, maxY = s.Y, count = 0;
                while (q.Count > 0)
                {
                    Point c = q.Dequeue(); count++;
                    minX = Math.Min(minX, c.X); maxX = Math.Max(maxX, c.X); minY = Math.Min(minY, c.Y); maxY = Math.Max(maxY, c.Y);
                    foreach (Point d in Dirs) { var n = new Point(c.X + d.X, c.Y + d.Y); if (hoed.Contains(n) && seen.Add(n)) q.Enqueue(n); }
                }
                if (count >= 4) sizes.Add((maxX - minX + 1, maxY - minY + 1));
            }
            if (sizes.Count == 0) return;
            this.data.TillShapeW = sizes.Select(z => z.W).OrderBy(v => v).ElementAt(sizes.Count / 2);
            this.data.TillShapeH = sizes.Select(z => z.H).OrderBy(v => v).ElementAt(sizes.Count / 2);
            this.Monitor.Log($"[OBSERVA] suas lavouras: {sizes.Count}, o tamanho mais comum é {this.data.TillShapeW}x{this.data.TillShapeH}.", LogLevel.Info);
        }

        // ---------------------------------------------------------------- asking for help (test 2026-12-08)
        /// <summary>Lost on the way: it stops where it is, shows it is lost and waits for you to talk to it.</summary>
        private void AskForHelp(Point goal)
        {
            this.askingHelp = true;
            this.helpGoal = goal;
            this.walkGoal = null;
            this.pending = null;
            this.pendingScripted = false;
            this.refilling = false;
            this.anim = "idle";
            this.Say("confuso", 150);
            Game1.addHUDMessage(new HUDMessage(this.Helper.Translation.Get("help.hud", new { name = this.GolemName }), HUDMessage.newQuest_type));
            this.Monitor.Log($"[AJUDA] {this.GolemName} se perdeu em {this.Tile} indo para {goal} e pediu ajuda.", LogLevel.Info);
        }

        /// <summary>While it waits: stands still and now and then shows the "lost" balloon, turned towards you.</summary>
        private void WaitForHelp()
        {
            if (this.IsWalking) return;
            this.anim = "idle";
            if (Game1.player.currentLocation?.NameOrUniqueName == this.golemLoc && Manhattan(Game1.player.TilePoint, this.Tile) <= 8)
                this.FaceTowards(Game1.player.TilePoint);
            this.SayQuiet("confuso", 120, Math.Max(1, this.config.HelpBalloonSeconds) * 60);
        }

        private void AskHelpDialogue()
        {
            this.FaceTowards(Game1.player.TilePoint);
            Response[] answers =
            {
                new("follow", this.Helper.Translation.Get("help.follow")),
                new("later", this.Helper.Translation.Get("help.later")),
            };
            Game1.currentLocation.createQuestionDialogue(this.Helper.Translation.Get("help.text", new { name = this.GolemName }), answers, (_, key) =>
            {
                if (key != "follow") return;   // "agora não": it keeps waiting
                this.askingHelp = false;
                Point goal = this.helpGoal;
                this.SetFollow(true);
                this.demoGoal = goal;
                this.demoPath.Clear();
                this.demoPath.Add(this.Tile);
                this.Monitor.Log($"[AJUDA] você vai mostrar o caminho até {goal}; {this.GolemName} segue você.", LogLevel.Info);
            });
        }

        /// <summary>Following you after it asked for help: your path is the lesson. When it gets next to the place, it keeps the path.</summary>
        // ---------------------------------------------------------------- copper: watching you without being called
        // User 2026-12-10: from the copper golem on, it starts to understand you without you calling it: the ways you walk,
        // where you usually make your fields, and what you do, so the net starts to decide on its own around that.
        private long lastWatchTick = -100; private int stillTicks;
        private readonly List<Point> seenWalk = new();
        private bool seesYou;

        // ---- your steps, for the step net (2026-12-10) -----------------------------------------------------------
        // While it follows or watches you, each step you take is kept with what it would have seen around you at that
        // moment (a weed you cleared a moment ago still counts as debris there). When you stop, the stretch becomes lessons
        // with the place you stopped at as the goal: whether you go around debris or clear through it, paths, crops.
        private readonly List<(Point At, Tl[] Win, int Move, Point[] Recent, int Prev, long Tick)> playerSteps = new();
        private readonly Queue<Point> playerRecent = new();
        private readonly Dictionary<Point, long> clearedAt = new();
        private Point? lastPlayerTile;
        private Tl[] lastPlayerWin;
        private int playerPrevMove = -1, playerStill;
        private bool stretchFromStop;   // the current stretch began where you had stopped (one of your places)
        private const int StepLessonsMax = 600;

        private void ForgetStretch()
        {
            this.playerSteps.Clear(); this.playerPrevMove = -1; this.playerRecent.Clear();
        }

        /// <summary>
        /// One of your places (2026-12-10): where you stop. Stops within 3 tiles of a known place are that place (it keeps its
        /// first tile); otherwise a new place. Up to 60 per save; the least used go first. Returns the place's tile.
        /// </summary>
        private Point NotePlace(GameLocation loc, Point t)
        {
            string name = loc.NameOrUniqueName;
            for (int i = 0; i < this.data.Places.Count; i++)
            {
                string[] parts = this.data.Places[i].Split('|');
                if (parts.Length != 3 || parts[0] != name) continue;
                string[] xy = parts[1].Split(',');
                if (xy.Length != 2 || !int.TryParse(xy[0], out int x) || !int.TryParse(xy[1], out int y)) continue;
                if (Manhattan(new Point(x, y), t) > 3) continue;
                int.TryParse(parts[2], out int n);
                this.data.Places[i] = $"{name}|{x},{y}|{n + 1}";
                return new Point(x, y);
            }
            this.data.Places.Add($"{name}|{t.X},{t.Y}|1");
            if (this.data.Places.Count > 60)
            {
                int worst = 0, fewest = int.MaxValue;
                for (int i = 0; i < this.data.Places.Count - 1; i++)
                    if (int.TryParse(this.data.Places[i].Split('|').Last(), out int n) && n < fewest) { fewest = n; worst = i; }
                this.data.Places.RemoveAt(worst);
            }
            return t;
        }

        private Tl TeacherTile(GameLocation loc, Point t) =>
            this.clearedAt.TryGetValue(t, out long when) && this.tick - when <= 300 ? Tl.Debris : this.ReadWalkTile(loc, t);

        private Tl[] ReadWindow(GameLocation loc, Point at)
        {
            int n = StepPolicy.Vision * 2 + 1;
            var w = new Tl[n * n];
            for (int dy = -StepPolicy.Vision; dy <= StepPolicy.Vision; dy++)
                for (int dx = -StepPolicy.Vision; dx <= StepPolicy.Vision; dx++)
                    w[(dy + StepPolicy.Vision) * n + dx + StepPolicy.Vision] = this.TeacherTile(loc, new Point(at.X + dx, at.Y + dy));
            return w;
        }

        private void TrackPlayerSteps(Farmer p, bool active)
        {
            GameLocation loc = p.currentLocation;
            if (!active || loc == null || loc.NameOrUniqueName != this.golemLoc || !Context.IsPlayerFree)
            {
                this.EndPlayerStretch(loc, stopped: false);
                this.lastPlayerTile = null;
                return;
            }
            Point now = p.TilePoint;
            if (this.lastPlayerTile is Point was && was != now && this.lastPlayerWin != null)
            {
                // Stardew walks diagonally: one diagonal tile change is two lessons, across and then down
                var legs = new List<Point>();
                if (now.X != was.X) legs.Add(new Point(now.X, was.Y));
                if (now.Y != was.Y) legs.Add(now);
                Point from = was; Tl[] win = this.lastPlayerWin;
                if (Manhattan(was, now) > 2) legs.Clear();   // a warp, not a step
                foreach (Point to in legs)
                {
                    int move = Array.IndexOf(Nav.Moves, new P(to.X - from.X, to.Y - from.Y));
                    if (move < 0) break;
                    this.playerSteps.Add((from, win, move, this.playerRecent.ToArray(), this.playerPrevMove, this.tick));
                    this.playerPrevMove = move;
                    this.playerRecent.Enqueue(from);
                    if (this.playerRecent.Count > 20) this.playerRecent.Dequeue();
                    from = to;
                    win = this.ReadWindow(loc, from);
                }
                if (legs.Count == 0) this.EndPlayerStretch(loc, stopped: false);
                this.playerStill = 0;
                if (this.playerSteps.Count >= 200) this.EndPlayerStretch(loc, stopped: false);
            }
            else if (++this.playerStill == 60) this.EndPlayerStretch(loc, stopped: true);
            if (this.lastPlayerTile != now || this.lastPlayerWin == null) this.lastPlayerWin = this.ReadWindow(loc, now);
            this.lastPlayerTile = now;
        }

        private void EndPlayerStretch(GameLocation loc, bool stopped)
        {
            if (stopped || this.playerSteps.Count > 0) this.playerStill = stopped ? this.playerStill : 0;
            foreach (Point old in this.clearedAt.Where(kv => this.tick - kv.Value > 600).Select(kv => kv.Key).ToList()) this.clearedAt.Remove(old);
            bool fromStop = this.stretchFromStop;
            // the next stretch starts at one of your places only if this one ended with you stopping
            this.stretchFromStop = stopped && loc != null;
            if (stopped && this.lastPlayerTile is Point stopTile && this.playerSteps.Count == 0) { this.NotePlace(loc, stopTile); return; }
            if (this.playerSteps.Count < 3 || !stopped || !fromStop || loc == null) { this.ForgetStretch(); return; }
            var first = this.playerSteps[0];
            var last = this.playerSteps[^1];
            Point goal = new(last.At.X + Nav.Moves[last.Move].X, last.At.Y + Nav.Moves[last.Move].Y);
            int walked = this.playerSteps.Count;
            long took = last.Tick - first.Tick + 1;
            // your places and your fastest routes (user idea 2026-12-10): it learns from the quickest way you go from one of
            // your places to another, not from walking around. Each pair keeps your record; a walk teaches only when it is
            // about as fast as the record (10% slack), and a faster one becomes the new record and a trail.
            Point from = this.NotePlace(loc, first.At), to = this.NotePlace(loc, goal);
            var cleanPath = CleanLoops(this.playerSteps.Select(st => st.At).Append(goal));
            int straight = Manhattan(cleanPath[0], goal);
            if (from == to || cleanPath.Count - 1 > 1.8 * straight + 4)
            {
                this.Monitor.Log($"[ROTA] seus {walked} passos até {goal} foram um passeio (de um lugar seu para ele mesmo, ou cheio de voltas); não vira lição.", LogLevel.Trace);
                this.ForgetStretch();
                return;
            }
            string key = $"{loc.NameOrUniqueName}|{from.X},{from.Y}>{to.X},{to.Y}";
            int best = this.data.Routes.GetValueOrDefault(key);
            if (best > 0 && took > best * 1.1)
            {
                this.Monitor.Log($"[ROTA] de {from} a {to} você levou {took / 60f:F1} s; sua melhor é {best / 60f:F1} s. Essa não vira lição.", LogLevel.Trace);
                this.ForgetStretch();
                return;
            }
            if (best == 0 || took < best)
            {
                this.data.Routes[key] = (int)took;
                if (cleanPath.Count >= 6) this.AddTrail(cleanPath.ToList());
                this.Monitor.Log(best == 0
                    ? $"[ROTA] primeira rota sua de {from} a {to}: {cleanPath.Count - 1} casas em {took / 60f:F1} s."
                    : $"[ROTA] rota mais rápida de {from} a {to}: {took / 60f:F1} s (antes {best / 60f:F1} s).", LogLevel.Debug);
            }
            var kept = new List<(Point At, Tl[] Win, int Move, Point[] Recent, int Prev)>();
            for (int j = 0; j + 1 < cleanPath.Count; j++)
            {
                Point a = cleanPath[j], b = cleanPath[j + 1];
                int mv = Array.IndexOf(Nav.Moves, new P(b.X - a.X, b.Y - a.Y));
                int at = this.playerSteps.FindLastIndex(st => st.At == a && st.Move == mv);
                if (mv < 0 || at < 0) continue;
                int prevMove = j > 0 ? Array.IndexOf(Nav.Moves, new P(a.X - cleanPath[j - 1].X, a.Y - cleanPath[j - 1].Y)) : -1;
                kept.Add((a, this.playerSteps[at].Win, mv, cleanPath.Skip(Math.Max(0, j - 20)).Take(j - Math.Max(0, j - 20)).ToArray(), prevMove));
            }
            var fresh = new List<StepDemo>();
            int throughDebris = 0;
            foreach (var st in kept)
            {
                int n = StepPolicy.Vision * 2 + 1;
                Tl Read(Point t)
                {
                    int dx = t.X - st.At.X, dy = t.Y - st.At.Y;
                    return Math.Abs(dx) <= StepPolicy.Vision && Math.Abs(dy) <= StepPolicy.Vision ? st.Win[(dy + StepPolicy.Vision) * n + dx + StepPolicy.Vision] : Tl.Grass;
                }
                Point? noWaypoint = null;
                var (moves, feats) = this.stepPolicy.Sense(st.At, goal, 0, Read, -1, st.Recent, st.Prev, ref noWaypoint);
                int k = moves.IndexOf(st.Move);
                if (k < 0) continue;   // a step the golem could not take (it sees a wall there): no lesson
                var q = new float[moves.Count]; q[k] = 1;
                fresh.Add(new StepDemo { X = feats, Q = q });
                if (feats[k][19] > 0) throughDebris++;
            }
            this.ForgetStretch();
            if (fresh.Count == 0) return;
            this.data.Steps.AddRange(fresh);
            if (this.data.Steps.Count > StepLessonsMax) this.data.Steps.RemoveRange(0, this.data.Steps.Count - StepLessonsMax);
            // the new stretch, plus a replay of older steps so it does not forget them
            var batch = fresh.Select(d => new Sample(d.X, d.Q)).ToList();
            batch.AddRange(this.data.Steps.Take(Math.Max(0, this.data.Steps.Count - fresh.Count)).OrderBy(_ => this.rng.Next()).Take(100).Select(d => new Sample(d.X, d.Q)));
            for (int e = 0; e < 2; e++)
                foreach (Sample s in batch.OrderBy(_ => this.rng.Next()).ToList())
                    this.ToStudy(() => this.stepPolicy.Learn(new List<Sample> { s }, 1));
            this.Monitor.Log($"[PASSO] aprendeu sua rota de {from} a {to}: {fresh.Count} dos seus {walked} passos{(throughDebris > 0 ? $" ({throughDebris} limpando o caminho)" : "")}. Total: {this.data.Steps.Count}.", LogLevel.Debug);
        }
        private readonly List<(string Loc, List<Point> Pts, int Count)> seenWays = new();

        private void Watch(Farmer p)
        {
            this.seesYou = false;
            if (!this.Cobre || this.inside || this.goingHome || !Context.IsPlayerFree) { this.EndSeenWalk(); return; }
            GameLocation loc = p.currentLocation;
            if (loc == null || loc.NameOrUniqueName != this.golemLoc) { this.EndSeenWalk(); return; }
            bool sees = Manhattan(p.TilePoint, this.Tile) <= this.config.WatchRange;
            this.seesYou = sees;
            if (sees)
            {
                // a gap since the last look: start the picture of the ground again, so old changes are not taken as lessons
                if (this.tick - this.lastWatchTick > 2) this.soilLoc = null;
                this.lastWatchTick = this.tick;
                this.Capture(p);
            }
            // the ways you walk: a stretch between two stops, if it saw part of it
            if (this.seenWalk.Count == 0 || this.seenWalk[^1] != p.TilePoint) { this.seenWalk.Add(p.TilePoint); this.stillTicks = 0; }
            else if (++this.stillTicks >= 90) this.EndSeenWalk();
            if (this.seenWalk.Count > 200) this.seenWalk.RemoveRange(0, 100);
        }

        /// <summary>Queues one small lesson; if too many are waiting, the oldest are dropped (the night covers them).</summary>
        private void ToStudy(Action lesson)
        {
            this.study.Enqueue(lesson);
            while (this.study.Count > StudyQueueMax) this.study.Dequeue();
        }

        /// <summary>Studies queued lessons for at most <see cref="ModConfig.StudyMsPerTick"/> this frame (always at least one).</summary>
        private void StudySome()
        {
            if (this.study.Count == 0) return;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            do this.study.Dequeue()();
            while (this.study.Count > 0 && sw.Elapsed.TotalMilliseconds < this.config.StudyMsPerTick);
        }

        private void EndSeenWalk()
        {
            this.stillTicks = 0;
            if (this.seenWalk.Count < 8) { this.seenWalk.Clear(); return; }
            var clean = CleanLoops(this.seenWalk);
            this.seenWalk.Clear();
            if (clean.Count < 8 || !clean.Any(t => Manhattan(t, this.Tile) <= this.config.WatchRange)) return;
            string loc = this.golemLoc;
            bool Same(List<Point> a) => (Manhattan(a[0], clean[0]) <= 2 && Manhattan(a[^1], clean[^1]) <= 2) || (Manhattan(a[0], clean[^1]) <= 2 && Manhattan(a[^1], clean[0]) <= 2);
            int i = this.seenWays.FindIndex(w => w.Loc == loc && Same(w.Pts));
            int count = i >= 0 ? this.seenWays[i].Count + 1 : 1;
            if (i >= 0) this.seenWays.RemoveAt(i);
            if (count >= this.config.WalksToLearn)
            {
                if (!this.trails.Any(t => t.Loc == loc && Same(t.Pts)))
                {
                    this.AddTrail(clean);
                    this.Say("aprendeu", 90);
                    this.Monitor.Log($"[TRILHA] {this.GolemName} viu você fazer esse caminho {count} vezes e guardou ({clean.Count} casas, de {clean[0]} a {clean[^1]}).", LogLevel.Info);
                }
                return;
            }
            this.seenWays.Insert(0, (loc, clean, count));
            if (this.seenWays.Count > 20) this.seenWays.RemoveAt(this.seenWays.Count - 1);
        }

        private static List<Point> CleanLoops(IEnumerable<Point> path)
        {
            var clean = new List<Point>();
            foreach (Point t in path)
            {
                int k = clean.IndexOf(t);
                if (k >= 0) clean.RemoveRange(k + 1, clean.Count - k - 1); else clean.Add(t);
            }
            return clean;
        }

        /// <summary>Keeps a path as a trail (newest first). Stone remembers 6, copper 12.</summary>
        private void AddTrail(List<Point> pts)
        {
            this.trails.RemoveAll(t => t.Loc == this.golemLoc && t.Pts[0] == pts[0] && t.Pts[^1] == pts[^1]);
            this.trails.Insert(0, new Trail { Loc = this.golemLoc, Pts = pts });
            int max = this.Cobre ? 12 : 6;
            while (this.trails.Count > max) this.trails.RemoveAt(this.trails.Count - 1);
            this.SaveData();
        }

        /// <summary>Copper: the way it found by feeling along the fence becomes a trail (quick spec, walking table).</summary>
        private void KeepFeltTrail()
        {
            this.feelTripOn = false;
            var clean = CleanLoops(this.feelTrip);
            this.feelTrip.Clear();
            if (clean.Count < 4) return;
            this.AddTrail(clean);
            this.Monitor.Log($"[TRILHA] {this.GolemName} achou o caminho tateando e guardou ({clean.Count} casas).", LogLevel.Info);
        }

        private HashSet<Point> HabitTiles(GameLocation loc)
        {
            if (!this.Cobre) return null;
            string pre = loc.NameOrUniqueName + "|";
            var set = new HashSet<Point>();
            foreach (string h in this.data.Habit)
            {
                if (!h.StartsWith(pre)) continue;
                string[] xy = h.Substring(pre.Length).Split(',');
                if (xy.Length == 2 && int.TryParse(xy[0], out int x) && int.TryParse(xy[1], out int y)) set.Add(new Point(x, y));
            }
            if (loc is Farm) foreach (Point t in this.FieldTiles()) set.Add(t);
            return set;
        }

        private void NoteHabit(Point tile)
        {
            string key = $"{this.golemLoc}|{tile.X},{tile.Y}";
            this.data.Habit.Remove(key);
            this.data.Habit.Add(key);
            if (this.data.Habit.Count > 600) this.data.Habit.RemoveRange(0, this.data.Habit.Count - 600);
        }

        private void TrackHelpWalk(Farmer p)
        {
            if (this.demoGoal is not Point goal) return;
            if (p.currentLocation?.NameOrUniqueName != this.golemLoc) { this.demoGoal = null; return; }   // you left the map: not a lesson
            if (this.demoPath[^1] != p.TilePoint) this.demoPath.Add(p.TilePoint);
            // arrived: it is near the place, or you are at the place and it is right behind you (user 2026-12-08: it stopped a few tiles short of you)
            // the lesson ends when YOU stand on the place it wants (user 2026-12-08: "eu preciso chegar no quadrado que ele quer";
            // before, it ended at once when it was lost 2 tiles away across a fence). A place you cannot stand on (water, a
            // chest) counts from a tile next to it. It must be close enough to see you there (3 tiles).
            GameLocation hl = Game1.getLocationFromName(this.golemLoc);
            Point you = p.TilePoint;
            bool youOnIt = you == goal || (!this.Passable(hl, goal) && Manhattan(you, goal) == 1);
            if (!youOnIt || Manhattan(this.Tile, you) > 3) return;

            // the path without the loops (if you walked back and forth, only the way that went forward stays)
            var clean = CleanLoops(this.demoPath.Append(goal));
            this.demoGoal = null;
            if (clean.Count >= 2) this.AddTrail(clean);
            this.SetFollow(false);
            this.Say("aprendeu", 150);
            Game1.addHUDMessage(new HUDMessage(this.Helper.Translation.Get("help.learned", new { name = this.GolemName }), HUDMessage.achievement_type));
            this.Monitor.Log($"[AJUDA] {this.GolemName} chegou e guardou o caminho ({clean.Count} casas). Trilhas lembradas: {this.trails.Count}.", LogLevel.Info);
        }

        /// <summary>
        /// Where the step net aims when a path you showed helps: back onto the path, then two tiles ahead along it. The net still
        /// chooses every step. A path helps when it starts within 12 walking tiles of the golem and ends within 12 of the target.
        /// </summary>
        private Point TrailAim(GameLocation loc, Point at, Point target)
        {
            if (this.trailFor != target)
            {
                this.trailFor = target;
                this.activeTrail = null;
                if (Manhattan(at, target) > 4 && this.trails.Count > 0)
                {
                    var fromAt = this.WalkDistances(loc, at, 12);
                    if (!fromAt.ContainsKey(target))
                    {
                        var toTarget = this.WalkDistances(loc, target, 12);
                        foreach (Trail t in this.trails)
                        {
                            if (t.Loc != loc.NameOrUniqueName || t.Fails >= 2) continue;
                            var near = Enumerable.Range(0, t.Pts.Count).Where(k => fromAt.ContainsKey(t.Pts[k])).ToList();
                            var arrive = Enumerable.Range(0, t.Pts.Count).Where(k => toTarget.ContainsKey(t.Pts[k])).ToList();
                            if (near.Count == 0 || arrive.Count == 0) continue;
                            int i = near.MinBy(k => fromAt[t.Pts[k]]), j = arrive.MinBy(k => toTarget[t.Pts[k]]);
                            if (i == j) continue;
                            this.activeTrail = t; this.trailIdx = i; this.trailEnd = j; this.trailProgress = 0;
                            // the budget counts the path it means to walk
                            this.walkBudget = Math.Max(this.walkBudget, 3 * (Math.Abs(j - i) + Manhattan(t.Pts[j], target)) + 16);
                            this.Monitor.Log($"[TRILHA] {this.GolemName} lembra de um caminho que você mostrou ({Math.Abs(j - i)} casas).", LogLevel.Debug);
                            break;
                        }
                    }
                }
            }
            if (this.activeTrail is not Trail tr) return target;
            var pts = tr.Pts;
            int sg = Math.Sign(this.trailEnd - this.trailIdx), start = this.trailIdx;
            for (int k = this.trailIdx; sg != 0 && k != this.trailEnd + sg; k += sg) if (Manhattan(at, pts[k]) <= 1) this.trailIdx = k;
            // walking along the path is progress, even where it moves away from the target
            if (this.trailIdx != start) { this.trailProgress++; this.repeatedSteps = 0; }
            if (this.trailIdx == this.trailEnd) { tr.Fails = 0; this.activeTrail = null; return target; }
            if (Manhattan(at, pts[this.trailIdx]) > 1) return pts[this.trailIdx];
            int m = this.trailIdx;
            for (int c = 0; c < 2 && m != this.trailEnd; c++) m += sg;
            return pts[m];
        }

        private Dictionary<Point, int> WalkDistances(GameLocation loc, Point from, int max)
        {
            var d = new Dictionary<Point, int> { [from] = 0 };
            var queue = new Queue<Point>(); queue.Enqueue(from);
            while (queue.TryDequeue(out Point a))
            {
                if (d[a] >= max) continue;
                foreach (Point m in Dirs) { var n = new Point(a.X + m.X, a.Y + m.Y); if (!d.ContainsKey(n) && this.Passable(loc, n)) { d[n] = d[a] + 1; queue.Enqueue(n); } }
            }
            return d;
        }

        private bool Passable(GameLocation loc, Point t)
        {
            var v = new Vector2(t.X, t.Y);
            if (loc == null || !loc.isTileOnMap(v) || loc.isWaterTile(t.X, t.Y)) return false;
            if (GateAt(loc, t) != null) return true;   // it opens gates (user request 2026-12-06)
            if (!loc.isTilePassable(v)) return false;
            // Stardew's HoeDirt collision knows which crops use trellises.
            if (loc.terrainFeatures.TryGetValue(v, out TerrainFeature feature) && feature is HoeDirt dirt && !dirt.isPassable(null)) return false;
            CollisionMask mask = CollisionMask.All & ~CollisionMask.Farmers & ~CollisionMask.Characters;
            return !loc.IsTileBlockedBy(v, mask, CollisionMask.All, false);
        }

        private static int Manhattan(Point a, Point b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

        // ---------------------------------------------------------------- drawing (2x, art bible 1.3)
        private void Draw(SpriteBatch b)
        {
            this.DrawHouse(b);
            this.DrawStampMarks(b);
            if (!this.exists || this.inside || Game1.currentLocation?.NameOrUniqueName != this.golemLoc) return;
            this.DrawPlot(b);
            if (this.editArea)
            {
                var chalk = new Color(0xED, 0xEB, 0xDD);
                foreach (Point t in this.area)
                {
                    Vector2 tl = Game1.GlobalToLocal(Game1.viewport, new Vector2(t.X * 64, t.Y * 64));
                    var r = new Rectangle((int)tl.X, (int)tl.Y, 64, 64);
                    b.Draw(Game1.staminaRect, r, null, chalk * 0.3f, 0f, Vector2.Zero, SpriteEffects.None, 0.0001f);
                    if (!this.area.Contains(new Point(t.X, t.Y - 1))) b.Draw(Game1.staminaRect, new Rectangle(r.X, r.Y, 64, 4), null, chalk, 0f, Vector2.Zero, SpriteEffects.None, 0.0002f);
                    if (!this.area.Contains(new Point(t.X, t.Y + 1))) b.Draw(Game1.staminaRect, new Rectangle(r.X, r.Bottom - 4, 64, 4), null, chalk, 0f, Vector2.Zero, SpriteEffects.None, 0.0002f);
                    if (!this.area.Contains(new Point(t.X - 1, t.Y))) b.Draw(Game1.staminaRect, new Rectangle(r.X, r.Y, 4, 64), null, chalk, 0f, Vector2.Zero, SpriteEffects.None, 0.0002f);
                    if (!this.area.Contains(new Point(t.X + 1, t.Y))) b.Draw(Game1.staminaRect, new Rectangle(r.Right - 4, r.Y, 4, 64), null, chalk, 0f, Vector2.Zero, SpriteEffects.None, 0.0002f);
                }
                this.DrawDragAndCursor(b);
            }

            string key = this.anim;
            if (this.Cobre)
            {
                // copper: what it holds changes the pose (Com_balde, Com_balde_vazio, Carregando_itens)
                string hold = this.bucketAt == BucketAt.Carried ? (this.water > 0 ? "water" : "empty") : this.bag.Count > 0 ? "carry" : null;
                if (hold != null && key is "idle" or "walk") key += hold;
                if (key == "stuck" && this.bucketAt == BucketAt.Carried) key = "stuckwater";
                // a short pose (thinking, celebrating) while it stands still
                if (this.pose != null && !this.IsWalking && this.actTicksLeft == 0 && key.StartsWith("idle")) key = this.pose;
                this.DrawGroundBucket(b);
            }
            else
            {
                if (this.water > 0 && key == "idle") key = "idlewater";
                if (this.water > 0 && key == "walk") key = "walkwater";
            }
            string dir = SouthOnly(key) ? "south" : this.facing;
            var flip = SpriteEffects.None;
            if (!this.frames.ContainsKey($"{key}/{dir}") && dir == "west" && this.frames.ContainsKey($"{key}/east")) { dir = "east"; flip = SpriteEffects.FlipHorizontally; }
            if (!this.frames.TryGetValue($"{key}/{dir}", out var list) || list.Count == 0)
                if (!this.frames.TryGetValue($"idle/{this.facing}", out list) || list.Count == 0) return;
            int frame = key switch
            {
                "sleepintro" => this.introStage == 1 ? 1 + this.animTick / 12 % Math.Min(9, list.Count - 1) : Math.Min(list.Count - 1, 10 + this.introTicks / 8),
                "standintro" => Math.Min(list.Count - 1, this.introTicks / FrameTicks),
                "water" or "waterpartial" or "dig" or "refill" or "till" or "plant" or "pickbucket" or "dropbucket" or "sitdown" or "standup"
                    => Math.Min(list.Count - 1, this.animTick / FrameTicks),
                "celebrate" => Math.Min(list.Count - 1, (this.poseTotal - this.poseTicks) / FrameTicks),
                "stuck" or "stuckwater" => Math.Min(list.Count - 1, this.animTick / (FrameTicks * 2)),
                "walk" or "walkwater" or "walkempty" or "walkcarry" => this.animTick / FrameTicks % list.Count,
                _ => this.animTick / (FrameTicks * 2) % list.Count,
            };
            var (tex, feet, cx) = list[frame];
            if (flip != SpriteEffects.None) cx = tex.Width - 1 - cx;
            float depth = Math.Clamp((this.pixel.Y + 64) / 10000f, 0f, 1f);
            var world = new Vector2(this.pixel.X + 32 - cx * 2, this.pixel.Y + 60 - (feet + 1) * 2);
            Texture2D sh = Game1.shadowTexture;
            b.Draw(sh, Game1.GlobalToLocal(Game1.viewport, new Vector2(this.pixel.X + 32, this.pixel.Y + 58)), sh.Bounds, Color.White * 0.6f,
                0f, new Vector2(sh.Bounds.Center.X, sh.Bounds.Center.Y), 4f, SpriteEffects.None, Math.Max(0f, depth - 0.0001f));
            b.Draw(tex, Game1.GlobalToLocal(Game1.viewport, world), null, Color.White, 0f, Vector2.Zero, 2f, flip, depth);

            if (this.bubbleTicks > 0 && this.bubble != null && this.balloons.TryGetValue(this.bubble, out Texture2D bt))
            {
                // the balloon's tail sits just above the head; it pops in and fades out (art request: the code animates it)
                int head = this.headRow.TryGetValue(tex, out int hr) ? hr : 0;
                Vector2 tip = Game1.GlobalToLocal(Game1.viewport, new Vector2(this.pixel.X + 32, world.Y + head * 2 - 2));
                float pop = Math.Min(1f, this.bubbleAge / 6f), fade = Math.Min(1f, this.bubbleTicks / 12f);
                float scale = 2f * (0.5f + 0.5f * pop);
                b.Draw(bt, tip, null, Color.White * fade, 0f, new Vector2(bt.Width / 2f, bt.Height), scale, SpriteEffects.None, 0.99f);
            }
            else if (this.bubbleTicks > 0 && this.bubble != null)
            {
                Vector2 top = Game1.GlobalToLocal(Game1.viewport, new Vector2(this.pixel.X + 32, world.Y + 4));
                Vector2 size = Game1.dialogueFont.MeasureString(this.bubble);
                var box = new Rectangle((int)(top.X - size.X / 2 - 10), (int)(top.Y - size.Y - 14), (int)size.X + 20, (int)size.Y + 6);
                b.Draw(Game1.staminaRect, box, null, Color.White, 0f, Vector2.Zero, SpriteEffects.None, 0.99f);
                b.DrawString(Game1.dialogueFont, this.bubble, new Vector2(box.X + 10, box.Y + 2), Color.Black, 0f, Vector2.Zero, 1f, SpriteEffects.None, 1f);
            }
            if (this.following)
            {
                Vector2 t = Game1.GlobalToLocal(Game1.viewport, new Vector2(this.pixel.X + 26, this.pixel.Y + 66));
                b.Draw(Game1.staminaRect, new Rectangle((int)t.X, (int)t.Y, 12, 4), null, new Color(255, 165, 31), 0f, Vector2.Zero, SpriteEffects.None, 0.99f);
            }
        }

        /// <summary>
        /// Copper: the bucket it set down, drawn where it stands beside the tile it was set down on (the art's balde_no_chao,
        /// offsets measured in the 76x76 frames of Largando_o_balde). Hidden while the pick or drop animation shows it in hand.
        /// </summary>
        private void DrawGroundBucket(SpriteBatch b)
        {
            Point tile = this.bucketTile; string facing = this.bucketFacing;
            if (this.errandBusy && this.anim == "dropbucket")
            {
                // the last frame of Largando has empty hands: the bucket is on the ground from there on
                int n = this.frames.TryGetValue($"dropbucket/{this.facing}", out var fl) ? fl.Count : 5;
                if (this.animTick / FrameTicks < n - 1) return;
                tile = this.Tile; facing = this.facing;
            }
            else if (this.bucketAt != BucketAt.Ground || this.bucketLoc != this.golemLoc) return;
            else if (this.errandBusy && this.anim == "pickbucket") return;   // Pegando draws it itself
            Texture2D tex = this.water > 0 ? this.bucketFull : this.bucketEmpty;
            if (tex == null) return;
            Point o = facing switch { "east" => new Point(43, 49), "north" => new Point(9, 46), "west" => new Point(30, 50), _ => new Point(50, 54) };
            var px = new Vector2(tile.X * 64, tile.Y * 64);
            var world = new Vector2(px.X + 32 - 37.5f * 2 + o.X * 2, px.Y + 60 - 65 * 2 + o.Y * 2);
            float depth = Math.Clamp((px.Y + 64) / 10000f + (facing == "north" ? -0.00002f : 0.00002f), 0f, 1f);
            b.Draw(tex, Game1.GlobalToLocal(Game1.viewport, world), null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, depth);
        }

        /// <summary>Shows a balloon (an id from assets/baloes) or, with no such art, the text itself.</summary>
        private void Say(string id, int ticks) { this.bubble = id; this.bubbleTicks = id == null ? 0 : ticks; this.bubbleAge = 0; }

        /// <summary>A low-priority balloon: only when none is showing, and at most once per <paramref name="cooldown"/> ticks.</summary>
        private void SayQuiet(string id, int ticks, int cooldown)
        {
            if (this.bubbleTicks > 0 || this.tick < this.nextQuietEmote) return;
            this.Say(id, ticks);
            this.nextQuietEmote = this.tick + cooldown;
        }

        internal void Summary()
        {
            string count(Act a) => $"{Name(a)} {this.data.Demos.Count(d => d.Act == a.ToString())}";
            this.Monitor.Log($"\n===== GOLEM APRENDIZ =====\n  demonstrações: {this.data.Demos.Count} ({string.Join(", ", Enum.GetValues<Act>().Select(count))}); hoje {this.demosToday}\n" +
                $"  sabe: {string.Join(", ", this.data.Unlocked.Select(u => Enum.TryParse<Act>(u, out var a) ? Name(a) : u))}; noites de treino: {this.data.Nights}\n" +
                $"  área: {this.area.Count} tiles; água nas mãos: {this.water}/{this.WaterMax}; bolsa: {this.BagItems()}/{this.BagMax} itens ({this.bag.Count} pilhas)\n" +
                $"  decisões hoje: {this.decisionsToday} (com dúvida visível: {this.doubtfulToday}); travado: {this.stuckReason ?? "não"}\n" +
                $"  seguindo: {this.following}\n", LogLevel.Alert);
        }
    }

    /// <summary>Test hooks for the personal debug mod (it maps this through its own interface).</summary>
    public sealed class DebugApi
    {
        private readonly ModEntry mod;
        internal DebugApi(ModEntry mod) => this.mod = mod;

        /// <summary>Blank brain, no demonstrations, no area.</summary>
        public void ResetBrain() => this.mod.ResetBrain();

        /// <summary>Writes the golem summary to the SMAPI console.</summary>
        public void Summary() => this.mod.Summary();
    }
}
