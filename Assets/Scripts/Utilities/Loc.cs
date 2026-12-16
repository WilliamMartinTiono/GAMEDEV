using System;
using System.Collections.Generic;

namespace Lexoria.Utilities
{
    public enum GameLanguage
    {
        English = 0,
        Indonesian = 1
    }

    /// <summary>
    /// Small two-language string table. Keys missing from the table are
    /// returned as-is so a typo shows up on screen instead of crashing.
    /// </summary>
    public static class Loc
    {
        private static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            // Common
            { "common.back", new[] { "Back", "Kembali" } },
            { "common.ok", new[] { "OK", "OK" } },
            { "common.cancel", new[] { "Cancel", "Batal" } },
            { "common.yes", new[] { "Yes", "Ya" } },
            { "common.no", new[] { "No", "Tidak" } },
            { "common.continue", new[] { "Continue", "Lanjut" } },
            { "common.mainmenu", new[] { "Main Menu", "Menu Utama" } },

            // Loading
            { "loading.title", new[] { "Opening the Book of Words...", "Membuka Kitab Kata..." } },
            { "loading.tip.0", new[] { "Longer words hit much harder.", "Kata yang lebih panjang memberi damage jauh lebih besar." } },
            { "loading.tip.1", new[] { "J, K, Qu, X and Z land critical hits.", "Huruf J, K, Qu, X dan Z memberi serangan kritikal." } },
            { "loading.tip.2", new[] { "Words of 5+ letters build your Ink Streak.", "Kata 5+ huruf membangun Ink Streak." } },
            { "loading.tip.3", new[] { "Watch the enemy intent before you act.", "Perhatikan niat musuh sebelum bertindak." } },
            { "loading.tip.4", new[] { "Pick a Guardian that matches your words.", "Pilih Guardian yang cocok dengan kata-katamu." } },

            // Main menu
            { "menu.subtitle", new[] { "The Book of Words", "Kitab Kata" } },
            { "menu.play", new[] { "Play", "Main" } },
            { "menu.settings", new[] { "Settings", "Pengaturan" } },
            { "menu.quit", new[] { "Quit", "Keluar" } },
            { "menu.quit.confirm", new[] { "Close the book and leave Lexoria?", "Tutup buku dan tinggalkan Lexoria?" } },

            // Chapter select
            { "chapters.title", new[] { "Choose a Chapter", "Pilih Chapter" } },
            { "chapters.locked", new[] { "Locked", "Terkunci" } },
            { "chapters.cleared", new[] { "Cleared", "Selesai" } },
            { "chapters.chapter", new[] { "Chapter {0}", "Chapter {0}" } },
            { "chapter.1", new[] { "The Lost Forest", "Hutan yang Hilang" } },
            { "chapter.2", new[] { "The Forgotten Kingdom", "Kerajaan yang Terlupakan" } },
            { "chapter.3", new[] { "The Valley of Life", "Lembah Kehidupan" } },
            { "chapter.4", new[] { "The Elemental Sanctuary", "Suaka Elemen" } },
            { "chapter.5", new[] { "The Final Knowledge", "Pengetahuan Terakhir" } },

            // Settings
            { "settings.title", new[] { "Settings", "Pengaturan" } },
            { "settings.music", new[] { "Music", "Musik" } },
            { "settings.sfx", new[] { "Sound Effects", "Efek Suara" } },
            { "settings.language", new[] { "Language", "Bahasa" } },
            { "settings.language.value", new[] { "English", "Bahasa Indonesia" } },
            { "settings.reset", new[] { "Reset Progress", "Reset Progres" } },
            { "settings.reset.confirm", new[] { "Erase all chapter progress? Settings are kept.", "Hapus semua progres chapter? Pengaturan tetap disimpan." } },
            { "settings.reset.done", new[] { "Progress erased.", "Progres telah dihapus." } },

