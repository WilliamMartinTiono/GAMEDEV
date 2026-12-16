using System.Collections.Generic;
using Lexoria.Utilities;

namespace Lexoria.Story
{
    public enum StorySide
    {
        Left = 0,
        Right = 1
    }

    /// <summary>One line of dialogue. Speaker is a character or enemy display name, or empty for narration.</summary>
    public sealed class StoryLine
    {
        public StoryLine(string speaker, StorySide side, string english, string indonesian)
        {
            Speaker = speaker;
            Side = side;
            English = english;
            Indonesian = indonesian;
        }

        public string Speaker { get; }
        public StorySide Side { get; }
        public string English { get; }
        public string Indonesian { get; }

        public bool IsNarration => string.IsNullOrEmpty(Speaker);
        public string Text => Loc.Language == GameLanguage.Indonesian ? Indonesian : English;
    }

    /// <summary>
    /// The story of Lexoria: The Book of Words, told between battles.
    /// Keys: "prologue", "chapter{n}.intro", "chapter{n}.boss", "chapter{n}.clear", "ending".
    /// </summary>
    public static class StoryScript
    {
        public const string Hero = "Lexi";

        private static StoryLine N(string en, string id) => new StoryLine(null, StorySide.Left, en, id);
        private static StoryLine L(string who, string en, string id) => new StoryLine(who, StorySide.Left, en, id);
        private static StoryLine R(string who, string en, string id) => new StoryLine(who, StorySide.Right, en, id);

