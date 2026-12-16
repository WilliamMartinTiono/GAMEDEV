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
    /// Keys: "prologue", "tutorial", "lesson.*", "chapter{n}.intro", "chapter{n}.battle2",
    /// "chapter{n}.boss", "chapter{n}.clear", "ending".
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
                N("In a quiet library at the edge of the world, the last page glowed in the hands of a young apprentice named Lexi.",
                  "Di sebuah perpustakaan sunyi di ujung dunia, halaman terakhir bersinar di tangan seorang murid muda bernama Lexi."),
                L(Hero, "The Book chose me as its Wordkeeper. If words were taken, words will bring them back!",
                  "Kitab ini memilihku sebagai Wordkeeper. Jika kata-kata dicuri, kata-kata pula yang akan mengembalikannya!")
            },

            // ---- Tutorial (first battle of a new save) ----
            ["tutorial"] = new[]
            {
                R("Fang", "First lesson, Wordkeeper! Tap letters, drag across them, or just type on your keyboard to spell an English word of 3+ letters.",
                  "Pelajaran pertama, Wordkeeper! Ketuk huruf, seret di atasnya, atau ketik di keyboard untuk mengeja kata bahasa Inggris minimal 3 huruf."),
                R("Fang", "Press ATTACK or Enter to strike. Longer words hit MUCH harder: a 6-letter word does about twice the damage of a 4-letter one.",
                  "Tekan SERANG atau Enter untuk menyerang. Kata panjang jauh lebih sakit: kata 6 huruf memberi kira-kira dua kali damage kata 4 huruf."),
                R("Fang", "See the red box on the right? That's what the enemy will do next turn. Plan around it!",
                  "Lihat kotak merah di kanan? Itu yang akan dilakukan musuh giliran berikutnya. Atur strategimu!"),
                R("Fang", "The bar under your word is your turn timer. Want no timer? Turn on Relaxed Mode in Settings.",
                  "Bar di bawah katamu adalah timer giliran. Tidak mau timer? Nyalakan Mode Santai di Pengaturan."),
                R("Fang", "My portrait is at the bottom left. Tap it to use my skill when it's charged. Stuck on letters? Press HINT or SCRAMBLE.",
                  "Potretku ada di kiri bawah. Ketuk untuk memakai skill-ku saat sudah terisi. Buntu? Tekan PETUNJUK atau ACAK."),
                L(Hero, "Spell, strike, watch, think. Got it. Let's go!",
                  "Eja, serang, perhatikan, berpikir. Paham. Ayo!")
            },

            // ---- One-time lessons, shown the first time a mechanic appears ----
            ["lesson.gem"] = new[]
            {
                R("Fang", "A gem tile! Long words leave them behind: Amber (+25%), Emerald (heals you) and Ruby (+50%). Use them in your next word.",
                  "Ubin permata! Kata panjang meninggalkannya: Amber (+25%), Emerald (memulihkan HP), Ruby (+50%). Pakai di kata berikutnya.")
            },
            ["lesson.lock"] = new[]
            {
                N("Locked tiles can't be used until their lock runs out. Cursed tiles still work, but weaken the word.",
                  "Ubin terkunci tidak bisa dipakai sampai kuncinya habis. Ubin terkutuk masih bisa dipakai, tapi melemahkan kata.")
            },
            ["lesson.burst"] = new[]
            {
                N("Your Lexicon Burst gauge is full! Your next word deals double damage and washes every curse and lock off the board.",
                  "Gauge Lexicon Burst penuh! Kata berikutnya memberi damage x2 dan menghapus semua kutukan dan kunci di papan.")
            },
            ["lesson.secret"] = new[]
            {
                N("Each battle hides a Secret Word, shown under your HP. One more letter appears every turn. Spell it for a big reward!",
                  "Setiap battle menyimpan Kata Rahasia, tampil di bawah HP-mu. Satu huruf terbuka tiap giliran. Eja untuk hadiah besar!")
            },
            ["lesson.meaning"] = new[]
            {
                N("Every word you spell is saved in the Dictionary with its Indonesian meaning. Open it from the main menu to review.",
                  "Setiap kata yang kamu eja tersimpan di Kamus beserta artinya. Buka dari menu utama untuk mengulang.")
            },
            ["lesson.board5"] = new[]
            {
                N("The valley's magic is stronger: the letter board grows to 5x5. More letters, longer words!",
                  "Sihir lembah lebih kuat: papan huruf membesar menjadi 5x5. Lebih banyak huruf, kata lebih panjang!")
            },
            ["lesson.potion"] = new[]
            {
                R("Bram", "Soup's ready! The potion button by your skills heals 25% of your HP. I'll keep up to three warm for you.",
                  "Supnya siap! Tombol ramuan di dekat skill memulihkan 25% HP. Aku simpankan sampai tiga untukmu.")
            },

            // ---- A short scene before each chapter's second battle ----
            ["chapter1.battle2"] = new[]
            {
                R("Fang", "These wolves were my packmates once. Oblivion's ink got into their hearts.",
                  "Serigala-serigala ini dulu kawananku. Tinta Oblivion meresap ke hati mereka."),
                L(Hero, "Then we'll write them free. One word at a time.",
                  "Kalau begitu kita tulis ulang kebebasan mereka. Satu kata demi satu kata.")
            },
            ["chapter2.battle2"] = new[]
            {
                R("Atlas", "Careful, the Sand Phantom slips away from short words. Spell five letters or more to pin it down!",
                  "Hati-hati, Sand Phantom menghindari kata pendek. Eja lima huruf atau lebih untuk mengenainya!"),
                L(Hero, "Long words, then. Good thing I read a lot.",
                  "Kata panjang, ya. Untung aku banyak membaca.")
            },
            ["chapter3.battle2"] = new[]
            {
                R("Bram", "The village children haven't eaten properly in weeks. Let's finish this so I can cook for everyone.",
                  "Anak-anak desa belum makan dengan layak berminggu-minggu. Ayo selesaikan ini supaya aku bisa memasak untuk semua."),
                L(Hero, "Keep the soup warm, Bram. We're almost there.",
                  "Jaga supnya tetap hangat, Bram. Kita hampir sampai.")
            },
            ["chapter4.battle2"] = new[]
            {
                R("Iris", "The Thunder Spirit strikes twice. My ward softens every blow; colour and nature words call it.",
                  "Thunder Spirit menyerang dua kali. Perisaiku melunakkan setiap pukulan; kata warna dan alam memanggilnya."),
                L(Hero, "Silver, storm, river... I'll keep them coming.",
                  "Silver, storm, river... akan terus kuucapkan.")
            },
            ["chapter5.battle2"] = new[]
            {
                R("Dr. Marrow", "Bone and armour everywhere. Body part words pierce armour completely, remember that.",
                  "Tulang dan zirah di mana-mana. Kata bagian tubuh menembus armor sepenuhnya, ingat itu."),
                R("Dr. Marrow", "And Oblivion himself? He fears every kind of word, each the first time he hears it.",
                  "Dan Oblivion sendiri? Ia takut pada setiap jenis kata, masing-masing saat pertama kali ia mendengarnya."),
                L(Hero, "Then I'll use them all.",
                  "Kalau begitu akan kupakai semuanya.")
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
                N("Chapter 3: The Valley of Life. Poison has spoiled the village's food and water.",
                  "Chapter 3: The Valley of Life. Racun telah merusak makanan dan air desa."),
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
