using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Objects;

namespace HomeAquarium.Features
{
    /// <summary>
    /// F05: right-clicking the Aquarium Catalogue opens its Data/Shops entry.
    /// Vanilla opens catalogues by hardcoded furniture ID (DECISIONS D7), so ours needs this.
    /// </summary>
    internal sealed class Catalogue
    {
        private readonly IModHelper helper;
        private readonly IMonitor monitor;

        public Catalogue(IModHelper helper, IMonitor monitor)
        {
            this.helper = helper;
            this.monitor = monitor;
            helper.Events.Input.ButtonPressed += this.OnButtonPressed;
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.CanPlayerMove || !e.Button.IsActionButton())
                return;

            Furniture? catalogue = FindAt(Game1.currentLocation, e.Cursor.GrabTile);
            if (catalogue is null)
                return;

            this.helper.Input.Suppress(e.Button);
            if (!Utility.TryOpenShopMenu(Ids.CatalogueShop, Game1.currentLocation, forceOpen: true))
                this.monitor.Log($"Couldn't open shop '{Ids.CatalogueShop}'. Is it in Data/Shops? Try: patch export Data/Shops", LogLevel.Warn);
        }

        /// <summary>The catalogue whose footprint or sprite covers this tile, if the player is close enough to use it.</summary>
        private static Furniture? FindAt(GameLocation? location, Vector2 tile)
        {
            if (location is null)
                return null;

            var clicked = new Rectangle((int)tile.X * Game1.tileSize, (int)tile.Y * Game1.tileSize, Game1.tileSize, Game1.tileSize);
            foreach (Furniture furniture in location.furniture)
            {
                if (furniture.QualifiedItemId != Ids.CatalogueQualified)
                    continue;

                // Footprint plus the sprite drawn above it, so clicking the top half works too.
                Rectangle box = furniture.GetBoundingBox();
                int spriteHeight = furniture.sourceRect.Height * Game1.pixelZoom;
                var area = new Rectangle(box.X, box.Bottom - spriteHeight, box.Width, spriteHeight);

                if (area.Intersects(clicked) && Utility.withinRadiusOfPlayer(box.Center.X, box.Center.Y, 1, Game1.player))
                    return furniture;
            }
            return null;
        }
    }
}
