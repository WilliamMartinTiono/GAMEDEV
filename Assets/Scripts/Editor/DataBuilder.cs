using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lexoria.Battle;
using Lexoria.Characters;
using Lexoria.Managers;
using Lexoria.Puzzle;
using UnityEditor;
using UnityEngine;

namespace Lexoria.EditorTools
{
    internal static class ProjectPaths
    {
        public const string SoRoot = "Assets/ScriptableObjects";
        public const string Characters = SoRoot + "/Characters";
        public const string Skills = SoRoot + "/Skills";
        public const string Items = SoRoot + "/Items";
        public const string Enemies = SoRoot + "/Enemies";
        public const string Battles = SoRoot + "/Battles";
        public const string Chapters = SoRoot + "/Chapters";
        public const string Tiles = SoRoot + "/Tiles";
        public const string WordDatabase = SoRoot + "/WordDatabase.asset";
        public const string GameDatabase = "Assets/Resources/GameDatabase.asset";
        public const string DictionaryText = "Assets/Resources/Dictionary/words.txt";
        public const string CategoryFolder = "Assets/Data/Categories";

        public const string ArtCharacters = "Assets/Art/Characters/Aset Utama";
        public const string HeartBar = "Assets/Art/UI/Aset Utama/Heart Bar.png";

        public const string Prefabs = "Assets/Prefabs";
        public const string Scenes = "Assets/Scenes";

        public static readonly string[] ChapterFolders =
        {
            "Chapter 1 - The Lost Forest",
            "Chapter 2 - The Forgotten Kingdom",
            "Chapter 3 - The Valley of Life",
            "Chapter 4 - The Elemental Sanctuary",
            "Chapter 5 - The Final Knowledge"
        };

        public static readonly string[] ChapterBackgrounds =
        {
            "Chapter 1.jpeg",
            "C2.jpeg",
            "The Valley of Life.jpeg",
            "The Elemental Sanctuary.jpeg",
            "The Final Knowledge.jpeg"
        };

        public static string Background(int chapterIndex)
        {
            return $"Assets/Art/Background/{ChapterFolders[chapterIndex]}/{ChapterBackgrounds[chapterIndex]}";
        }

        /// <summary>Pixel-art version of the chapter background, generated from the original painting.</summary>
        public static string PixelBackground(int chapterIndex)
        {
            return $"Assets/Art/Pixel/Backgrounds/{System.IO.Path.GetFileNameWithoutExtension(ChapterBackgrounds[chapterIndex])}.png";
        }

        /// <summary>The chapter background to show: the pixel version when present, else the original painting.</summary>
        public static Sprite ChapterBackground(int chapterIndex)
        {
            Sprite pixel = AssetDatabase.LoadAssetAtPath<Sprite>(PixelBackground(chapterIndex));
            return pixel != null ? pixel : AssetDatabase.LoadAssetAtPath<Sprite>(Background(chapterIndex));
        }

        public static string Enemy(int chapterIndex, string fileName)
        {
            return $"Assets/Art/Enemies/{ChapterFolders[chapterIndex]}/{fileName}.png";
        }

        /// <summary>
        /// The chapter alphabet sheet: the pixel-art version (generated from the official
        /// sheet, same layout and file name, under Art/Pixel/Tiles) when present, else the original.
        /// </summary>
        public static string LetterSheet(int chapterIndex)
        {
            string pixel = $"Assets/Art/Pixel/Tiles/Huruf Alphabet C{chapterIndex + 1}.png";
            return System.IO.File.Exists(pixel) ? pixel : $"Assets/Art/Tiles/{ChapterFolders[chapterIndex]}/Huruf Alphabet C{chapterIndex + 1}.png";
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }

    /// <summary>
    /// Creates or updates every ScriptableObject: tiles, items, skills,
    /// characters, enemies, battles, chapters, word database and the
    /// GameDatabase root. Safe to run again: existing assets keep their GUIDs.
    /// </summary>
    internal static class DataBuilder
    {
        private sealed class EnemySpec
        {
            public string File;
            public string Name;
            public bool Boss;
            public int Hp;
            public int Attack;
            public int Armour;
            public WordCategory Weak;
            public int Seals;
            public bool WeakAll;
            public int HeavyEvery;
            public float Scale = 1f;
            public EnemyActionData[] Actions;
        }

        private static EnemyActionData A(EnemyActionType type, int weight, float power, int duration = 0)
        {
            return new EnemyActionData(type, weight, power, duration);
        }

