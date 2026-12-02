// PROTOTYPE - NOT FOR PRODUCTION
// Question: How big does a PixelLab golem sprite look next to the farmer in the real game?
// Date: 2026-12-02
//
// Press J (with the player free) to toggle the comparison. It draws, with feet on the farmer's feet line:
//   left of the farmer: the PixelLab frame as it is, at the game's 4x scale;
//   right of the farmer: the target 16x32 frame (outline) with the same golem at 2x (half) inside it.
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace GolemancySpriteScale
{
    public sealed class ModEntry : Mod
    {
        private const string SpritePath = "assets/golem_stone_pixellab_south_64x64.png";
        private Texture2D sprite;
        private Rectangle visible;   // non-transparent box inside the frame
        private bool on;

        public override void Entry(IModHelper helper)
        {
            helper.Events.GameLoop.GameLaunched += (_, _) => this.Load();
            helper.Events.Input.ButtonPressed += (_, e) =>
            {
                if (e.Button == SButton.J && Context.IsPlayerFree)
                {
                    this.on = !this.on;
                    this.Helper.Input.Suppress(e.Button);
                    this.Monitor.Log($"[SCALE] comparison {(this.on ? "on" : "off")}; sprite {this.sprite?.Width}x{this.sprite?.Height}, visible {this.visible.Width}x{this.visible.Height}", LogLevel.Info);
                }
            };
            helper.Events.Display.RenderedWorld += (_, e) => { if (this.on) this.Draw(e.SpriteBatch); };
            this.Monitor.Log("Sprite scale test ready. Press J in the world to toggle.", LogLevel.Info);
        }

        private void Load()
        {
            this.sprite = this.Helper.ModContent.Load<Texture2D>(SpritePath);
            var px = new Color[this.sprite.Width * this.sprite.Height];
            this.sprite.GetData(px);
            int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
            for (int y = 0; y < this.sprite.Height; y++)
                for (int x = 0; x < this.sprite.Width; x++)
                    if (px[y * this.sprite.Width + x].A > 0)
                    {
                        minX = Math.Min(minX, x); maxX = Math.Max(maxX, x);
                        minY = Math.Min(minY, y); maxY = Math.Max(maxY, y);
                    }
            this.visible = new Rectangle(minX, minY, maxX - minX + 1, maxY - minY + 1);
            this.Monitor.Log($"[SCALE] loaded {SpritePath}: {this.sprite.Width}x{this.sprite.Height}, visible golem {this.visible.Width}x{this.visible.Height}", LogLevel.Info);
        }

        private void Draw(SpriteBatch b)
        {
            if (this.sprite == null || Game1.player == null)
                return;
            Rectangle bb = Game1.player.GetBoundingBox();
            float feetY = bb.Bottom;   // world pixels

            // 1) PixelLab frame as it is, 4x, left of the farmer
            float s = 4f;
            float w = this.visible.Width * s, h = this.visible.Height * s;
            var left = new Vector2(bb.Left - 24 - w, feetY - h);
            b.Draw(this.sprite, Game1.GlobalToLocal(Game1.viewport, left), this.visible, Color.White, 0f, Vector2.Zero, s, SpriteEffects.None, 1f);
            this.Label(b, $"PixelLab {this.visible.Width}x{this.visible.Height} (4x)", left);

            // 2) the 16x32 target frame (64x128 on screen), right of the farmer, with the golem at 2x inside
            var frame = new Rectangle(bb.Right + 24, (int)feetY - 128, 64, 128);
            this.Outline(b, frame, Color.Yellow);
            float s2 = 2f;
            float w2 = this.visible.Width * s2, h2 = this.visible.Height * s2;
            var inside = new Vector2(frame.Center.X - w2 / 2f, feetY - h2);
            b.Draw(this.sprite, Game1.GlobalToLocal(Game1.viewport, inside), this.visible, Color.White, 0f, Vector2.Zero, s2, SpriteEffects.None, 1f);
            this.Label(b, "quadro 16x32 (golem a 2x)", new Vector2(frame.X, frame.Y));
        }

        private void Outline(SpriteBatch b, Rectangle world, Color c)
        {
            Vector2 p = Game1.GlobalToLocal(Game1.viewport, new Vector2(world.X, world.Y));
            var r = new Rectangle((int)p.X, (int)p.Y, world.Width, world.Height);
            b.Draw(Game1.staminaRect, new Rectangle(r.X, r.Y, r.Width, 2), c);
            b.Draw(Game1.staminaRect, new Rectangle(r.X, r.Bottom - 2, r.Width, 2), c);
            b.Draw(Game1.staminaRect, new Rectangle(r.X, r.Y, 2, r.Height), c);
            b.Draw(Game1.staminaRect, new Rectangle(r.Right - 2, r.Y, 2, r.Height), c);
        }

        private void Label(SpriteBatch b, string text, Vector2 worldTopLeft)
        {
            Vector2 p = Game1.GlobalToLocal(Game1.viewport, worldTopLeft) + new Vector2(0, -28);
            b.DrawString(Game1.smallFont, text, p + new Vector2(2, 2), Color.Black * 0.6f);
            b.DrawString(Game1.smallFont, text, p, Color.White);
        }
    }
}
