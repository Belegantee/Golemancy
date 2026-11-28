// PROTOTYPE - NOT FOR PRODUCTION
// Question: Can a non-Farmer golem water soil and harvest crops (correct item, quality, regrow)
// through vanilla code paths, without Harmony?
// Date: 2026-11-28
//
// Watering: set HoeDirt.state to HoeDirt.watered, as the watering can does.
// Harvesting: call Crop.harvest with a "junimo" that is really the golem's hands. Crop.harvest hands
// each item to JunimoHarvester.tryToAddItemToHut (virtual), which we override to fill the golem's bag.
// The hands object is never added to any location. Then, like vanilla, destroyCrop when harvest says so.
// Keys (only when the player is free): J act on the tile under the cursor, N ripen crops here (debug),
// B give the golem's bag to you, P report.
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Characters;
using StardewValley.TerrainFeatures;
using Microsoft.Xna.Framework;

namespace GolemancyToolBodySpike
{
    /// <summary>The golem's hands as far as Crop.harvest is concerned. Never placed in the world.</summary>
    internal sealed class GolemHands : JunimoHarvester
    {
        public readonly List<Item> Got = new();
        public override void tryToAddItemToHut(Item i) => this.Got.Add(i);
    }

    public sealed class ModEntry : Mod
    {
        private readonly List<Item> bag = new();
        private GolemHands hands;
        private int watered, harvests, harvestErrors, sideEffects;

        public override void Entry(IModHelper helper)
        {
            helper.Events.Input.ButtonPressed += this.OnButtonPressed;
            this.Monitor.Log("Tool-body spike ready. J act on cursor tile, N ripen crops here, B take the golem's bag, P report.", LogLevel.Info);
        }

        private void OnButtonPressed(object sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady || !Context.IsPlayerFree)
                return;
            GameLocation loc = Game1.player.currentLocation;
            switch (e.Button)
            {
                case SButton.J:
                    this.Helper.Input.Suppress(e.Button);
                    this.Act(loc, e.Cursor.Tile);
                    break;
                case SButton.N:
                    this.Helper.Input.Suppress(e.Button);
                    int n = 0;
                    foreach (var pair in loc.terrainFeatures.Pairs)
                        if (pair.Value is HoeDirt d && d.crop != null && !d.readyForHarvest()) { d.crop.growCompletely(); n++; }
                    this.Monitor.Log($"[DEBUG] Ripened {n} crops in {loc.NameOrUniqueName}.", LogLevel.Info);
                    break;
                case SButton.B:
                    this.Helper.Input.Suppress(e.Button);
                    int given = 0;
                    foreach (Item i in this.bag.ToList())
                    {
                        if (Game1.player.addItemToInventoryBool(i)) { this.bag.Remove(i); given += i.Stack; }
                    }
                    this.Monitor.Log($"Gave {given} items from the golem's bag to the player; {this.bag.Count} stacks left in the bag.", LogLevel.Info);
                    break;
                case SButton.P:
                    this.Helper.Input.Suppress(e.Button);
                    string items = string.Join(", ", this.bag.GroupBy(i => (i.QualifiedItemId, i.Quality)).Select(g => $"{g.Key.QualifiedItemId} q{g.Key.Quality} x{g.Sum(i => i.Stack)}"));
                    this.Monitor.Log($"\n===== TOOL-BODY SPIKE SUMMARY =====\n  watered {this.watered}, harvests {this.harvests}, harvest errors {this.harvestErrors}, harvests with player side effects {this.sideEffects}\n  bag: {(items.Length == 0 ? "(empty)" : items)}\n", LogLevel.Alert);
                    break;
            }
        }

        private void Act(GameLocation loc, Vector2 tile)
        {
            if (!loc.terrainFeatures.TryGetValue(tile, out TerrainFeature tf) || tf is not HoeDirt dirt)
            {
                this.Monitor.Log($"[ACT] {tile}: no tilled soil here.", LogLevel.Info);
                return;
            }

            if (dirt.crop != null && dirt.readyForHarvest())
            {
                this.Harvest(loc, tile, dirt);
                return;
            }

            if (!dirt.isWatered())
            {
                dirt.state.Value = HoeDirt.watered;
                this.watered++;
                this.Monitor.Log($"[WATER] {tile}: state={dirt.state.Value}, isWatered={dirt.isWatered()}.", LogLevel.Info);
            }
            else
                this.Monitor.Log($"[ACT] {tile}: already watered, nothing to harvest.", LogLevel.Info);
        }

        private void Harvest(GameLocation loc, Vector2 tile, HoeDirt dirt)
        {
            Farmer p = Game1.player;
            Crop crop = dirt.crop;
            string harvestId = crop.indexOfHarvest.Value;
            bool regrows = crop.RegrowsAfterHarvest();
            int xpBefore = p.experiencePoints[0];
            int invBefore = p.Items.Where(i => i != null).Sum(i => i.Stack);
            int debrisBefore = loc.debris.Count;

            this.hands ??= new GolemHands();
            this.hands.currentLocation = loc;
            this.hands.Position = tile * 64f;
            this.hands.Got.Clear();
            try
            {
                bool remove = crop.harvest((int)tile.X, (int)tile.Y, dirt, this.hands, false);
                if (remove)
                    dirt.destroyCrop(false);
                this.harvests++;
                this.bag.AddRange(this.hands.Got);

                int xp = p.experiencePoints[0] - xpBefore;
                int inv = p.Items.Where(i => i != null).Sum(i => i.Stack) - invBefore;
                int debris = loc.debris.Count - debrisBefore;
                if (xp != 0 || inv != 0 || debris != 0)
                    this.sideEffects++;
                string got = string.Join(", ", this.hands.Got.Select(i => $"{i.QualifiedItemId} q{i.Quality} x{i.Stack}"));
                string after = dirt.crop == null ? "crop removed" : $"crop stays: phase={dirt.crop.currentPhase.Value} fullyGrown={dirt.crop.fullyGrown.Value} dayOfPhase={dirt.crop.dayOfCurrentPhase.Value} ready={dirt.readyForHarvest()}";
                this.Monitor.Log($"[HARVEST] {tile} {harvestId} regrows={regrows} returned remove={remove} -> got [{got}]; {after}; " +
                    $"player farming xp {xp:+0;-0;0}, player inventory {inv:+0;-0;0}, debris on ground {debris:+0;-0;0}, soil watered={dirt.isWatered()}.", LogLevel.Info);
            }
            catch (Exception ex)
            {
                this.harvestErrors++;
                this.Monitor.Log($"[HARVEST] {tile} FAILED: {ex}", LogLevel.Error);
            }
        }
    }
}