        // HP and damage are tuned by simulation: an average player (4.5-letter words) needs
        // about 4-5 words per regular enemy in Chapter 1 rising to 8-9 in Chapter 5, and
        // 9 to 18 words per boss (about 25 for Lord Oblivion). Abilities follow STORYLINE.txt.
        private static readonly EnemySpec[][] EnemyTable =
        {
            new[]
            {
                new EnemySpec { File = "Corrupted Wolf", Name = "Corrupted Wolf", Hp = 110, Attack = 5, Actions = new[] { A(EnemyActionType.Attack, 70, 1f), A(EnemyActionType.HeavyAttack, 20, 1.6f) } },
                new EnemySpec { File = "Thorn Crawler", Name = "Thorn Crawler", Hp = 130, Attack = 5, Actions = new[] { A(EnemyActionType.Attack, 55, 1f), A(EnemyActionType.Lock, 30, 2f, 2), A(EnemyActionType.HeavyAttack, 15, 1.5f) } },
                new EnemySpec { File = "Shadow Spider", Name = "Shadow Spider", Hp = 150, Attack = 6, Actions = new[] { A(EnemyActionType.Attack, 55, 1f), A(EnemyActionType.Poison, 30, 2f, 3), A(EnemyActionType.Curse, 15, 2f) } },
                new EnemySpec { File = "Shadow Wolf", Name = "Shadow Wolf", Boss = true, Hp = 330, Attack = 7, Armour = 1, Weak = WordCategory.Animals, HeavyEvery = 4, Scale = 1f, Actions = new[] { A(EnemyActionType.Attack, 55, 1f), A(EnemyActionType.Weaken, 20, 0f, 2), A(EnemyActionType.HeavyAttack, 10, 2f), A(EnemyActionType.Curse, 15, 2f) } }
            },
            new[]
            {
                new EnemySpec { File = "Haunted Armor", Name = "Haunted Armor", Hp = 150, Attack = 6, Armour = 2, Actions = new[] { A(EnemyActionType.Attack, 65, 1f), A(EnemyActionType.Guard, 35, 4f, 1) } },
                new EnemySpec { File = "Sand Phantom", Name = "Sand Phantom", Hp = 160, Attack = 6, Actions = new[] { A(EnemyActionType.Attack, 50, 1f), A(EnemyActionType.Evade, 30, 0f), A(EnemyActionType.Curse, 20, 2f) } },
                new EnemySpec { File = "Cursed Knight", Name = "Cursed Knight", Hp = 180, Attack = 7, Armour = 1, Actions = new[] { A(EnemyActionType.Attack, 55, 1f), A(EnemyActionType.HeavyAttack, 25, 1.7f), A(EnemyActionType.Guard, 20, 4f, 1) } },
                new EnemySpec { File = "The Lost Guardian", Name = "The Lost Guardian", Boss = true, Hp = 430, Attack = 8, Armour = 2, Weak = WordCategory.CountriesPlaces, HeavyEvery = 4, Actions = new[] { A(EnemyActionType.Attack, 50, 1f), A(EnemyActionType.Guard, 30, 5f, 1), A(EnemyActionType.HeavyAttack, 10, 2f), A(EnemyActionType.Heal, 10, 0.08f) } }
            },
            new[]
            {
                new EnemySpec { File = "Toxic Slime", Name = "Toxic Slime", Hp = 190, Attack = 6, Actions = new[] { A(EnemyActionType.Attack, 60, 1f), A(EnemyActionType.Poison, 40, 3f, 3) } },
                new EnemySpec { File = "Venom Snake", Name = "Venom Snake", Hp = 200, Attack = 7, Actions = new[] { A(EnemyActionType.Attack, 50, 1f), A(EnemyActionType.Poison, 30, 3f, 4), A(EnemyActionType.HeavyAttack, 20, 1.6f) } },
                new EnemySpec { File = "Rotten Mushroom", Name = "Rotten Mushroom", Hp = 210, Attack = 7, Actions = new[] { A(EnemyActionType.Attack, 45, 1f), A(EnemyActionType.Lock, 30, 3f, 2), A(EnemyActionType.Poison, 15, 3f, 3), A(EnemyActionType.Heal, 10, 0.1f) } },
                new EnemySpec { File = "Poisonous Beast", Name = "Poisonous Beast", Boss = true, Hp = 520, Attack = 8, Armour = 2, Weak = WordCategory.FoodDrinks, HeavyEvery = 4, Actions = new[] { A(EnemyActionType.Attack, 45, 1f), A(EnemyActionType.Poison, 25, 5f, 3), A(EnemyActionType.HeavyAttack, 10, 2f), A(EnemyActionType.Curse, 10, 2f), A(EnemyActionType.Heal, 10, 0.06f) } }
            },
            new[]
            {
                new EnemySpec { File = "Flame Beast", Name = "Flame Beast", Hp = 230, Attack = 7, Actions = new[] { A(EnemyActionType.Attack, 50, 1f), A(EnemyActionType.Burn, 35, 1.2f, 2), A(EnemyActionType.HeavyAttack, 15, 1.7f) } },
                new EnemySpec { File = "Frost Wraith", Name = "Frost Wraith", Hp = 230, Attack = 7, Armour = 2, Actions = new[] { A(EnemyActionType.Attack, 45, 1f), A(EnemyActionType.Lock, 30, 3f, 2), A(EnemyActionType.Guard, 25, 5f, 1) } },
                new EnemySpec { File = "Thunder Spirit", Name = "Thunder Spirit", Hp = 240, Attack = 8, Actions = new[] { A(EnemyActionType.Attack, 45, 1f), A(EnemyActionType.DoubleStrike, 35, 0.65f), A(EnemyActionType.HeavyAttack, 20, 1.7f) } },
                new EnemySpec { File = "Dark Elemental", Name = "Dark Elemental", Boss = true, Hp = 640, Attack = 9, Armour = 3, Weak = WordCategory.ColorsNature, HeavyEvery = 4, Actions = new[] { A(EnemyActionType.Attack, 40, 1f), A(EnemyActionType.Chaos, 25, 1.2f, 2), A(EnemyActionType.Guard, 15, 6f, 1), A(EnemyActionType.HeavyAttack, 10, 2f), A(EnemyActionType.Curse, 10, 3f) } }
            },
            new[]
            {
                new EnemySpec { File = "Shadow Assassin", Name = "Shadow Assassin", Hp = 260, Attack = 8, Actions = new[] { A(EnemyActionType.Attack, 45, 1f), A(EnemyActionType.Haste, 30, 10f), A(EnemyActionType.HeavyAttack, 15, 1.8f), A(EnemyActionType.Poison, 10, 4f, 2) } },
                new EnemySpec { File = "Bone Crusher", Name = "Bone Crusher", Hp = 290, Attack = 9, Armour = 3, Actions = new[] { A(EnemyActionType.Attack, 50, 1f), A(EnemyActionType.HeavyAttack, 35, 1.9f), A(EnemyActionType.Guard, 15, 5f, 1) } },
                new EnemySpec { File = "Dark Scholar", Name = "Dark Scholar", Hp = 270, Attack = 8, Actions = new[] { A(EnemyActionType.Attack, 40, 1f), A(EnemyActionType.Scramble, 20, 0f), A(EnemyActionType.Lock, 25, 3f, 2), A(EnemyActionType.Drain, 15, 0.9f) } },
                new EnemySpec { File = "LORD OBLIVION", Name = "Lord Oblivion", Boss = true, Hp = 1000, Attack = 9, Armour = 2, WeakAll = true, Seals = 5, HeavyEvery = 4, Scale = 1.1f, Actions = new[] { A(EnemyActionType.Attack, 35, 1f), A(EnemyActionType.Erase, 20, 3f), A(EnemyActionType.Drain, 15, 1.1f), A(EnemyActionType.Darkness, 10, 60f, 1), A(EnemyActionType.HeavyAttack, 10, 2.2f), A(EnemyActionType.Guard, 10, 6f, 1) } }
            }
        };