            // Battle HUD
            { "battle.turn", new[] { "Turn {0}", "Giliran {0}" } },
            { "battle.stage", new[] { "Chapter {0} - Battle {1}/{2}", "Chapter {0} - Battle {1}/{2}" } },
            { "battle.boss", new[] { "BOSS", "BOS" } },
            { "battle.combo", new[] { "Ink Streak x{0}", "Ink Streak x{0}" } },
            { "battle.word.hint", new[] { "Tap, drag or type letters to spell a word", "Ketuk, seret, atau ketik huruf untuk membentuk kata" } },
            { "battle.keys", new[] { "Drag or type letters  |  Release / Enter = Attack  |  Backspace = undo  |  Delete = clear", "Seret atau ketik huruf  |  Lepas / Enter = Serang  |  Backspace = batal  |  Delete = hapus" } },
            { "battle.attack", new[] { "ATTACK", "SERANG" } },
            { "battle.timeup", new[] { "Time's up!", "Waktu habis!" } },
            { "battle.phase", new[] { "{0} grows furious!", "{0} mengamuk!" } },
            { "praise.5", new[] { "Nice!", "Bagus!" } },
            { "praise.6", new[] { "Great!", "Hebat!" } },
            { "praise.7", new[] { "Excellent!", "Luar biasa!" } },
            { "praise.8", new[] { "Amazing!", "Menakjubkan!" } },
            { "praise.10", new[] { "LEGENDARY!", "LEGENDARIS!" } },
            { "battle.timeup.detail", new[] { "Too slow! The enemy strikes.", "Terlalu lama! Musuh menyerang." } },
            { "battle.scramble", new[] { "Scramble", "Acak" } },
            { "battle.clear", new[] { "Clear", "Hapus" } },
            { "battle.scrambled", new[] { "Letters scrambled! Turn used.", "Huruf diacak! Giliran terpakai." } },
            { "battle.word.short", new[] { "At least 3 letters", "Minimal 3 huruf" } },
            { "battle.word.invalid", new[] { "Not in the Book", "Tidak ada di Kitab" } },
            { "battle.word.damage", new[] { "{0} damage", "{0} damage" } },
            { "battle.word.miss", new[] { "\"{0}\" is not a word! Turn lost.", "\"{0}\" bukan kata! Giliran hilang." } },
            { "battle.crit", new[] { "CRITICAL!", "KRITIKAL!" } },
            { "battle.weak", new[] { "WEAKNESS!", "KELEMAHAN!" } },
            { "battle.dodge", new[] { "DODGE", "MENGHINDAR" } },
            { "battle.miss", new[] { "MISS", "MELESET" } },
            { "battle.stunned", new[] { "STUNNED", "TERKENA STUN" } },
            { "battle.pounce", new[] { "Pounce!", "Terkaman!" } },
            { "battle.enemyturn", new[] { "Enemy turn", "Giliran musuh" } },
            { "battle.yourturn", new[] { "Your turn", "Giliranmu" } },
            { "battle.guardian", new[] { "Guardian: {0}", "Guardian: {0}" } },
            { "battle.guardian.swapped", new[] { "{0} stands guard!", "{0} siap berjaga!" } },
            { "battle.guardian.used", new[] { "Guardian swap already used this turn", "Ganti Guardian sudah dipakai giliran ini" } },
            { "battle.skill.cooldown", new[] { "{0} turns", "{0} giliran" } },
            { "battle.skill.ready", new[] { "Ready", "Siap" } },
            { "battle.category", new[] { "{0} +15%", "{0} +15%" } },

