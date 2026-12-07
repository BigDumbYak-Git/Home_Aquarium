namespace HomeAquarium
{
    /// <summary>
    /// Every ID shared between the C# mod and the [CP] pack lives here.
    /// The CP pack hardcodes the same strings (it does not use {{ModId}}, because
    /// that token would give the CP pack's own ID, not this one). If you rename
    /// anything, search both projects for the old string.
    /// </summary>
    internal static class Ids
    {
        public const string Prefix = "BigDumbYak.HomeAquarium";

        /// <summary>Data/Buildings key.</summary>
        public const string Building = Prefix;

        /// <summary>Mail flag that makes the building appear in Robin's menu.</summary>
        public const string UnlockedFlag = Prefix + "_Unlocked";

        /// <summary>Touch action placed on stair tiles: "TouchAction BigDumbYak.HomeAquarium_Stairs X Y".</summary>
        public const string StairsTouchAction = Prefix + "_Stairs";

        /// <summary>Data/Furniture key of the Aquarium Catalogue (F05).</summary>
        public const string Catalogue = Prefix + "_Catalogue";

        /// <summary>Qualified item ID of the Aquarium Catalogue.</summary>
        public const string CatalogueQualified = "(F)" + Catalogue;

        /// <summary>Data/Shops key opened by the catalogue. Also the Data/Mail key of the catalogue letter.</summary>
        public const string CatalogueShop = Prefix + "_Catalogue";

        /// <summary>Data/Furniture key of the fish-tracking computer (F06).</summary>
        public const string FishComputer = Prefix + "_FishComputer";

        /// <summary>Qualified item ID of the fish-tracking computer.</summary>
        public const string FishComputerQualified = "(F)" + FishComputer;

        /// <summary>F09 questline: Willy's letter, the Fish Shop cutscene, the special order and Robin's letter.</summary>
        public const string WillyLetter = Prefix + "_WillyLetter";
        public const string WillyEvent = Prefix + "_WillyIntro";
        public const string FishSurveyOrder = Prefix + "_FishSurvey";
        public const string RobinLetter = Prefix + "_RobinLetter";
        /// <summary>Sent a week after the survey expires; reading it restarts the order.</summary>
        public const string WillyRetryLetter = Prefix + "_WillyRetry";

        /// <summary>Game state query used by the trophy unlocks (F07): "BigDumbYak.HomeAquarium_SPECIES_CAUGHT_PERCENT 25".</summary>
        public const string SpeciesCaughtPercentQuery = Prefix + "_SPECIES_CAUGHT_PERCENT";

        /// <summary>Trophy percentages (F07), matching the bronze/silver/gold/iridium shop entries in content.json.</summary>
        public static readonly int[] TrophyPercents = { 25, 50, 75, 100 };

        /// <summary>Data/Furniture keys of the fish tanks (F03), smallest first.</summary>
        public static readonly string[] Tanks =
        {
            Prefix + "_SmallTank", Prefix + "_MediumTank", Prefix + "_LargeTank", Prefix + "_WideTank", Prefix + "_GrandTank"
        };
    }
}
