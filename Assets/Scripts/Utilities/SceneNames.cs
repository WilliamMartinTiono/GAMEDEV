namespace Lexoria.Utilities
{
    /// <summary>Scene names as they appear in Build Settings.</summary>
    public static class SceneNames
    {
        public const string Loading = "Loading";
        public const string MainMenu = "MainMenu";
        public const string ChapterSelect = "ChapterSelect";
        public const string Battle = "Battle";
        public const string Victory = "Victory";
        public const string GameOver = "GameOver";
        public const string Settings = "Settings";
        public const string Dictionary = "Dictionary";
        public const string Credits = "Credits";

        public static readonly string[] All =
        {
            Loading,
            MainMenu,
            ChapterSelect,
            Battle,
            Victory,
            GameOver,
            Settings,
            Dictionary,
            Credits
        };
    }

    /// <summary>Sorting layer, tag and layer names created by the project builder.</summary>
    public static class ProjectLayers
    {
        public const string SortBackground = "Background";
        public const string SortCharacters = "Characters";
        public const string SortBoard = "Board";
        public const string SortEffects = "Effects";
        public const string SortUI = "UI";

        public static readonly string[] SortingLayers = { SortBackground, SortCharacters, SortBoard, SortEffects, SortUI };

        public const string TagHero = "Hero";
        public const string TagCompanion = "Companion";
        public const string TagEnemy = "Enemy";
        public const string TagBoard = "Board";
        public const string TagManagers = "Managers";

        public static readonly string[] Tags = { TagHero, TagCompanion, TagEnemy, TagBoard, TagManagers };

        public const string LayerCharacters = "Characters";
        public const string LayerBoard = "Board";

        public static readonly string[] Layers = { LayerCharacters, LayerBoard };
    }
}