            // Intents
            { "intent.attack", new[] { "Attack {0}", "Serang {0}" } },
            { "intent.heavy", new[] { "Heavy Strike {0}", "Serangan Berat {0}" } },
            { "intent.poison", new[] { "Poison {0} x{1}", "Racun {0} x{1}" } },
            { "intent.curse", new[] { "Ink Blot {0} tiles", "Noda Tinta {0} ubin" } },
            { "intent.heal", new[] { "Heal {0}", "Pulihkan {0}" } },
            { "intent.guard", new[] { "Guard +{0}", "Bertahan +{0}" } },
            { "intent.drain", new[] { "Drain {0}", "Sedot {0}" } },
            { "intent.stunned", new[] { "Stunned", "Terkena Stun" } },
            { "intent.lock", new[] { "Lock {0} tiles", "Kunci {0} ubin" } },
            { "intent.haste", new[] { "Haste: -{0}s", "Percepat: -{0} dtk" } },
            { "battle.haste", new[] { "Your next turn is {0} seconds shorter!", "Giliranmu berikutnya {0} detik lebih singkat!" } },
            { "burst.gauge", new[] { "Lexicon Burst {0}%", "Lexicon Burst {0}%" } },
            { "burst.ready", new[] { "BURST READY!", "BURST SIAP!" } },
            { "burst.hint", new[] { "Your next word deals double damage and cleanses the board.", "Kata berikutnya: damage x2 dan papan dibersihkan." } },
            { "burst.go", new[] { "LEXICON BURST!", "LEXICON BURST!" } },
            { "burst.cleansed", new[] { "The burst washed away every curse and lock.", "Burst menghapus semua kutukan dan kunci." } },
            { "secret.label", new[] { "Secret word: {0}", "Kata rahasia: {0}" } },
            { "secret.label.category", new[] { "Secret {0}: {1}", "Rahasia {0}: {1}" } },
            { "secret.done", new[] { "Secret word found: {0}", "Kata rahasia ketemu: {0}" } },
            { "secret.found", new[] { "SECRET WORD!", "KATA RAHASIA!" } },
            { "secret.reward", new[] { "Double damage, healed and the Burst gauge is full!", "Damage x2, HP pulih dan Burst langsung penuh!" } },
            { "story.continue", new[] { "Click / Enter to continue", "Klik / Enter untuk lanjut" } },
            { "story.skip", new[] { "Skip", "Lewati" } },
            { "battle.locked", new[] { "Tiles locked!", "Ubin terkunci!" } },
            { "gem.amber", new[] { "Amber gem!", "Permata Amber!" } },
            { "gem.emerald", new[] { "Emerald gem!", "Permata Zamrud!" } },
            { "gem.ruby", new[] { "Ruby gem!", "Permata Rubi!" } },

            // Statuses
            { "status.poison", new[] { "Poison", "Racun" } },
            { "status.stun", new[] { "Stun", "Stun" } },
            { "status.defenceup", new[] { "Defence Up", "Pertahanan Naik" } },
            { "status.shield", new[] { "Shield", "Perisai" } },
            { "status.dodge", new[] { "Dodge", "Menghindar" } },
            { "status.guard", new[] { "Guard", "Bertahan" } },

            // Categories
            { "category.0", new[] { "None", "Tidak ada" } },
            { "category.1", new[] { "Animals", "Hewan" } },
            { "category.2", new[] { "Countries & Places", "Negara & Tempat" } },
            { "category.3", new[] { "Food & Drinks", "Makanan & Minuman" } },
            { "category.4", new[] { "Colors & Nature", "Warna & Alam" } },
            { "category.5", new[] { "Body Parts", "Anggota Tubuh" } },
            { "category.6", new[] { "Grammar", "Tata Bahasa" } },
            { "category.7", new[] { "RPG Themes", "Tema RPG" } },