        private static readonly Color[] ChapterAccents =
        {
            new Color(0.36f, 0.72f, 0.36f, 1f),
            new Color(0.85f, 0.70f, 0.40f, 1f),
            new Color(0.55f, 0.85f, 0.35f, 1f),
            new Color(0.45f, 0.70f, 0.95f, 1f),
            new Color(0.62f, 0.42f, 0.85f, 1f)
        };

        public static GameDatabase BuildAll(GameObject managersPrefab)
        {
            foreach (string folder in new[] { ProjectPaths.Characters, ProjectPaths.Skills, ProjectPaths.Items, ProjectPaths.Enemies, ProjectPaths.Battles, ProjectPaths.Chapters, ProjectPaths.Tiles, "Assets/Resources" })
            {
                ProjectPaths.EnsureFolder(folder);
            }

            List<TileData> tiles = BuildTiles();
            ItemData soup = Asset<ItemData>(ProjectPaths.Items + "/Item_WarmSoup.asset");
            soup.EditorSetup("Warm Soup", "Bram's soup. Restores 25% of max HP.", ItemEffect.HealPercent, 0.25f, new Color(1f, 0.7f, 0.4f, 1f));
            ItemData amber = Asset<ItemData>(ProjectPaths.Items + "/Item_AmberGem.asset");
            amber.EditorSetup("Amber Gem", "A letter set in amber. Words using it deal +25% damage.", ItemEffect.DamageBonus, 0.25f, new Color(1f, 0.75f, 0.3f, 1f));
            Save(soup, amber);

            SkillData wildRoar = Skill("Skill_WildRoar", "skill.wildroar", SkillEffect.WildRoar, 4, 1, 2f, 0, amber, new Color(1f, 0.7f, 0.25f, 0.9f));
            SkillData shiftCompass = Skill("Skill_ShiftCompass", "skill.shiftcompass", SkillEffect.ShiftCompass, 3, 0, 3f, 0, null, new Color(0.4f, 0.8f, 1f, 0.9f));
            SkillData heartyFeast = Skill("Skill_HeartyFeast", "skill.heartyfeast", SkillEffect.HeartyFeast, 5, 2, 0.25f, 0, soup, new Color(0.5f, 1f, 0.5f, 0.9f));
            SkillData prismCleanse = Skill("Skill_PrismCleanse", "skill.prismcleanse", SkillEffect.PrismCleanse, 4, 1, 1f, 0, null, new Color(0.95f, 0.6f, 1f, 0.9f));
            SkillData pressurePoint = Skill("Skill_PressurePoint", "skill.pressurepoint", SkillEffect.PressurePoint, 6, 3, 1f, 2, null, new Color(1f, 1f, 1f, 0.9f));

            CharacterData hero = Character("Character_Lexi", "Lexi", "Karakter Utama", true, 100, WordCategory.None, GuardianBonus.None, 0f, null, new Color(0.16f, 0.62f, 0.56f, 1f));
            var companions = new List<CharacterData>
            {
                Character("Character_Fang", "Fang", "Fang", false, 100, WordCategory.Animals, GuardianBonus.Pounce, 0.25f, wildRoar, new Color(0.95f, 0.6f, 0.2f, 1f)),
                Character("Character_Atlas", "Atlas", "Atlas", false, 100, WordCategory.CountriesPlaces, GuardianBonus.Dodge, 0f, shiftCompass, new Color(0.35f, 0.65f, 0.95f, 1f)),
                Character("Character_Bram", "Bram", "Bram", false, 100, WordCategory.FoodDrinks, GuardianBonus.Heal, 6f, heartyFeast, new Color(0.55f, 0.85f, 0.4f, 1f)),
                Character("Character_Iris", "Iris", "Iris", false, 100, WordCategory.ColorsNature, GuardianBonus.Ward, 0f, prismCleanse, new Color(0.85f, 0.55f, 0.95f, 1f)),
                Character("Character_DrMarrow", "Dr. Marrow", "Dr. Marrow", false, 100, WordCategory.BodyParts, GuardianBonus.Pierce, 0f, pressurePoint, new Color(0.9f, 0.9f, 0.9f, 1f))
            };

            var chapters = new List<ChapterData>();
            for (int c = 0; c < EnemyTable.Length; c++)
            {
                chapters.Add(BuildChapter(c));
            }

            WordDatabase words = BuildWordDatabase();

            GameDatabase database = Asset<GameDatabase>(ProjectPaths.GameDatabase);
            database.EditorSetup(managersPrefab, hero, companions, chapters, tiles, new List<ItemData> { soup, amber }, words);
            Save(database);
            AssetDatabase.SaveAssets();
            return database;
        }

