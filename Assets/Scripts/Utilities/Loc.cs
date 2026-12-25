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
            { "menu.continue", new[] { "Continue (Ch. {0}, Battle {1})", "Lanjutkan (Ch. {0}, Battle {1})" } },
            { "menu.dictionary", new[] { "Dictionary", "Kamus" } },
            { "menu.credits", new[] { "Credits", "Kredit" } },
            { "menu.level", new[] { "Level {0}  \u2022  Max HP {1}  \u2022  {2} words learned", "Level {0}  \u2022  HP maks {1}  \u2022  {2} kata dipelajari" } },
            { "menu.legendary", new[] { "The Legendary Wordkeeper", "The Legendary Wordkeeper" } },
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
            { "status.weaken", new[] { "Weakened", "Melemah" } },
            { "status.evade", new[] { "Evasive", "Menghindar" } },
            { "status.burn", new[] { "Burn", "Terbakar" } },
            { "status.ward", new[] { "Prism Ward", "Perisai Prisma" } },
            { "intent.evade", new[] { "Fade into sand", "Menghilang ke pasir" } },
            { "intent.double", new[] { "Double strike {0}+{0}", "Serangan ganda {0}+{0}" } },
            { "intent.weaken", new[] { "Dark Howl ({0} turns)", "Dark Howl ({0} giliran)" } },
            { "intent.scramble", new[] { "Scramble the board", "Acak papan" } },
            { "intent.burn", new[] { "Fire attack {0}", "Serangan api {0}" } },
            { "intent.erase", new[] { "Word Erasure ({0} letters)", "Word Erasure ({0} huruf)" } },
            { "intent.darkness", new[] { "Absolute Darkness", "Absolute Darkness" } },
            { "intent.chaos", new[] { "Elemental Chaos {0}", "Elemental Chaos {0}" } },
            { "battle.evade", new[] { "The phantom fades! Words under 5 letters will miss.", "Phantom menghilang! Kata di bawah 5 huruf akan meleset." } },
            { "battle.evaded", new[] { "Too short! Use 5+ letters, a Burst or the secret word.", "Terlalu pendek! Pakai 5+ huruf, Burst, atau kata rahasia." } },
            { "battle.pierce", new[] { "PIERCE!", "TEMBUS!" } },
            { "battle.howl", new[] { "DARK HOWL!", "DARK HOWL!" } },
            { "battle.weakened", new[] { "Your words are weakened (-25%) and the board was scrambled.", "Kata-katamu melemah (-25%) dan papan diacak." } },
            { "battle.scrambled.enemy", new[] { "The enemy scrambled your letters!", "Musuh mengacak huruf-hurufmu!" } },
            { "battle.erase", new[] { "WORD ERASURE!", "WORD ERASURE!" } },
            { "battle.darkness", new[] { "ABSOLUTE DARKNESS!", "ABSOLUTE DARKNESS!" } },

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
            { "skill.wildroar.desc", new[] { "Turns two letters into Ruby gems: use both to double your damage.", "Mengubah dua huruf menjadi permata Ruby: pakai keduanya untuk damage x2." } },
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
            { "victory.heal", new[] { "Lexi the Wordkeeper recovers {0} HP for the next battle.", "Lexi sang Wordkeeper memulihkan {0} HP untuk battle berikutnya." } },
            { "victory.page", new[] { "Page {0} of the Book of Words has returned!", "Halaman {0} Kitab Kata telah kembali!" } },
            { "victory.exp", new[] { "+{0} EXP  (Level {1})", "+{0} EXP  (Level {1})" } },
            { "victory.levelup", new[] { "LEVEL UP! Max HP {0}", "NAIK LEVEL! HP maks {0}" } },
            { "victory.epilogue", new[] { "Epilogue", "Epilog" } },
            { "victory.next", new[] { "Next Battle", "Battle Berikutnya" } },
            { "victory.chapters", new[] { "Chapter Select", "Pilih Chapter" } },
            { "stats.turns", new[] { "Turns: {0}", "Giliran: {0}" } },
            { "stats.words", new[] { "Words cast: {0}", "Kata dipakai: {0}" } },
            { "stats.best", new[] { "Best word: {0} ({1})", "Kata terbaik: {0} ({1})" } },
            { "stats.total", new[] { "Total damage: {0}", "Total damage: {0}" } },
            { "stats.none", new[] { "-", "-" } },
            { "gameover.title", new[] { "Defeated", "Kalah" } },
            { "gameover.body", new[] { "The ink runs dry... but the story is not over.", "Tinta mengering... tapi cerita belum berakhir." } },
            { "gameover.tip", new[] { "Tip: {0}", "Tips: {0}" } },
            { "tip.1", new[] { "5-letter words leave an Amber gem, 6 an Emerald (heals), 7+ a Ruby.", "Kata 5 huruf meninggalkan Amber, 6 huruf Emerald (heal), 7+ huruf Ruby." } },
            { "tip.2", new[] { "Watch the enemy's intent and swap to the Guardian that counters it.", "Lihat niat musuh dan ganti Guardian yang bisa menangkalnya." } },
            { "tip.3", new[] { "Words from the boss's weak category deal 1.5x damage.", "Kata dari kategori kelemahan boss memberi damage 1,5x." } },
            { "tip.4", new[] { "A full Lexicon Burst doubles your next word and cleanses the board.", "Lexicon Burst yang penuh menggandakan kata berikutnya dan membersihkan papan." } },
            { "tip.5", new[] { "Stuck? Press Hint to light up a word on the board.", "Buntu? Tekan Hint untuk menyorot satu kata di papan." } },
            { "tip.6", new[] { "Spell the Secret Word for double damage and healing.", "Eja Kata Rahasia untuk damage x2 dan pemulihan HP." } },
            { "tip.7", new[] { "Bram's soup potions are kept between battles: drink one before a boss.", "Sup ramuan Bram tersimpan antar battle: minum satu sebelum boss." } },
            { "tip.8", new[] { "Prefer a calm game? Turn on Relaxed Mode in Settings to remove the timer.", "Ingin santai? Nyalakan Mode Santai di Pengaturan untuk menghapus timer." } },
            { "gameover.retry", new[] { "Retry Battle", "Coba Lagi" } },

            // How to Play guide
            { "guide.step", new[] { "Step {0}/{1}", "Langkah {0}/{1}" } },
            { "guide.next", new[] { "Next", "Lanjut" } },
            { "guide.back", new[] { "Back", "Kembali" } },
            { "guide.skip", new[] { "Skip", "Lewati" } },
            { "guide.done", new[] { "Let's play!", "Ayo main!" } },
            { "guide.dontshow", new[] { "Don't show at start", "Jangan tampilkan saat mulai" } },
            { "guide.keys", new[] { "Enter / Space = next   Esc = skip", "Enter / Spasi = lanjut   Esc = lewati" } },
            { "guide.welcome.title", new[] { "How to Play Lexoria", "Cara Bermain Lexoria" } },
            { "guide.welcome.body", new[] { "Spell English words from the letter tiles to attack the enemy. Bring the enemy's HP to 0 before yours runs out. This short guide shows what every part of the screen does.", "Susun kata bahasa Inggris dari huruf-huruf di papan untuk menyerang musuh. Habiskan HP musuh sebelum HP-mu habis. Panduan singkat ini menjelaskan fungsi setiap bagian layar." } },
            { "guide.board.title", new[] { "Letter Board", "Papan Huruf" } },
            { "guide.board.body", new[] { "Pick letters by tapping them one by one, dragging across them, or typing on the keyboard. Letters do not have to touch. A word needs at least 3 letters. Used letters are replaced by new ones.", "Pilih huruf dengan mengetuknya satu per satu, menyeret di atasnya, atau mengetik di keyboard. Huruf tidak harus bersebelahan. Satu kata minimal 3 huruf. Huruf yang terpakai akan diganti huruf baru." } },
            { "guide.tray.title", new[] { "Your Word", "Kata yang Disusun" } },
            { "guide.tray.body", new[] { "The letters you picked appear here in order. Tap a letter here (or press Backspace) to put it back on the board.", "Huruf yang kamu pilih muncul di sini sesuai urutan. Ketuk huruf di sini (atau tekan Backspace) untuk mengembalikannya ke papan." } },
            { "guide.word.title", new[] { "Word Check and Timer", "Cek Kata dan Timer" } },
            { "guide.word.body", new[] { "Green means the word is valid and shows the damage it will deal. Red means the word is not in the dictionary. The bar at the bottom is the turn timer: when it runs out you lose the turn. Relaxed Mode in Settings turns it off.", "Hijau berarti kata valid dan menampilkan perkiraan damage. Merah berarti kata tidak ada di kamus. Bar di bagian bawah adalah timer giliran: kalau habis, giliranmu hilang. Mode Santai di Pengaturan mematikan timer." } },
            { "guide.attack.title", new[] { "ATTACK", "SERANG" } },
            { "guide.attack.body", new[] { "Sends your word at the enemy (or press Enter). Longer words hit much harder, and the letters J, K, Qu, X and Z land critical hits. A wrong word wastes the turn.", "Mengirim katamu untuk menyerang musuh (atau tekan Enter). Kata yang lebih panjang jauh lebih sakit, dan huruf J, K, Qu, X serta Z memberi serangan kritikal. Kata yang salah membuang giliran." } },
            { "guide.clear.title", new[] { "Clear", "Hapus" } },
            { "guide.clear.body", new[] { "Puts every picked letter back so you can start the word again. It does not use your turn (Delete key).", "Mengembalikan semua huruf yang dipilih supaya kamu bisa menyusun ulang. Tidak memakai giliran (tombol Delete)." } },
            { "guide.scramble.title", new[] { "Scramble", "Acak" } },
            { "guide.scramble.body", new[] { "Replaces every letter on the board when you are stuck. It costs your turn, so the enemy attacks right after.", "Mengganti semua huruf di papan kalau kamu buntu. Memakai giliranmu, jadi musuh langsung menyerang setelahnya." } },
            { "guide.hint.title", new[] { "Hint", "Petunjuk" } },
            { "guide.hint.body", new[] { "Spells a good word for you from the board. You still press ATTACK yourself. After use it needs 3 turns to recharge.", "Menyusunkan satu kata yang bagus dari papan untukmu. Kamu tetap menekan SERANG sendiri. Setelah dipakai, perlu 3 giliran untuk aktif lagi." } },
            { "guide.potion.title", new[] { "Potion", "Ramuan" } },
            { "guide.potion.body", new[] { "Heals 25% of your HP without using the turn. You get potions from Bram's Hearty Feast skill and can carry up to 3.", "Memulihkan 25% HP tanpa memakai giliran. Ramuan didapat dari skill Hearty Feast milik Bram, maksimal dibawa 3." } },
            { "guide.herohp.title", new[] { "Your HP", "HP-mu" } },
            { "guide.herohp.body", new[] { "If it reaches 0 the battle is lost (you can retry). Winning a battle heals part of it, and levelling up raises your maximum HP.", "Kalau mencapai 0 kamu kalah (bisa coba lagi). Menang battle memulihkan sebagian HP, dan naik level menambah HP maksimal." } },
            { "guide.enemy.title", new[] { "Enemy HP", "HP Musuh" } },
            { "guide.enemy.body", new[] { "Bring this to 0 to win. Some enemies have armour or a weakness to one word category: words from that category deal extra damage.", "Habiskan sampai 0 untuk menang. Beberapa musuh punya armor atau kelemahan pada satu kategori kata: kata dari kategori itu memberi damage ekstra." } },
            { "guide.intent.title", new[] { "Enemy Intent", "Niat Musuh" } },
            { "guide.intent.body", new[] { "Shows what the enemy will do on its next turn: attack, heal, lock letters and more. When it glows red, the next hit is dangerous, so heal or finish the enemy first.", "Menunjukkan apa yang akan dilakukan musuh di giliran berikutnya: menyerang, memulihkan diri, mengunci huruf, dan lainnya. Kalau menyala merah, serangan berikutnya berbahaya, jadi pulihkan HP atau kalahkan musuh lebih dulu." } },
            { "guide.secret.title", new[] { "Secret Word", "Kata Rahasia" } },
            { "guide.secret.body", new[] { "A hidden word with one more letter revealed each turn. Spell it for double damage, a heal and a full Burst gauge. The first one each day is the Daily Word with bonus EXP.", "Kata tersembunyi yang hurufnya terbuka satu per giliran. Susun kata itu untuk damage x2, pemulihan HP dan gauge Burst langsung penuh. Kata rahasia pertama setiap hari adalah Kata Harian dengan bonus EXP." } },
            { "guide.burst.title", new[] { "Burst Gauge", "Gauge Burst" } },
            { "guide.burst.body", new[] { "Fills as you spell long words and use gem tiles. When it is full, your next word becomes a Lexicon Burst: bigger damage and cursed tiles are cleaned.", "Terisi saat kamu menyusun kata panjang dan memakai huruf permata. Saat penuh, kata berikutnya menjadi Lexicon Burst: damage lebih besar dan huruf terkutuk dibersihkan." } },
            { "guide.skills.title", new[] { "Companions and Guardian", "Teman dan Guardian" } },
            { "guide.skills.body", new[] { "Tap a companion's portrait to use its skill when it is charged. The small star makes that companion your Guardian, who boosts words from its favourite category. You can change Guardian once per turn.", "Ketuk potret teman untuk memakai skill-nya saat sudah terisi. Tombol bintang kecil menjadikan teman itu Guardian, yang memperkuat kata dari kategori favoritnya. Guardian bisa diganti sekali per giliran." } },
            { "guide.pause.title", new[] { "Pause", "Jeda" } },
            { "guide.pause.body", new[] { "Pauses the battle (Esc). From there you can resume, restart the battle, open this guide again or return to the menu.", "Menjeda battle (Esc). Dari sana kamu bisa lanjut, mengulang battle, membuka panduan ini lagi, atau kembali ke menu." } },
            { "guide.ready.title", new[] { "Ready, Wordkeeper!", "Siap, Wordkeeper!" } },
            { "guide.ready.body", new[] { "Spell, attack, watch the intent, think ahead. This guide appears each time you start playing; tick the box below to hide it, or switch it in Settings. Open it any time from the Pause menu.", "Susun kata, serang, perhatikan niat musuh, pikirkan langkah berikutnya. Panduan ini muncul setiap kali kamu mulai bermain. Centang kotak di bawah untuk menyembunyikannya, atau atur di Pengaturan. Bisa dibuka lagi kapan saja dari menu Jeda." } },
            { "menu.howto", new[] { "How to Play", "Cara Bermain" } },
            { "pause.howto", new[] { "How to Play", "Cara Bermain" } },
            { "settings.guide", new[] { "Guide at Start", "Panduan Saat Mulai" } },

            // Hint, potion, meanings, daily word
            { "battle.hint", new[] { "Hint", "Petunjuk" } },
            { "battle.hint.wait", new[] { "Hint ({0})", "Petunjuk ({0})" } },
            { "battle.hint.none", new[] { "No word found. Try Scramble.", "Tidak ada kata. Coba Acak." } },
            { "battle.hint.used", new[] { "A word was spelled for you. Hint returns in {0} turns.", "Satu kata disusunkan untukmu. Petunjuk kembali dalam {0} giliran." } },
            { "battle.potion", new[] { "Potion {0}/{1}", "Ramuan {0}/{1}" } },
            { "battle.potion.full", new[] { "Your HP is already full.", "HP-mu sudah penuh." } },
            { "battle.potion.drunk", new[] { "Potion! +{0} HP (the turn is not used).", "Ramuan! +{0} HP (giliran tidak terpakai)." } },
            { "battle.potion.gained", new[] { "+1 Potion", "+1 Ramuan" } },
            { "battle.potion.stored", new[] { "Hearty Feast packed as a potion ({0}/{1}).", "Hearty Feast disimpan sebagai ramuan ({0}/{1})." } },
            { "battle.meaning", new[] { "Indonesian: {0}", "Arti: {0}" } },
            { "secret.daily", new[] { "[Daily]", "[Harian]" } },
            { "daily.found", new[] { "Daily word! +{0} EXP", "Kata harian! +{0} EXP" } },

            // Dictionary
            { "dictionary.title", new[] { "Dictionary", "Kamus" } },
            { "dictionary.count", new[] { "{0} of {1} words learned", "{0} dari {1} kata dipelajari" } },
            { "dictionary.empty", new[] { "No words yet. Every word you spell in battle that has a meaning is written here.", "Belum ada kata. Setiap kata yang kamu susun di battle dan punya arti akan tercatat di sini." } },
            { "dictionary.page", new[] { "Page {0}/{1}", "Halaman {0}/{1}" } },
            { "dictionary.other", new[] { "Other words", "Kata lainnya" } },
            { "dictionary.achievements", new[] { "Achievements {0}/{1}", "Pencapaian {0}/{1}" } },
            { "dictionary.prev", new[] { "<", "<" } },
            { "dictionary.next", new[] { ">", ">" } },

            // Credits and ending
            { "credits.title", new[] { "The Book of Words", "Kitab Kata" } },
            { "credits.complete", new[] { "Book Complete!", "Kitab Selesai!" } },
            { "credits.complete.body", new[] { "Lexi the Wordkeeper restored every page. Level {0}, {1} words learned.", "Lexi sang Wordkeeper memulihkan semua halaman. Level {0}, {1} kata dipelajari." } },
            { "credits.pages", new[] { "Pages restored: {0}/{1}", "Halaman dipulihkan: {0}/{1}" } },
            { "credits.page", new[] { "Page {0}\n{1}", "Halaman {0}\n{1}" } },
            { "credits.page.locked", new[] { "Page {0}\n???", "Halaman {0}\n???" } },
            { "credits.team", new[] { "Made by the Game Development team", "Dibuat oleh Kelompok Game Development" } },
            { "credits.thanks", new[] { "Thank you for playing!", "Terima kasih sudah bermain!" } },
            { "chapters.pages", new[] { "Pages of the Book: {0}/{1}", "Halaman Kitab: {0}/{1}" } },

            // Settings
            { "settings.relaxed", new[] { "Relaxed Mode", "Mode Santai" } },
            { "settings.textsize", new[] { "Story Text Size", "Ukuran Teks" } },
            { "settings.textspeed", new[] { "Text Speed", "Kecepatan Teks" } },
            { "settings.fullscreen", new[] { "Fullscreen", "Layar Penuh" } },
            { "settings.resolution", new[] { "Resolution", "Resolusi" } },
            { "settings.resolution.native", new[] { "Native", "Bawaan" } },
            { "settings.vsync", new[] { "VSync", "VSync" } },
            { "settings.on", new[] { "On", "Aktif" } },
            { "settings.off", new[] { "Off", "Mati" } },
            { "settings.size.0", new[] { "Normal", "Normal" } },
            { "settings.size.1", new[] { "Large", "Besar" } },
            { "settings.size.2", new[] { "Extra Large", "Sangat Besar" } },
            { "settings.speed.0", new[] { "Slow", "Lambat" } },
            { "settings.speed.1", new[] { "Normal", "Normal" } },
            { "settings.speed.2", new[] { "Fast", "Cepat" } },
            { "settings.speed.3", new[] { "Instant", "Instan" } },

            // Achievements
            { "ach.unlocked", new[] { "Achievement: {0}", "Pencapaian: {0}" } },
            { "ach.first_word", new[] { "First Ink", "Tinta Pertama" } },
            { "ach.first_word.desc", new[] { "Spell your first word.", "Susun kata pertamamu." } },
            { "ach.words_100", new[] { "Wordsmith", "Pandai Kata" } },
            { "ach.words_100.desc", new[] { "Spell 100 words.", "Susun 100 kata." } },
            { "ach.long_7", new[] { "Long Tale", "Kisah Panjang" } },
            { "ach.long_7.desc", new[] { "Spell a word of 7+ letters.", "Susun kata 7+ huruf." } },
            { "ach.long_10", new[] { "Epic Verse", "Syair Epik" } },
            { "ach.long_10.desc", new[] { "Spell a word of 10+ letters.", "Susun kata 10+ huruf." } },
            { "ach.secret_1", new[] { "Secret Keeper", "Penjaga Rahasia" } },
            { "ach.secret_1.desc", new[] { "Find a secret word.", "Temukan satu kata rahasia." } },
            { "ach.secret_10", new[] { "Codebreaker", "Pemecah Sandi" } },
            { "ach.secret_10.desc", new[] { "Find 10 secret words.", "Temukan 10 kata rahasia." } },
            { "ach.burst_1", new[] { "Lexicon Burst", "Ledakan Leksikon" } },
            { "ach.burst_1.desc", new[] { "Attack with a full Burst gauge.", "Menyerang dengan gauge Burst penuh." } },
            { "ach.streak_3", new[] { "Ink Streak", "Rentetan Tinta" } },
            { "ach.streak_3.desc", new[] { "Reach an Ink Streak of 3.", "Capai Ink Streak 3." } },
            { "ach.learned_50", new[] { "Bookworm", "Kutu Buku" } },
            { "ach.learned_50.desc", new[] { "Learn 50 word meanings.", "Pelajari arti 50 kata." } },
            { "ach.learned_200", new[] { "Living Dictionary", "Kamus Berjalan" } },
            { "ach.learned_200.desc", new[] { "Learn 200 word meanings.", "Pelajari arti 200 kata." } },
            { "ach.potion", new[] { "Second Helping", "Tambah Porsi" } },
            { "ach.potion.desc", new[] { "Drink a potion from Hearty Feast.", "Minum ramuan dari Hearty Feast." } },
            { "ach.daily_1", new[] { "Word of the Day", "Kata Hari Ini" } },
            { "ach.daily_1.desc", new[] { "Find a daily secret word.", "Temukan kata rahasia harian." } },
            { "ach.chapter_1", new[] { "Out of the Woods", "Keluar dari Hutan" } },
            { "ach.chapter_1.desc", new[] { "Clear Chapter 1.", "Selesaikan Chapter 1." } },
            { "ach.level_5", new[] { "Seasoned Hero", "Pahlawan Berpengalaman" } },
            { "ach.level_5.desc", new[] { "Reach level 5.", "Capai level 5." } },
            { "ach.level_10", new[] { "Master of Words", "Penguasa Kata" } },
            { "ach.level_10.desc", new[] { "Reach the maximum level.", "Capai level maksimal." } },
            { "ach.complete", new[] { "Book Complete", "Kitab Selesai" } },
            { "ach.complete.desc", new[] { "Defeat Lord Oblivion and restore the Book.", "Kalahkan Lord Oblivion dan pulihkan Kitab." } }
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