            // Skills
            { "skill.wildroar", new[] { "Wild Roar", "Auman Liar" } },
            { "skill.wildroar.desc", new[] { "Turns a letter into an Amber gem (+25% damage).", "Mengubah satu huruf menjadi permata Amber (+25% damage)." } },
            { "skill.shiftcompass", new[] { "Shift Compass", "Kompas Pergeseran" } },
            { "skill.shiftcompass.desc", new[] { "Redraws the board with extra vowels.", "Mengacak ulang papan dengan vokal tambahan." } },
            { "skill.heartyfeast", new[] { "Hearty Feast", "Pesta Hangat" } },
            { "skill.heartyfeast.desc", new[] { "Warm Soup restores 25% max HP.", "Sup Hangat memulihkan 25% HP maksimal." } },
            { "skill.prismcleanse", new[] { "Prism Cleanse", "Pembersihan Prisma" } },
            { "skill.prismcleanse.desc", new[] { "Cleanses cursed tiles and your debuffs.", "Membersihkan ubin terkutuk dan debuff-mu." } },
            { "skill.pressurepoint", new[] { "Pressure Point", "Titik Tekan" } },
            { "skill.pressurepoint.desc", new[] { "Stuns the enemy 1 turn and grants Defence Up for 2 turns.", "Membuat musuh stun 1 giliran dan memberi Pertahanan Naik 2 giliran." } },
            { "skill.used", new[] { "{0}: {1}!", "{0}: {1}!" } },
            { "skill.noeffect", new[] { "Nothing to cleanse.", "Tidak ada yang perlu dibersihkan." } },

            // Pause
            { "pause.title", new[] { "Paused", "Jeda" } },
            { "pause.resume", new[] { "Resume", "Lanjutkan" } },
            { "pause.restart", new[] { "Restart Battle", "Ulangi Battle" } },
            { "pause.menu", new[] { "Main Menu", "Menu Utama" } },
            { "pause.restart.confirm", new[] { "Restart this battle from the beginning?", "Ulangi battle ini dari awal?" } },
            { "pause.menu.confirm", new[] { "Leave the battle? Progress in this chapter is lost.", "Tinggalkan battle? Progres di chapter ini akan hilang." } },

            // Victory / Game over
            { "victory.title", new[] { "Victory!", "Menang!" } },
            { "victory.chapter", new[] { "Chapter Complete!", "Chapter Selesai!" } },
            { "victory.defeated", new[] { "{0} has been defeated.", "{0} telah dikalahkan." } },
            { "victory.unlocked", new[] { "Chapter {0} unlocked!", "Chapter {0} terbuka!" } },
            { "victory.allclear", new[] { "Lord Oblivion is sealed. The Book is whole again.", "Lord Oblivion tersegel. Kitab kembali utuh." } },
            { "victory.heal", new[] { "Lexi recovers {0} HP for the next battle.", "Lexi memulihkan {0} HP untuk battle berikutnya." } },
            { "victory.next", new[] { "Next Battle", "Battle Berikutnya" } },
            { "victory.chapters", new[] { "Chapter Select", "Pilih Chapter" } },
            { "stats.turns", new[] { "Turns: {0}", "Giliran: {0}" } },
            { "stats.words", new[] { "Words cast: {0}", "Kata dipakai: {0}" } },
            { "stats.best", new[] { "Best word: {0} ({1})", "Kata terbaik: {0} ({1})" } },
            { "stats.total", new[] { "Total damage: {0}", "Total damage: {0}" } },
            { "stats.none", new[] { "-", "-" } },
            { "gameover.title", new[] { "Defeated", "Kalah" } },
            { "gameover.body", new[] { "The ink runs dry... but the story is not over.", "Tinta mengering... tapi cerita belum berakhir." } },
            { "gameover.retry", new[] { "Retry Battle", "Coba Lagi" } }
        };

        private static GameLanguage _language = GameLanguage.English;

        public static event Action LanguageChanged;

        public static GameLanguage Language
        {
            get => _language;
            set
            {
                if (_language == value)
                {
                    return;
                }

                _language = value;
                LanguageChanged?.Invoke();
            }
        }

        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }

            if (Table.TryGetValue(key, out string[] values))
            {
                int index = (int)_language;
                return index < values.Length && !string.IsNullOrEmpty(values[index]) ? values[index] : values[0];
            }

            return key;
        }

        public static string Format(string key, params object[] args)
        {
            return string.Format(Get(key), args);
        }

        public static bool Has(string key)
        {
            return key != null && Table.ContainsKey(key);
        }
    }
}