        private static List<TileData> BuildTiles()
        {
            // Letter, value, weight (frequency x100). Index = sprite index (Qu uses the Q art).
            string[] letters = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Qu", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };
            int[] values = { 1, 2, 2, 1, 1, 2, 2, 2, 1, 3, 3, 1, 2, 1, 1, 2, 3, 1, 1, 1, 1, 2, 2, 3, 2, 3 };
            int[] weights = { 820, 150, 280, 430, 1100, 220, 200, 450, 700, 40, 80, 400, 240, 670, 750, 190, 40, 600, 630, 750, 280, 100, 240, 40, 200, 30 };

            var tiles = new List<TileData>();
            for (int i = 0; i < letters.Length; i++)
            {
                string letter = letters[i];
                int value = values[i];
                int weight = weights[i];
                bool vowel = letter == "A" || letter == "E" || letter == "I" || letter == "O" || letter == "U";
                TileData tile = Asset<TileData>($"{ProjectPaths.Tiles}/Tile_{letter}.asset");
                tile.EditorSetup(letter, value, weight, vowel, i);
                Save(tile);
                tiles.Add(tile);
            }

            return tiles;
        }

        private static SkillData Skill(string file, string key, SkillEffect effect, int cooldown, int start, float power, int duration, ItemData item, Color color)
        {
            SkillData skill = Asset<SkillData>($"{ProjectPaths.Skills}/{file}.asset");
            skill.EditorSetup(key, effect, cooldown, start, power, duration, item, color);
            Save(skill);
            return skill;
        }

