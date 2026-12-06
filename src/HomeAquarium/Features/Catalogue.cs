using StardewModdingAPI;
using StardewValley;

namespace HomeAquarium.Features
{
    /// <summary>F05: right-clicking the Aquarium Catalogue opens its Data/Shops entry.</summary>
    internal static class Catalogue
    {
        public static void Register(FurnitureClicks clicks, IMonitor monitor)
        {
            clicks.Register(Ids.CatalogueQualified, _ =>
            {
                if (!Utility.TryOpenShopMenu(Ids.CatalogueShop, Game1.currentLocation, forceOpen: true))
                    monitor.Log($"Couldn't open shop '{Ids.CatalogueShop}'. Is it in Data/Shops? Try: patch export Data/Shops", LogLevel.Warn);
            });
        }
    }
}