        private static readonly Dictionary<string, StoryLine[]> Scenes = new Dictionary<string, StoryLine[]>
        {
            ["prologue"] = new[]
            {
                N("Long ago, every tree, creature and kingdom of Lexoria was written into a single tome: The Book of Words.",
                  "Dahulu kala, setiap pohon, makhluk, dan kerajaan di Lexoria tertulis dalam satu kitab: The Book of Words."),
                N("Then the sorcerer Lord Oblivion tore out its pages. Words began to vanish, and with them, the world.",
                  "Lalu penyihir Lord Oblivion merobek halaman-halamannya. Kata-kata mulai lenyap, dan dunia ikut menghilang."),
                N("Forests fell silent. Kingdoms faded. Gentle animals twisted into monsters.",
                  "Hutan menjadi sunyi. Kerajaan memudar. Hewan-hewan yang ramah berubah menjadi monster."),
                L(Hero, "The Book chose me as its Wordkeeper. If words were taken, words will bring them back!",
                  "Kitab ini memilihku sebagai Wordkeeper. Jika kata-kata dicuri, kata-kata pula yang akan mengembalikannya!")
            },

            ["chapter1.intro"] = new[]
            {
                N("Chapter 1: The Lost Forest. Dark magic has drained the life from the woods.",
                  "Chapter 1: The Lost Forest. Sihir gelap telah menyedot kehidupan dari hutan."),
                R("Fang", "Grrr... you smell like ink and old paper. Are you the Wordkeeper?",
                  "Grrr... kamu berbau tinta dan kertas tua. Kamu Wordkeeper itu?"),
                L(Hero, "I am. Help me drive the shadows out of your forest?",
                  "Benar. Maukah kamu membantuku mengusir bayangan dari hutanmu?"),
                R("Fang", "Ha! Spell your words, I'll bring the bite. Animal words make me hit harder!",
                  "Ha! Kamu eja katanya, aku yang menggigit. Kata hewan membuat seranganku makin kuat!")
            },
            ["chapter1.boss"] = new[]
            {
                R("Shadow Wolf", "Awoooo! This forest belongs to Lord Oblivion now. Your little words are just noise!",
                  "Auuuu! Hutan ini milik Lord Oblivion sekarang. Kata-katamu hanya suara bising!"),
                L(Hero, "Then listen closely. Every word I spell is a page coming home.",
                  "Kalau begitu dengarkan baik-baik. Setiap kata yang kueja adalah halaman yang pulang.")
            },
            ["chapter1.clear"] = new[]
            {
                N("The shadow lifts. Birdsong returns, and a glowing page drifts into the Book.",
                  "Bayangan menghilang. Kicau burung kembali, dan sebuah halaman bercahaya melayang masuk ke Kitab."),
                R("Fang", "The forest is breathing again! I'm coming with you, Wordkeeper.",
                  "Hutan bernapas lagi! Aku ikut denganmu, Wordkeeper.")
            },

            ["chapter2.intro"] = new[]
            {
                N("Chapter 2: The Forgotten Kingdom. Its name has been erased from every map.",
                  "Chapter 2: The Forgotten Kingdom. Namanya telah terhapus dari setiap peta."),
                R("Atlas", "A visitor! Careful, the roads here rewrite themselves. Lucky for you, I'm a cartographer.",
                  "Ada tamu! Hati-hati, jalan di sini menulis ulang dirinya sendiri. Untungnya, aku seorang kartografer."),
                R("Atlas", "Need better letters? My Shift Compass redraws the whole board. Places and countries are my specialty!",
                  "Butuh huruf yang lebih baik? Shift Compass-ku mengacak seluruh papan. Nama tempat dan negara adalah keahlianku!")
            },
            ["chapter2.boss"] = new[]
            {
                R("The Lost Guardian", "NONE... SHALL... PASS. THE KINGDOM... IS... FORGOTTEN.",
                  "TIDAK... ADA... YANG... LEWAT. KERAJAAN... TELAH... TERLUPAKAN."),
                L(Hero, "Then let's remind you of its name, one word at a time!",
                  "Kalau begitu, akan kuingatkan namanya, satu kata demi satu kata!")
            },
            ["chapter2.clear"] = new[]
            {
                N("Stone by stone, the kingdom remembers itself. A second page returns to the Book.",
                  "Batu demi batu, kerajaan itu kembali mengingat dirinya. Halaman kedua kembali ke Kitab."),
                R("Atlas", "Look, the map is whole again! Next stop: the Valley of Life.",
                  "Lihat, petanya utuh lagi! Pemberhentian berikutnya: Lembah Kehidupan.")
            },

            ["chapter3.intro"] = new[]
            {
                N("Chapter 3: The Valley of Life. Poison has spoiled the village's food and water. The letter board grows larger here.",
                  "Chapter 3: The Valley of Life. Racun telah merusak makanan dan air desa. Papan huruf di sini menjadi lebih besar."),
                R("Bram", "Hungry travellers? Ah, nothing grows in this poison... but my soup still does!",
                  "Pengembara yang lapar? Ah, tidak ada yang tumbuh di tengah racun ini... tapi supku masih bisa!"),
                R("Bram", "Spell me some food words and I'll keep you healthy. Hearty Feast, coming right up!",
                  "Eja kata-kata makanan, dan aku akan menjaga kesehatanmu. Hearty Feast, segera datang!")
            },
            ["chapter3.boss"] = new[]
            {
                R("Poisonous Beast", "Grrraaah! Every crop, every river, MINE to poison!",
                  "Grrraaah! Setiap ladang, setiap sungai, MILIKKU untuk diracuni!"),
                L(Hero, "Not while we're standing. Bram, keep the soup warm!",
                  "Tidak selama kami masih berdiri. Bram, jaga supnya tetap hangat!")
            },
            ["chapter3.clear"] = new[]
            {
                N("Clean water flows again and the fields turn green. A third page returns.",
                  "Air bersih kembali mengalir dan ladang kembali hijau. Halaman ketiga kembali."),
                R("Bram", "A feast for the whole village tonight! And then, onward.",
                  "Malam ini pesta untuk seluruh desa! Setelah itu, kita lanjutkan perjalanan.")
            },

            ["chapter4.intro"] = new[]
            {
                N("Chapter 4: The Elemental Sanctuary. Fire, frost and thunder rage out of balance.",
                  "Chapter 4: The Elemental Sanctuary. Api, es, dan petir mengamuk tanpa keseimbangan."),
                R("Iris", "Hoo... I sensed the Book's light. My prism can wash away curses and locks.",
                  "Hoo... aku merasakan cahaya Kitab. Prisma-ku dapat menghapus kutukan dan kuncian."),
                R("Iris", "Colors and nature are my words. Spell them and I'll shield you.",
                  "Warna dan alam adalah kata-kataku. Eja kata-kata itu, dan aku akan melindungimu.")
            },
            ["chapter4.boss"] = new[]
            {
                R("Dark Elemental", "FIRE! ICE! LIGHTNING! I am every storm at once!",
                  "API! ES! PETIR! Aku adalah semua badai sekaligus!"),
                L(Hero, "And we are every word you forgot. Let's restore the balance!",
                  "Dan kami adalah setiap kata yang kau lupakan. Ayo kembalikan keseimbangan!")
            },
            ["chapter4.clear"] = new[]
            {
                N("The elements settle into harmony. A fourth page glows in the Book.",
                  "Elemen-elemen kembali selaras. Halaman keempat bersinar di dalam Kitab."),
                R("Iris", "Only one shadow remains. His fortress waits beyond the last horizon.",
                  "Hanya tersisa satu bayangan. Bentengnya menunggu di balik cakrawala terakhir.")
            },

            ["chapter5.intro"] = new[]
            {
                N("Chapter 5: The Final Knowledge. Lord Oblivion's fortress, built from stolen pages.",
                  "Chapter 5: The Final Knowledge. Benteng Lord Oblivion, dibangun dari halaman-halaman curian."),
                R("Dr. Marrow", "Hmm, hm. Young Wordkeeper, every monster has a weak point. I have studied them all.",
                  "Hmm, hm. Wordkeeper muda, setiap monster punya titik lemah. Aku sudah mempelajari semuanya."),
                R("Dr. Marrow", "Body part words strike true. And my Pressure Point will hold them still.",
                  "Kata bagian tubuh akan tepat sasaran. Dan Pressure Point-ku akan menahan mereka.")
            },
            ["chapter5.boss"] = new[]
            {
                R("Lord Oblivion", "So, the little Wordkeeper has come for the last pages. How... quaint.",
                  "Jadi, Wordkeeper kecil datang untuk halaman terakhir. Betapa... lucunya."),
                R("Lord Oblivion", "Words fade, child. People forget. I only finish what they began!",
                  "Kata-kata memudar, Nak. Orang-orang lupa. Aku hanya menyelesaikan apa yang mereka mulai!"),
                L(Hero, "Then we'll remember for them. Every word, every page!",
                  "Kalau begitu, kami yang akan mengingat untuk mereka. Setiap kata, setiap halaman!")
            },
            ["chapter5.clear"] = new[]
            {
                R("Lord Oblivion", "Impossible... Remember this, Wordkeeper: I was born the day Lexoria stopped caring about knowledge...",
                  "Mustahil... Ingat ini, Wordkeeper: aku lahir pada hari Lexoria berhenti peduli pada pengetahuan..."),
                N("Lord Oblivion fades like ink in water. The last pages fly home.",
                  "Lord Oblivion memudar seperti tinta di dalam air. Halaman-halaman terakhir terbang pulang.")
            },

            ["ending"] = new[]
            {
                N("The Book of Words is whole again. Its light rewrites everything that was lost.",
                  "The Book of Words kembali utuh. Cahayanya menulis ulang semua yang telah hilang."),
                N("The forest sings, the kingdom stands, the valley blooms and the elements rest.",
                  "Hutan bernyanyi, kerajaan berdiri, lembah bermekaran, dan para elemen beristirahat."),
                L(Hero, "Words only live if we keep using them. Let's make sure no one forgets again.",
                  "Kata-kata hanya hidup jika kita terus menggunakannya. Mari pastikan tak ada lagi yang lupa."),
                N("Together with the five Guardians of Knowledge, you are now The Legendary Wordkeeper.",
                  "Bersama lima Penjaga Pengetahuan, kini kamu adalah The Legendary Wordkeeper.")
            }
        };

        public static bool TryGet(string key, out StoryLine[] lines)
        {
            return Scenes.TryGetValue(key, out lines);
        }

        public static string ChapterKey(int chapterNumber, string part)
        {
            return $"chapter{chapterNumber}.{part}";
        }
    }
}
