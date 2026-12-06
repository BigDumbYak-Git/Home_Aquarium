using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Objects;

namespace HomeAquarium.Features
{
    /// <summary>
    /// Right-click (action button) handlers for our furniture. Vanilla only opens catalogues
    /// and similar by hardcoded IDs (DECISIONS D7), so we handle our own.
    /// </summary>
    internal sealed class FurnitureClicks
    {
        private readonly IModHelper helper;
        private readonly Dictionary<string, Action<Furniture>> handlers = new();

        public FurnitureClicks(IModHelper helper)
        {
            this.helper = helper;
            helper.Events.Input.ButtonPressed += this.OnButtonPressed;
        }

        /// <summary>Run <paramref name="handler"/> when the player uses furniture with this qualified item ID.</summary>
        public void Register(string qualifiedItemId, Action<Furniture> handler)
        {
            this.handlers[qualifiedItemId] = handler;
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.CanPlayerMove || !e.Button.IsActionButton() || Game1.currentLocation is null)
                return;

            var clicked = new Rectangle((int)e.Cursor.GrabTile.X * Game1.tileSize, (int)e.Cursor.GrabTile.Y * Game1.tileSize, Game1.tileSize, Game1.tileSize);
            foreach (Furniture furniture in Game1.currentLocation.furniture)
            {
                if (!this.handlers.TryGetValue(furniture.QualifiedItemId, out Action<Furniture>? handler))
                    continue;

                // Footprint plus the sprite drawn above it, so clicking the top half works too.
                Rectangle box = furniture.GetBoundingBox();
                int spriteHeight = furniture.sourceRect.Height * Game1.pixelZoom;
                var area = new Rectangle(box.X, box.Bottom - spriteHeight, box.Width, spriteHeight);
                if (!area.Intersects(clicked) || !Utility.withinRadiusOfPlayer(box.Center.X, box.Center.Y, 1, Game1.player))
                    continue;

                this.helper.Input.Suppress(e.Button);
                handler(furniture);
                return;
            }
        }
    }
}
