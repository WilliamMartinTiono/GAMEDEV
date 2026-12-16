using System.Collections.Generic;

namespace Lexoria.EditorTools
{
    /// <summary>A named sprite rectangle in texture pixels (origin bottom-left).</summary>
    internal readonly struct SliceRect
    {
        public SliceRect(string name, int x, int y, int width, int height)
        {
            Name = name;
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public string Name { get; }
        public int X { get; }
        public int Y { get; }
        public int Width { get; }
        public int Height { get; }
    }

    /// <summary>
    /// Sprite rectangles measured from the official art (Asset.zip): the five
    /// alphabet sheets (A..Z, one tile each) and the Heart Bar sheet.
    /// Keyed by file name.
    /// </summary>
    internal static class SpriteSliceTable
    {
        public const string HeartBarFile = "Heart Bar.png";

        internal static readonly Dictionary<string, SliceRect[]> Sheets = new Dictionary<string, SliceRect[]>
        {
            {
                "Huruf Alphabet C1.png", new[]
                {
                    new SliceRect("A", 79, 1674, 338, 318),
                    new SliceRect("B", 467, 1674, 339, 318),
                    new SliceRect("C", 857, 1674, 339, 318),
                    new SliceRect("D", 1245, 1674, 340, 318),
                    new SliceRect("E", 1635, 1674, 339, 318),
                    new SliceRect("F", 79, 1343, 339, 319),
                    new SliceRect("G", 467, 1343, 340, 319),
                    new SliceRect("H", 857, 1343, 339, 318),
                    new SliceRect("I", 1245, 1343, 340, 318),
                    new SliceRect("J", 1635, 1343, 339, 319),
                    new SliceRect("K", 78, 1012, 340, 319),
                    new SliceRect("L", 467, 1012, 340, 319),
                    new SliceRect("M", 856, 1012, 340, 319),
                    new SliceRect("N", 1246, 1012, 339, 319),
                    new SliceRect("O", 1635, 1012, 339, 319),
                    new SliceRect("P", 79, 681, 339, 319),
                    new SliceRect("Q", 467, 681, 339, 319),
                    new SliceRect("R", 857, 680, 338, 320),
                    new SliceRect("S", 1246, 680, 339, 320),
                    new SliceRect("T", 1635, 680, 339, 320),
                    new SliceRect("U", 79, 351, 339, 318),
                    new SliceRect("V", 468, 351, 339, 318),
                    new SliceRect("W", 857, 352, 339, 317),
                    new SliceRect("X", 1246, 351, 339, 318),
                    new SliceRect("Y", 1635, 351, 339, 318),
                    new SliceRect("Z", 857, 26, 338, 316),
                }
            },
            {
                "Huruf Alphabet C2.png", new[]
                {
                    new SliceRect("A", 94, 1672, 306, 300),
                    new SliceRect("B", 482, 1672, 307, 300),
                    new SliceRect("C", 870, 1672, 308, 300),
                    new SliceRect("D", 1259, 1672, 308, 300),
                    new SliceRect("E", 1649, 1672, 306, 300),
                    new SliceRect("F", 94, 1343, 306, 300),
                    new SliceRect("G", 482, 1342, 307, 301),
                    new SliceRect("H", 871, 1343, 307, 300),
                    new SliceRect("I", 1259, 1343, 308, 300),
                    new SliceRect("J", 1649, 1343, 307, 300),
                    new SliceRect("K", 94, 1014, 306, 300),
                    new SliceRect("L", 482, 1014, 307, 300),
                    new SliceRect("M", 869, 1014, 309, 300),
                    new SliceRect("N", 1259, 1014, 308, 300),
                    new SliceRect("O", 1649, 1014, 307, 300),
                    new SliceRect("P", 93, 685, 307, 301),
                    new SliceRect("Q", 482, 685, 307, 300),
                    new SliceRect("R", 871, 685, 307, 300),
                    new SliceRect("S", 1259, 685, 307, 300),
                    new SliceRect("T", 1648, 685, 307, 300),
                    new SliceRect("U", 94, 357, 306, 301),
                    new SliceRect("V", 482, 356, 307, 301),
                    new SliceRect("W", 870, 357, 308, 301),
                    new SliceRect("X", 1259, 357, 307, 300),
                    new SliceRect("Y", 1649, 356, 307, 301),
                    new SliceRect("Z", 870, 29, 308, 299),
                }
            },
            {
                "Huruf Alphabet C3.png", new[]
                {
                    new SliceRect("A", 177, 1699, 309, 305),
                    new SliceRect("B", 523, 1699, 309, 305),
                    new SliceRect("C", 869, 1698, 309, 306),
                    new SliceRect("D", 1215, 1698, 309, 306),
                    new SliceRect("E", 1560, 1697, 309, 307),
                    new SliceRect("F", 177, 1366, 309, 306),
                    new SliceRect("G", 523, 1366, 309, 306),
                    new SliceRect("H", 868, 1366, 310, 306),
                    new SliceRect("I", 1214, 1366, 310, 306),
                    new SliceRect("J", 1560, 1366, 309, 306),
                    new SliceRect("K", 176, 1033, 310, 307),
                    new SliceRect("L", 523, 1033, 309, 307),
                    new SliceRect("M", 869, 1033, 309, 307),
                    new SliceRect("N", 1215, 1033, 308, 307),
                    new SliceRect("O", 1561, 1033, 308, 307),
                    new SliceRect("P", 177, 702, 309, 305),
                    new SliceRect("Q", 522, 702, 310, 306),
                    new SliceRect("R", 868, 702, 311, 306),
                    new SliceRect("S", 1214, 702, 310, 306),
                    new SliceRect("T", 1560, 702, 309, 306),
                    new SliceRect("U", 177, 369, 309, 306),
                    new SliceRect("V", 523, 369, 310, 306),
                    new SliceRect("W", 869, 369, 310, 306),
                    new SliceRect("X", 1215, 369, 309, 306),
                    new SliceRect("Y", 1560, 369, 310, 306),
                    new SliceRect("Z", 869, 37, 309, 305),
                }
            },
            {
                "Huruf Alphabet C4.png", new[]
                {
                    new SliceRect("A", 94, 1655, 329, 326),
                    new SliceRect("B", 476, 1655, 330, 326),
                    new SliceRect("C", 859, 1655, 329, 326),
                    new SliceRect("D", 1242, 1655, 330, 326),
                    new SliceRect("E", 1625, 1655, 329, 326),
                    new SliceRect("F", 94, 1305, 329, 326),
                    new SliceRect("G", 477, 1305, 329, 327),
                    new SliceRect("H", 860, 1305, 329, 326),
                    new SliceRect("I", 1243, 1305, 329, 326),
                    new SliceRect("J", 1625, 1305, 329, 326),
                    new SliceRect("K", 94, 955, 329, 327),
                    new SliceRect("L", 476, 955, 330, 327),
                    new SliceRect("M", 859, 954, 330, 328),
                    new SliceRect("N", 1242, 955, 330, 327),
                    new SliceRect("O", 1625, 955, 329, 327),
                    new SliceRect("P", 94, 606, 329, 325),
                    new SliceRect("Q", 477, 606, 329, 325),
                    new SliceRect("R", 860, 606, 329, 325),
                    new SliceRect("S", 1243, 606, 329, 325),
                    new SliceRect("T", 1625, 606, 329, 325),
                    new SliceRect("U", 94, 256, 329, 326),
                    new SliceRect("V", 477, 256, 328, 326),
                    new SliceRect("W", 860, 256, 328, 326),
                    new SliceRect("X", 1243, 256, 329, 326),
                    new SliceRect("Y", 1625, 256, 329, 326),
                    new SliceRect("Z", 915, 21, 219, 219),
                }
            },
            {
                "Huruf Alphabet C5.png", new[]
                {
                    new SliceRect("A", 192, 1694, 309, 308),
                    new SliceRect("B", 531, 1694, 309, 308),
                    new SliceRect("C", 870, 1695, 309, 307),
                    new SliceRect("D", 1208, 1695, 309, 307),
                    new SliceRect("E", 1547, 1695, 308, 307),
                    new SliceRect("F", 192, 1362, 309, 307),
                    new SliceRect("G", 531, 1362, 308, 307),
                    new SliceRect("H", 870, 1362, 308, 307),
                    new SliceRect("I", 1208, 1362, 309, 307),
                    new SliceRect("J", 1547, 1363, 308, 306),
                    new SliceRect("K", 193, 1031, 308, 307),
                    new SliceRect("L", 531, 1031, 308, 307),
                    new SliceRect("M", 870, 1031, 308, 307),
                    new SliceRect("N", 1208, 1031, 309, 307),
                    new SliceRect("O", 1547, 1031, 308, 307),
                    new SliceRect("P", 192, 698, 309, 308),
                    new SliceRect("Q", 531, 698, 308, 308),
                    new SliceRect("R", 870, 698, 308, 308),
                    new SliceRect("S", 1209, 698, 308, 308),
                    new SliceRect("T", 1547, 698, 308, 308),
                    new SliceRect("U", 193, 366, 308, 308),
                    new SliceRect("V", 531, 366, 309, 308),
                    new SliceRect("W", 870, 366, 309, 308),
                    new SliceRect("X", 1209, 366, 307, 308),
                    new SliceRect("Y", 1547, 366, 308, 308),
                    new SliceRect("Z", 870, 34, 308, 307),
                }
            },
        };

        internal static readonly SliceRect[] HeartBar =
        {
            new SliceRect("HeartBar_Shield", 140, 1452, 1770, 448),
            new SliceRect("HeartBar_Five", 514, 1174, 1020, 206),
            new SliceRect("HeartBar_Three", 514, 927, 1020, 206),
            new SliceRect("HeartBar_One", 513, 680, 1021, 207),
            new SliceRect("HeartBar_Empty", 514, 434, 1020, 207),
            new SliceRect("Heart_Full", 592, 119, 238, 213),
            new SliceRect("Heart_Half", 905, 119, 237, 213),
            new SliceRect("Heart_Empty", 1219, 120, 237, 212),
        };
    }
}