        private static CharacterData Character(string file, string displayName, string artName, bool hero, int maxHp, WordCategory category, GuardianBonus bonus, float amount, SkillData skill, Color accent)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{ProjectPaths.ArtCharacters}/{artName}.png");
            if (sprite == null)
            {
                Debug.LogWarning($"[Lexoria] Missing character art: {artName}.png");
            }

            CharacterData data = Asset<CharacterData>($"{ProjectPaths.Characters}/{file}.asset");
            data.EditorSetup(displayName, sprite, hero, maxHp, category, bonus, amount, skill, accent);
            Save(data);
            return data;
        }

        private static ChapterData BuildChapter(int index)
        {
            int number = index + 1;
            var battles = new List<BattleData>();
            EnemySpec[] specs = EnemyTable[index];
            for (int b = 0; b < specs.Length; b++)
            {
                EnemySpec spec = specs[b];
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ProjectPaths.Enemy(index, spec.File));
                if (sprite == null)
                {
                    Debug.LogWarning($"[Lexoria] Missing enemy art: {ProjectPaths.Enemy(index, spec.File)}");
                }

                EnemyData enemy = Asset<EnemyData>($"{ProjectPaths.Enemies}/Enemy_C{number}_{spec.File.Replace(" ", string.Empty)}.asset");
                enemy.EditorSetup(spec.Name, sprite, spec.Boss, spec.Hp, spec.Attack, spec.Armour, spec.Weak, spec.Seals, spec.HeavyEvery, spec.Actions.ToList(), spec.Scale);
                enemy.EditorSetWeakToEveryCategory(spec.WeakAll);
                Save(enemy);

                BattleData battle = Asset<BattleData>($"{ProjectPaths.Battles}/Battle_C{number}_{b + 1}.asset");
                battle.EditorSetup(enemy, null, 0);
                Save(battle);
                battles.Add(battle);
            }

            Dictionary<string, Sprite> letters = SpriteSlicer.LoadSprites(ProjectPaths.LetterSheet(index));
            var letterSprites = new Sprite[26];
            for (int i = 0; i < 26; i++)
            {
                letters.TryGetValue(((char)('A' + i)).ToString(), out letterSprites[i]);
            }

            if (letterSprites.Any(s => s == null))
            {
                Debug.LogWarning($"[Lexoria] Chapter {number}: alphabet sheet is not fully sliced; missing tiles fall back to text.");
            }

            Sprite background = ProjectPaths.ChapterBackground(index);
            ChapterData chapter = Asset<ChapterData>($"{ProjectPaths.Chapters}/Chapter_{number}.asset");
            chapter.EditorSetup(number, "chapter." + number, background, letterSprites, battles, 0.2f, ChapterAccents[index]);
            chapter.EditorSetAmbience(AudioAssets.Ambience(index));
            Save(chapter);
            return chapter;
        }

        private static WordDatabase BuildWordDatabase()
        {
            WordCategory[] categories =
            {
                WordCategory.Animals, WordCategory.CountriesPlaces, WordCategory.FoodDrinks, WordCategory.ColorsNature,
                WordCategory.BodyParts, WordCategory.Grammar, WordCategory.RPGThemes
            };

            var lists = new List<CategoryWordList>();
            foreach (WordCategory category in categories)
            {
                var text = AssetDatabase.LoadAssetAtPath<TextAsset>($"{ProjectPaths.CategoryFolder}/{category}.txt");
                IEnumerable<string> words = text != null
                    ? text.text.Split('\n').Select(w => w.Trim().ToLowerInvariant()).Where(w => w.Length >= 3)
                    : Enumerable.Empty<string>();
                lists.Add(new CategoryWordList(category, words));
            }

            WordDatabase database = Asset<WordDatabase>(ProjectPaths.WordDatabase);
            database.EditorSetup(AssetDatabase.LoadAssetAtPath<TextAsset>(ProjectPaths.DictionaryText), lists);
            Save(database);
            return database;
        }

        private static T Asset<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void Save(params Object[] assets)
        {
            foreach (Object asset in assets)
            {
                EditorUtility.SetDirty(asset);
            }
        }
    }
}
