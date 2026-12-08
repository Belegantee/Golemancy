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

    internal struct Soil { public bool HasCrop, Watered, Ready; public string HarvestId; }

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
        /// <summary>Area mode: works only inside the marked area. Off (default) = free mode, the whole farm (user decision 2026-12-06).</summary>
        public bool UseArea { get; set; }
        /// <summary>Paths the player walked with the golem following after it asked for help ("Location|x,y;x,y;..."), newest first, at most 6.</summary>
        public List<string> Trails { get; set; } = new();
    }

    /// <summary>Tunable values (config.json).</summary>
    internal sealed class ModConfig
    {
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
        private const int WaterCap = 8;      // stone golem: water for 8 tiles in cupped hands
        private const int BagCap = 10;       // ITEMS the stone golem can carry in its hands and arms (user decision 2026-12-04)
        private const int LeisureRadius = 12; // how far it notices weeds and twigs in its free time
        private const int CurfewTime = 1900;  // the golem walks home at 7 pm (unless it is following you)
        private const int HouseW = 3, HouseH = 3; // footprint (user decision 2026-12-04: 3 wide; the 4-tile-wide 2x art overhangs half a tile each side)
        private const int ArtDrop = 32;        // px the 2x art sits lower than the footprint, onto the game's building shadow
        private const string NotesQuest = "Golemancy.ApprenticePrototype_Notes";
        private const string StudyQuest = "Golemancy.ApprenticePrototype_Study";
        private const string HouseId = "Golemancy.ApprenticePrototype_GolemHouse";
        private const string HouseAsset = "Mods/Golemancy.ApprenticePrototype/GolemHouse";

        // "Não mexa" mark and the risk lock (quick spec action-risk-and-stamp, MVP scope). In the MVP the mark is a button in
        // the chest menu (user decision 2026-12-06), not a stamp item; the stamp tool can come back with trees and ground.
        private const string OldStampQid = "(O)Golemancy.ApprenticePrototype_Stamp";   // the item of the first try, removed on load
        private const string NoTouchKey = "Golemancy.ApprenticePrototype/NaoMexa";
        private const int StampShowTicks = 120;   // StampShowSeconds = 2
        private const int TierMaxRisk = 0;        // the stone golem only does risk-0 actions
        private static readonly Dictionary<Act, int> ActRisk = new()
        {
            [Act.Water] = 0, [Act.Harvest] = 0, [Act.Clear] = 0, [Act.Refill] = 0, [Act.Store] = 0,
        };
        private int stampShowTicks;

        // house: a real building (Robin can move it; collision and save come from the game), drawn by us at 2x
        private Texture2D houseArt;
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

        // capture
        private readonly Dictionary<Vector2, Soil> soil = new();
        private readonly Dictionary<Vector2, string> debris = new();          // weeds/twigs per tile
        private readonly Dictionary<Vector2, Dictionary<string, int>> chestSnap = new();
        private string soilLoc;
        private int lastWater = -1; private long lastCanDropTick = -999; private int canDropBudget; private float lastCanFrac = 1f;
        private long lastToolTick = -999;
        private readonly List<(long Tick, string Id)> recentAdds = new();
        private readonly List<(long Tick, string Id)> recentRemoves = new();
        private readonly List<(long Tick, Point Tile, string Id, View View)> pendingHarvests = new();
        private Point? teacherLast, teacherPrev;
        private long tick;

        // brain
        private SaveModel data = new();
        private Mlp testActionNet;
        private int demosToday, decisionsToday, doubtfulToday;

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
                    dict[HouseId] = new BuildingData
                    {
                        Name = "Casa do golem",
                        Description = "Onde o seu golem de pedra dorme.",
                        Texture = HouseAsset,
                        Size = new Point(HouseW, HouseH),
                        Builder = "Robin",          // Robin is the one who moves it
                        BuildCondition = "FALSE",   // not in her construction list: the first one comes with the farm
                        FadeWhenBehind = false,     // our 2x art on top does not fade, so neither does the base
                        // DrawShadow stays on: the game shadow falls on the row in front, and the 2x art is drawn ArtDrop px lower to sit on it
                    };
                });
            else if (e.NameWithoutLocale.IsEquivalentTo(HouseAsset))
                e.LoadFrom(this.SmallHouse, AssetLoadPriority.Exclusive);
        }

        /// <summary>
        /// The building's own texture: the 2x art halved (64x80), so Robin's menu shows it at the right size. In the
        /// world we draw the full 128x160 art on top at 2x (art bible 3.3a), covering this one exactly.
        /// </summary>
        private Texture2D SmallHouse()
        {
            this.houseArt ??= this.Helper.ModContent.Load<Texture2D>("assets/house/house.png");
            int w = this.houseArt.Width, h = this.houseArt.Height;
            var src = new Color[w * h]; this.houseArt.GetData(src);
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

        private static Building FindHouse(Farm farm) => farm?.buildings.FirstOrDefault(b => b.buildingType.Value == HouseId);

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
            this.houseArt ??= this.Helper.ModContent.Load<Texture2D>("assets/house/house.png");
            float footBottom = (house.tileY.Value + house.tilesHigh.Value) * 64f;
            float bottom = footBottom + ArtDrop;   // the art's base sits on the game's shadow, in the row in front
            var at = new Vector2(house.tileX.Value * 64f + ArtOffsetX(this.houseArt.Width), bottom - this.houseArt.Height * 2);
            b.Draw(this.houseArt, Game1.GlobalToLocal(Game1.viewport, at), null, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None,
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
            else if (elapsed >= 14 && !this.data.RobinStudyFinished)
            {
                this.data.RobinStudyFinished = true;
                this.SaveData();
                if (Game1.player.hasQuest(StudyQuest)) Game1.player.completeQuest(StudyQuest);
                Game1.drawObjectDialogue(this.Helper.Translation.Get("robin.finished"));
            }
        }

        /// <summary>The day the study ends: 14 days counting the delivery day (delivered on day 2 -> day 15).</summary>
        private string StudyDoneDate()
        {
            if (this.data.RobinStudyStartedDay <= 0) return "?";
            return SDate.FromDaysSinceStart(this.data.RobinStudyStartedDay + 13).ToLocaleString(withYear: false);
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
            Point b = new((int)Game1.currentCursorTile.X, (int)Game1.currentCursorTile.Y);
            int x0 = Math.Min(a.X, b.X), y0 = Math.Min(a.Y, b.Y);
            return new Rectangle(x0, y0, Math.Abs(a.X - b.X) + 1, Math.Abs(a.Y - b.Y) + 1);
        }

        private void OnButtonReleased(object sender, ButtonReleasedEventArgs e)
        {
            if (e.Button != SButton.MouseLeft || this.dragStart == null) return;
            if (this.editArea)
            {
                Rectangle r = this.DragRect();
                for (int x = r.Left; x < r.Right; x++)
                    for (int y = r.Top; y < r.Bottom; y++)
                        if (this.dragAdd) this.area.Add(new Point(x, y)); else this.area.Remove(new Point(x, y));
                Game1.playSound(this.dragAdd ? "smallSelect" : "cancel");
                this.Helper.Input.Suppress(e.Button);
            }
            this.dragStart = null;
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
        private Rectangle DoneButton()
        {
            Vector2 size = Game1.dialogueFont.MeasureString(DoneLabel);
            int w = (int)size.X + 48, h = (int)size.Y + 32;
            return new Rectangle(Game1.uiViewport.Width / 2 - w / 2, 24, w, h);
        }

        private void DrawEditHud(SpriteBatch b)
        {
            if (!this.editArea || !Context.IsWorldReady) return;
            Rectangle r = this.DoneButton();
            bool hover = r.Contains(Game1.getMouseX(true), Game1.getMouseY(true));
            IClickableMenu.drawTextureBox(b, r.X, r.Y, r.Width, r.Height, hover ? Color.Wheat : Color.White);
            Utility.drawTextWithShadow(b, DoneLabel, Game1.dialogueFont, new Vector2(r.X + 24, r.Y + 18), Game1.textColor);
            string hint = $"Clique nos tiles para pôr ou tirar da área de {this.GolemName} ({this.area.Count} tiles)";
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
        private static string Name(Act a) => a switch { Act.Water => "regar", Act.Harvest => "colher", Act.Clear => "limpar", Act.Refill => "pegar água", Act.Store => "guardar no baú", _ => a.ToString() };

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
            if (this.data.Net.F < Features.Count)
            {
                // features were added: grow the net with zero weights and pad old demonstrations (no learning lost)
                this.data.Net.ExpandInputs(Features.Count);
                foreach (Demo d in this.data.Demos)
                    for (int i = 0; i < d.X.Count; i++)
                        if (d.X[i].Length < Features.Count) { var f = new float[Features.Count]; Array.Copy(d.X[i], f, d.X[i].Length); d.X[i] = f; }
                this.Monitor.Log($"[DATA] cérebro ampliado para {Features.Count} entradas, sem perder o que aprendeu.", LogLevel.Info);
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
            foreach (string a in new[] { "idle", "walk", "dig", "water", "sit", "idlewater", "walkwater", "waterpartial", "refill", "stuck", "sleepintro", "standintro" })
                foreach (string d in new[] { "south", "east", "north", "west" })
                {
                    string dir = Path.Combine(this.Helper.DirectoryPath, "assets", a, d);
                    if (!Directory.Exists(dir)) continue;
                    var list = new List<(Texture2D, int, float)>();
                    foreach (string file in Directory.GetFiles(dir, "*.png").OrderBy(x => x))
                    {
                        var tex = this.Helper.ModContent.Load<Texture2D>(Path.GetRelativePath(this.Helper.DirectoryPath, file));
                        var px = new Color[tex.Width * tex.Height]; tex.GetData(px);
                        int feet = 0, top = tex.Height, minX = tex.Width, maxX = 0;
                        for (int y = 0; y < tex.Height; y++) for (int x = 0; x < tex.Width; x++)
                            if (px[y * tex.Width + x].A > 0) { feet = Math.Max(feet, y); top = Math.Min(top, y); minX = Math.Min(minX, x); maxX = Math.Max(maxX, x); }
                        list.Add((tex, feet, (minX + maxX) / 2f));
                        this.headRow[tex] = top;
                    }
                    this.frames[$"{a}/{d}"] = list;
                }
            // expression balloons (design/art/pedidos/baloes-expressao.md): 32x32, drawn at 2x above the head
            string bdir = Path.Combine(this.Helper.DirectoryPath, "assets", "baloes");
            if (Directory.Exists(bdir))
                foreach (string file in Directory.GetFiles(bdir, "*.png"))
                    this.balloons[Path.GetFileNameWithoutExtension(file)] = this.Helper.ModContent.Load<Texture2D>(Path.GetRelativePath(this.Helper.DirectoryPath, file));
        }

        // ---------------------------------------------------------------- input
        private void OnButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            if (this.TryNoTouchButton(e)) return;
            if (!Context.IsPlayerFree) return;
            if (Context.IsMainPlayer && e.Button.IsActionButton() && this.data.LoreTutorialStep >= 5 && SDate.Now().DaysSinceStart >= 2 &&
                Game1.currentLocation.NameOrUniqueName == "ScienceHouse" &&
                (this.data.RobinStudyStartedDay == 0 || (!this.data.RobinStudyFinished && SDate.Now().DaysSinceStart - this.data.RobinStudyStartedDay + 1 >= 14)))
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
                    if (!this.editArea) return;
                    if (this.DoneButton().Contains(Game1.getMouseX(true), Game1.getMouseY(true)))
                    {
                        this.ToggleEditArea();
                        Game1.playSound("smallSelect");
                        break;
                    }
                    {
                        // start a drag (user request 2026-12-04, like selecting on the desktop): starting on a tile outside the
                        // area adds the whole rectangle; starting inside removes it. A click without dragging toggles one tile.
                        var t = new Point((int)e.Cursor.Tile.X, (int)e.Cursor.Tile.Y);
                        this.dragStart = t;
                        this.dragAdd = !this.area.Contains(t);
                    }
                    break;
                default: return;
            }
            this.Helper.Input.Suppress(e.Button);
        }

        /// <summary>Test helper for the personal debug mod: blank brain, no demonstrations, no area (name and story kept).</summary>
        internal void ResetBrain()
        {
            this.data = new SaveModel { Net = Mlp.Create(Features.Count, 16, 7), GolemExists = this.exists, GolemName = this.data.GolemName, HousePlaced = this.data.HousePlaced, LoreIntroSeen = this.data.LoreIntroSeen, LoreTutorialStep = this.data.LoreTutorialStep, RobinStudyStartedDay = this.data.RobinStudyStartedDay, RobinStudyFinished = this.data.RobinStudyFinished };
            this.area.Clear();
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
            this.tripVisited.Clear();
            this.unreachableUntil.Clear();
            this.nextStepTick = 0;
            this.teacherHeading = -1;
            this.pending = null; this.pendingScripted = false; this.anim = "idle"; this.actTicksLeft = 0;
            this.refilling = this.spilling = false; this.stuckReason = null;
        }

        /// <param name="exact">Stand on <paramref name="near"/> itself when it is free (the house door); otherwise beside it (beside you).</param>
        private void Spawn(GameLocation loc, Point near, bool exact = false)
        {
            Point at = near;
            if (!exact || !this.Passable(loc, near))
                foreach (Point d in Dirs) { var n = new Point(near.X + d.X, near.Y + d.Y); if (this.Passable(loc, n)) { at = n; break; } }
            this.exists = true; this.data.GolemExists = true; this.golemLoc = loc.NameOrUniqueName;
            this.ResetAction();
            this.pixel = new Vector2(at.X * 64, at.Y * 64);
            this.Monitor.Log("[GOLEM] criado ao seu lado. K para ele te seguir.", LogLevel.Info);
        }

        // ---------------------------------------------------------------- day cycle
        private void OnDayStarted(object sender, DayStartedEventArgs e)
        {
            this.teacherLast = this.teacherPrev = this.golemLast = this.golemPrev = null;
            this.demosToday = this.decisionsToday = this.doubtfulToday = 0;
            this.soilLoc = null; this.water = 0;
            this.introStage = this.introTicks = 0;
            this.inside = this.goingHome = false;
            this.askingHelp = false; this.demoGoal = null;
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
                var sw = System.Diagnostics.Stopwatch.StartNew();
                double acc = Learn.Clone(this.data.Net, this.data.Demos, 30, this.rng);
                this.data.Nights++;
                this.Monitor.Log($"[NOITE] treino com {this.data.Demos.Count} demonstrações em {sw.ElapsedMilliseconds} ms; acerta a escolha do professor em {acc:P0} delas.", LogLevel.Info);
            }
            if (this.bag.Count > 0)
            {
                Chest ch = this.Chests(Game1.getFarm()).Select(p => p.Chest).FirstOrDefault();
                if (ch != null) this.PutInChest(ch);
                this.Monitor.Log(this.bag.Count == 0 ? "[GUARDAR] fim do dia: o que sobrou na bolsa foi para um baú (roteirizado)." : $"[GUARDAR] fim do dia: {this.bag.Count} pilhas continuam com o golem.", LogLevel.Info);
            }
            this.SaveData();
        }

        // ---------------------------------------------------------------- tick
        private void OnUpdateTicked(object sender, UpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady) return;
            // Match the single-player pause check in Game1._update: SMAPI ticks still arrive
            // while the world is stopped when the window loses focus.
            if (!Context.IsMultiplayer && (Game1.paused ||
                (Game1.options.pauseWhenOutOfFocus && !Game1.game1.IsActiveNoOverlay))) return;
            if (this.deferred != null && Game1.activeClickableMenu == null && Context.IsPlayerFree)
            { Action a = this.deferred; this.deferred = null; a(); }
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
                this.water = 0;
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
                if (this.actTicksLeft > 0 || this.pauseTicks > 0) { this.Work(); return true; }   // finish the current action first
                this.ResetAction();
                this.goingHome = true;
                this.homeTries = 0;
                this.Say("sono", 120);
                if (this.water > 0) { this.StartSpill("vai para casa"); }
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
            this.Monitor.Log($"[CASA] {this.GolemName} entrou na casinha. Sai de novo de manhã.", LogLevel.Info);
            return true;
        }

        // ---------------------------------------------------------------- world reads
        private static Dictionary<Vector2, Soil> ReadSoil(GameLocation loc)
        {
            var world = new Dictionary<Vector2, Soil>();
            foreach (var pair in loc.terrainFeatures.Pairs)
                if (pair.Value is HoeDirt dirt)
                    world[pair.Key] = new Soil { HasCrop = dirt.crop != null, Watered = dirt.isWatered(), Ready = dirt.readyForHarvest(), HarvestId = dirt.crop?.indexOfHarvest.Value };
            return world;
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
            if (!ActRisk.TryGetValue(c.Act, out int risk) || risk > TierMaxRisk) return "risco";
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
            Cand best = all.OrderBy(x => Manhattan(x.Tile, this.Tile)).FirstOrDefault();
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
        private float BagFrac() => Math.Min(1f, this.BagItems() / (float)BagCap);

        private static float PlayerBagFrac(Farmer p) => Math.Min(1f, p.Items.Count(i => i != null) / (float)Math.Max(1, p.MaxItems));

        // ---------------------------------------------------------------- capture (Spike 1)
        private void OnInventoryChanged(object sender, InventoryChangedEventArgs e)
        {
            if (!e.IsLocalPlayer) return;
            foreach (Item item in e.Added) this.recentAdds.Add((this.tick, item.ItemId));
            foreach (Item item in e.Removed) this.recentRemoves.Add((this.tick, item.ItemId));
            foreach (ItemStackSizeChange c in e.QuantityChanged)
            {
                if (c.NewSize > c.OldSize) this.recentAdds.Add((this.tick, c.Item.ItemId));
                else if (c.NewSize < c.OldSize) this.recentRemoves.Add((this.tick, c.Item.ItemId));
            }
        }

        private void Capture(Farmer p)
        {
            GameLocation loc = p.currentLocation;
            if (loc == null) return;
            if (p.UsingTool) this.lastToolTick = this.tick;

            bool rebuild = this.soilLoc != loc.NameOrUniqueName;
            Dictionary<Vector2, Soil> before = rebuild ? null : new Dictionary<Vector2, Soil>(this.soil);
            Dictionary<Vector2, string> debrisBefore = rebuild ? null : new Dictionary<Vector2, string>(this.debris);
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

            if (rebuild) { this.soil.Clear(); this.debris.Clear(); this.chestSnap.Clear(); this.soilLoc = loc.NameOrUniqueName; }

            var soilNow = ReadSoil(loc);
            var debrisNow = ReadDebris(loc);
            foreach (var (k, s) in soilNow) this.soil[k] = s;
            foreach (var k in this.soil.Keys.Where(k => !soilNow.ContainsKey(k)).ToList()) this.soil.Remove(k);
            this.debris.Clear(); foreach (var (k, s) in debrisNow) this.debris[k] = s;
            if (before == null) { this.SnapChests(loc); return; }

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

            // clearing weeds and twigs is leisure (user decision 2026-12-04): not learned, so it is not captured

            // storing in a chest: a chest gains an item the player just lost, and the player is next to it
            foreach (var (ctile, chest) in this.Chests(loc))
            {
                var key = new Vector2(ctile.X, ctile.Y);
                var now = ChestCounts(chest);
                if (this.chestSnap.TryGetValue(key, out var was) && Manhattan(p.TilePoint, ctile) <= HandReach)
                    foreach (var (id, qty) in now)
                        if (qty > was.GetValueOrDefault(id) && this.recentRemoves.Any(r => r.Id == id && this.tick - r.Tick <= MatchWindow * 2))
                        {
                            this.RecordDemo(Act.Store, ctile, this.BuildTeacherView(loc, before, debrisBefore, p, canFracBefore));
                            break;
                        }
                this.chestSnap[key] = now;
            }

            this.recentAdds.RemoveAll(a => this.tick - a.Tick > PendingExpiry);
            this.recentRemoves.RemoveAll(a => this.tick - a.Tick > PendingExpiry * 2);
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

        /// <summary>The teacher's viewpoint (condition C6): the world before the action, seen from the teacher.</summary>
        private View BuildTeacherView(GameLocation loc, Dictionary<Vector2, Soil> before, Dictionary<Vector2, string> debrisBefore, Farmer p, float canFrac)
        {
            return this.BuildView(loc, before, debrisBefore, p.TilePoint, this.teacherLast, this.teacherPrev, canFrac, PlayerBagFrac(p), forTeacher: true);
        }

        private void RecordDemo(Act act, Point tile, View v)
        {
            int label = v.Cands.FindIndex(c => c.Act == act && (act == Act.Refill || c.Tile == tile));
            if (act is Act.Water or Act.Harvest) { this.teacherPrev = this.teacherLast; this.teacherLast = tile; }
            if (label < 0)
            {
                // the area grew with this action: rebuild the candidates once so the acted tile is in them
                v = this.BuildView(Game1.getLocationFromName(this.soilLoc), this.soil, this.debris, v.From, v.Last, v.Prev, v.WaterFrac, v.BagFrac, forTeacher: true);
                label = v.Cands.FindIndex(c => c.Act == act && (act == Act.Refill || c.Tile == tile));
            }
            if (label < 0) { this.Monitor.Log($"[DEMO] {Name(act)} em {tile}: sem candidato correspondente (descartada).", LogLevel.Trace); return; }
            this.data.Demos.Add(new Demo { X = Features.Extract(v), Label = label, Act = act.ToString() });
            this.demosToday++;
            if (!this.Has(act))
            {
                this.data.Unlocked.Add(act.ToString());
                this.Say("aprendeu", 120);
                this.Monitor.Log($"[APRENDEU] o golem viu você {Name(act)} e agora pode fazer isso.", LogLevel.Info);
            }
            var recent = this.data.Demos.Skip(Math.Max(0, this.data.Demos.Count - 200)).ToList();
            double acc = Learn.Clone(this.data.Net, recent, 2, this.rng);
            this.Monitor.Log($"[DEMO] {Name(act)} em {tile} ({v.Cands.Count} candidatos). Total: {this.data.Demos.Count}. Acerto recente: {acc:P0}.", LogLevel.Info);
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
            var v = new View { From = from, Last = last, Prev = prev, TimeOfDay = Game1.timeOfDay, WaterFrac = waterFrac, BagFrac = bagFrac };
            bool bagFull = !forTeacher && this.BagItems() >= BagCap;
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
            // clearing weeds and twigs is leisure, not a learned choice: it never enters the net's candidates
            if (loc != null && (forTeacher ? waterFrac < 1f : this.Has(Act.Refill) && this.water < WaterCap))
            {
                Point? w = NearestWaterTile(loc, from);
                if (w.HasValue) v.Cands.Add(new Cand(Act.Refill, w.Value, false, false));
            }
            if (loc != null && (forTeacher ? bagFrac > 0 : this.Has(Act.Store) && this.bag.Count > 0))
                foreach (var (ctile, _) in this.Chests(loc, withStamped: true))
                    v.Cands.Add(new Cand(Act.Store, ctile, false, false));
            return v;
        }

        // ---------------------------------------------------------------- working alone
        private void Work()
        {
            if (this.pauseTicks > 0) { this.pauseTicks--; return; }
            if (this.actTicksLeft > 0)
            {
                if (--this.actTicksLeft == 0)
                {
                    if (this.spilling) this.FinishSpill();
                    else if (this.refilling) this.FinishRefill();
                    else this.Finish();
                }
                return;
            }
            if (this.IsWalking) return;
            if (this.pending != null)
            {
                if (this.refilling) this.StartRefill();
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

            // full-bag fallback (user decision Q4): without having learned to store, it stores only when the bag is full
            if (this.BagItems() >= BagCap && !this.Has(Act.Store))
            {
                var c = this.StoreChest(loc);
                if (c.Chest != null) { this.Begin(new Cand(Act.Store, c.Tile, false, false), loc, scripted: true); return; }
            }

            var world = ReadSoil(loc);
            var deb = ReadDebris(loc);
            View v = this.BuildView(loc, world, deb, this.Tile, this.golemLast, this.golemPrev, this.water / (float)WaterCap, this.BagFrac(), forTeacher: false);
            v.Cands.RemoveAll(c => !Features.Needed(c, v) || this.OnWalkCooldown(c.Act, c.Tile));
            // the risk lock and the stamp, before the net: the brain only chooses among what passes
            bool wantedStore = v.Cands.Any(c => c.Act == Act.Store);
            if (this.ApplyLock(v.Cands, loc) && wantedStore && !v.Cands.Any(c => c.Act == Act.Store)) this.SayQuiet("nao-mexa", 90, 600);

            // a refill alone is not work: with nothing to water, it would only go fill up
            bool hasWork = v.Cands.Any(c => c.Act is Act.Water or Act.Harvest or Act.Store);
            bool dryTiles = this.Has(Act.Water) && world.Any(kv => !kv.Value.Watered && this.InWork(new Point((int)kv.Key.X, (int)kv.Key.Y)));
            if (!hasWork && !(dryTiles && v.Cands.Any(c => c.Act == Act.Refill)))
            {
                if (this.StuckCheck(loc, world, dryTiles)) return;
                if (this.Leisure(loc, deb)) return;
                // the end of leisure: what it picked up on its own it also puts away on its own, before resting
                if (this.bag.Count > 0)
                {
                    var c = this.StoreChest(loc);
                    if (c.Chest != null)
                    {
                        this.Monitor.Log($"[LAZER] acabou o lazer; leva o que juntou ({this.bag.Sum(i => i.Stack)} itens) para o baú em {c.Tile}.", LogLevel.Trace);
                        this.Begin(new Cand(Act.Store, c.Tile, false, false), loc, scripted: true);
                        return;
                    }
                }
                if (this.water > 0) { this.StartSpill("vai sentar"); return; }
                if (this.anim != "sit") this.SayQuiet("sono", 90, 1800);
                this.anim = "sit";
                return;
            }

            var xs = Features.Extract(v);
            double[] p = (this.testActionNet ?? this.data.Net).Probs(xs, Temperature, MinP);
            var sorted = p.OrderByDescending(x => x).ToArray();
            double doubt = sorted.Length < 2 ? 0 : 1 - (sorted[0] - sorted[1]);
            double u = this.rng.NextDouble(), acc = 0; int pick = p.Length - 1;
            for (int i = 0; i < p.Length; i++) { acc += p[i]; if (acc > u) { pick = i; break; } }
            this.decisionsToday++;
            if (doubt > DoubtEmote) { this.doubtfulToday++; this.Say("pensativo", 60); this.pauseTicks = (int)(doubt * 60); }
            this.Monitor.Log($"[DECIDE] {Name(v.Cands[pick].Act)} {v.Cands[pick].Tile} entre {v.Cands.Count} (p={p[pick]:F2}, dúvida={doubt:F2}, água={this.water}, bolsa={this.bag.Count}).", LogLevel.Trace);
            this.Begin(v.Cands[pick], loc, scripted: false);
        }

        /// <summary>
        /// Leisure (user decision 2026-12-04): once every chore in the area is done, the golem notices a weed or a twig
        /// nearby, inside or outside its area, and decides to clear it. Not learned and not scored by the net.
        /// </summary>
        private bool Leisure(GameLocation loc, Dictionary<Vector2, string> deb)
        {
            if (this.BagItems() >= BagCap || deb.Count == 0) return false;
            var near = deb.Keys.Select(k => new Point((int)k.X, (int)k.Y))
                .Where(t => Manhattan(t, this.Tile) <= LeisureRadius && !this.OnWalkCooldown(Act.Clear, t) && this.Locked(new Cand(Act.Clear, t, false, false), loc) == null)
                .OrderBy(t => Manhattan(t, this.Tile)).Take(3).ToList();
            if (near.Count == 0) return false;
            Point pick = near[this.rng.Next(near.Count)];
            this.Monitor.Log($"[LAZER] terminou os afazeres; viu {(deb[new Vector2(pick.X, pick.Y)] switch { "twig" => "um galho", "stone" => "uma pedrinha", _ => "uma erva" })} em {pick} e resolveu tirar.", LogLevel.Trace);
            this.Begin(new Cand(Act.Clear, pick, false, false), loc, scripted: true);
            return true;
        }

        /// <summary>Travado: there is work, but a resolvable problem hides it (no water reachable, no chest with a full bag).</summary>
        private bool StuckCheck(GameLocation loc, Dictionary<Vector2, Soil> world, bool dryTiles)
        {
            string reason = null;
            if (dryTiles && this.water == 0 && (!this.Has(Act.Refill) || NearestWaterTile(loc, this.Tile) == null) && !this.PathToWater(loc, dryRun: true))
                reason = "sem água";
            bool ripe = this.Has(Act.Harvest) && world.Any(kv => kv.Value.Ready && this.InWork(new Point((int)kv.Key.X, (int)kv.Key.Y)));
            if (reason == null && this.BagItems() >= BagCap && ripe && !this.Chests(loc).Any())
                reason = "sem baú";
            // there are chests, but it could not reach any of them lately: hands and bag full, nowhere to put it
            if (reason == null && this.BagItems() >= BagCap && ripe && this.Chests(loc).All(x => this.OnWalkCooldown(Act.Store, x.Tile)))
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
            this.pending = c; this.pendingScripted = scripted;
            // the stone golem carries water in cupped hands: anything else that needs the hands spills it first
            if (c.Act is Act.Harvest or Act.Clear or Act.Store && this.water > 0) { this.StartSpill($"vai {Name(c.Act)}"); return; }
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
            this.refilling = false; this.water = WaterCap; this.anim = "idle";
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
            this.FaceTowards(this.pending.Tile);
            this.anim = this.pending.Act == Act.Water ? (this.water > 1 ? "waterpartial" : "water") : "dig";   // harvest, clear and store use the hands
            this.animTick = 0;
            this.actTicksLeft = ActFrames * FrameTicks;
            var at = new Vector2(this.pending.Tile.X, this.pending.Tile.Y);
            if (this.pending.Act == Act.Water) loc?.playSound("wateringCan", at);      // the watering can's pour
            else if (this.pending.Act == Act.Store) loc?.playSound("openChest", at);   // the chest opening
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
                    if (!this.TryGetWaterTarget(loc, c.Tile, out HoeDirt waterTarget)) return;
                    waterTarget.state.Value = HoeDirt.watered;
                    this.water--;
                    this.golemPrev = this.golemLast; this.golemLast = c.Tile;
                    break;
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
                    if (!loc.objects.TryGetValue(v, out SObject o) || DebrisKind(o) is not string kind) return;
                    loc.objects.Remove(v);
                    // the game's own breaking sounds, at the tile (user request 2026-12-04)
                    loc.playSound(kind switch { "weeds" => "cut", "twig" => "axchop", _ => "hammer" }, v);
                    // what the golem picks up (user decisions 2026-12-04): a twig gives wood and a stone gives stone,
                    // into the bag and later a chest; weeds give nothing
                    if (kind == "twig") this.AddToBag(ItemRegistry.Create("(O)388"));
                    else if (kind == "stone") this.AddToBag(ItemRegistry.Create("(O)390"));
                    break;
                case Act.Store:
                    Chest ch = this.Chests(loc).Where(x => x.Tile == c.Tile).Select(x => x.Chest).FirstOrDefault();
                    if (ch == null) return;
                    int before = this.bag.Count;
                    this.PutInChest(ch);
                    this.Monitor.Log($"[GUARDAR] guardou {before - this.bag.Count} pilhas no baú em {c.Tile}.", LogLevel.Info);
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

        private void PutInChest(Chest ch)
        {
            for (int i = this.bag.Count - 1; i >= 0; i--)
            {
                Item left = ch.addItem(this.bag[i]);
                if (left == null) this.bag.RemoveAt(i); else this.bag[i] = left;
            }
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
                        if (this.helpTries < this.config.ExtraTriesBeforeHelp && this.TryAgain(loc, at, target)) return;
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
                    this.walkGoal = null;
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
            if (!this.Passable(loc, tile)) return Tl.Block;
            if (loc.terrainFeatures.TryGetValue(new Vector2(tile.X, tile.Y), out TerrainFeature feature))
            {
                if (feature is Flooring) return Tl.Path;
                if (feature is HoeDirt) return Tl.Crop;
            }
            return Tl.Grass;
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
            var access = this.FindWalkAccess(this.Tile, goal, stopDistance, tile => this.Passable(loc, tile));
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
            this.nextStepTick = this.tick + 90;
            this.Monitor.Log("[PASSO] O golem deixou o alvo de lado por enquanto.", LogLevel.Debug);
        }

        /// <summary>Felt lost, but tries again before asking for help: from where it is, with a fresh budget and forgetting where it went.
        /// Only the aim and the budget change; the net still picks every step.</summary>
        private bool TryAgain(GameLocation loc, Point at, Point target)
        {
            this.helpTries++;
            if (this.FindWalkAccess(at, target, 0, tile => this.Passable(loc, tile)) is not { } reachable) return false;
            if (this.activeTrail != null) { this.activeTrail.Fails++; this.activeTrail = null; this.trailFor = null; }
            this.repeatedSteps = 0;
            this.tripVisited.Clear();
            this.bestWalkDistance = Manhattan(at, target);
            // a short try (user 2026-12-08: "um pouquinho, não muito"): the steps along the fence plus the way from there
            this.walkBudget = reachable.Cost + this.config.FeelSteps;
            // this time it puts a hand on the fence and walks along it (2026-12-08: lost 2 tiles from the place, the gate one
            // tile down; simulator essay 4: "feel, then ask" solved it). Only the aim changes; the net still picks each step.
            this.feelSteps = this.config.FeelSteps; this.feelTouching = false;
            this.feelHand = ClockwiseTowards(at, target); this.feelStartDistance = Manhattan(at, target);
            this.SayQuiet("confuso", 90, 240);
            this.nextStepTick = this.tick + 30;
            this.Monitor.Log($"[PASSO] {this.GolemName} se sentiu perdido em {at}; tenta de novo ({this.helpTries}/{this.config.ExtraTriesBeforeHelp}) antes de pedir ajuda.", LogLevel.Info);
            return true;
        }

        /// <summary>Where it aims while feeling the fence: straight at the place until it touches a fence, then the next tile with
        /// its right hand on the fence; it lets go once it is closer than when it started and the way to the place is free.</summary>
        private Point FeelAim(GameLocation loc, Point at, Point target)
        {
            this.feelSteps--;
            bool Free(Point t) => this.Passable(loc, t);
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
            var clean = new List<Point>();
            foreach (Point t in this.demoPath.Append(goal))
            {
                int k = clean.IndexOf(t);
                if (k >= 0) clean.RemoveRange(k + 1, clean.Count - k - 1); else clean.Add(t);
            }
            this.demoGoal = null;
            if (clean.Count >= 2)
            {
                this.trails.RemoveAll(t => t.Loc == this.golemLoc && t.Pts[0] == clean[0] && t.Pts[^1] == clean[^1]);
                this.trails.Insert(0, new Trail { Loc = this.golemLoc, Pts = clean });
                if (this.trails.Count > 6) this.trails.RemoveAt(this.trails.Count - 1);
                this.SaveData();
            }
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
                Vector2 c = Game1.GlobalToLocal(Game1.viewport, new Vector2((int)Game1.currentCursorTile.X * 64, (int)Game1.currentCursorTile.Y * 64));
                var hr = new Rectangle((int)c.X, (int)c.Y, 64, 64);
                foreach (var edge in new[] { new Rectangle(hr.X, hr.Y, 64, 2), new Rectangle(hr.X, hr.Bottom - 2, 64, 2), new Rectangle(hr.X, hr.Y, 2, 64), new Rectangle(hr.Right - 2, hr.Y, 2, 64) })
                    b.Draw(Game1.staminaRect, edge, null, new Color(0x2E, 0x2C, 0x3A), 0f, Vector2.Zero, SpriteEffects.None, 0.0003f);
                // the selection rectangle while dragging: green adds, red removes
                if (this.dragStart != null)
                {
                    Rectangle dr = this.DragRect();
                    Vector2 s = Game1.GlobalToLocal(Game1.viewport, new Vector2(dr.X * 64, dr.Y * 64));
                    var sr = new Rectangle((int)s.X, (int)s.Y, dr.Width * 64, dr.Height * 64);
                    Color tint = this.dragAdd ? new Color(0x7F, 0xC8, 0x6A) : new Color(0xD9, 0x5B, 0x4A);
                    b.Draw(Game1.staminaRect, sr, null, tint * 0.35f, 0f, Vector2.Zero, SpriteEffects.None, 0.0004f);
                    foreach (var edge in new[] { new Rectangle(sr.X, sr.Y, sr.Width, 3), new Rectangle(sr.X, sr.Bottom - 3, sr.Width, 3), new Rectangle(sr.X, sr.Y, 3, sr.Height), new Rectangle(sr.Right - 3, sr.Y, 3, sr.Height) })
                        b.Draw(Game1.staminaRect, edge, null, tint, 0f, Vector2.Zero, SpriteEffects.None, 0.0005f);
                }
            }

            string key = this.anim;
            if (this.water > 0 && key == "idle") key = "idlewater";
            if (this.water > 0 && key == "walk") key = "walkwater";
            string dir = key is "sit" or "sleepintro" or "standintro" ? "south" : this.facing;
            var flip = SpriteEffects.None;
            if (!this.frames.ContainsKey($"{key}/{dir}") && dir == "west" && this.frames.ContainsKey($"{key}/east")) { dir = "east"; flip = SpriteEffects.FlipHorizontally; }
            if (!this.frames.TryGetValue($"{key}/{dir}", out var list) || list.Count == 0)
                if (!this.frames.TryGetValue($"idle/{this.facing}", out list) || list.Count == 0) return;
            int frame = key switch
            {
                "sleepintro" => this.introStage == 1 ? 1 + this.animTick / 12 % Math.Min(9, list.Count - 1) : Math.Min(list.Count - 1, 10 + this.introTicks / 8),
                "standintro" => Math.Min(list.Count - 1, this.introTicks / FrameTicks),
                "water" or "waterpartial" or "dig" or "refill" => Math.Min(list.Count - 1, this.animTick / FrameTicks),
                "stuck" => Math.Min(list.Count - 1, this.animTick / (FrameTicks * 2)),
                "walk" or "walkwater" => this.animTick / FrameTicks % list.Count,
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
                $"  área: {this.area.Count} tiles; água nas mãos: {this.water}/{WaterCap}; bolsa: {this.BagItems()}/{BagCap} itens ({this.bag.Count} pilhas)\n" +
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
