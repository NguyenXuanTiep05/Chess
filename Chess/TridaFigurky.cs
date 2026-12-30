using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using šachys.Properties;

namespace šachys
{
    internal static class TridaFigurky
    {
        private static readonly Dictionary<char, Bitmap> originaly = new Dictionary<char, Bitmap>()
        {
            {'k', Resources.KingB},
            {'K', Resources.KingW},
            {'q', Resources.QueenB},
            {'Q', Resources.QueenW},
            {'b', Resources.BishopB},
            {'B', Resources.BishopW},
            {'r', Resources.RookB},
            {'R', Resources.RookW},
            {'p', Resources.PawnB},
            {'P', Resources.PawnW},
            {'n', Resources.KnightB},
            {'N', Resources.KnightW},
        };

        public static Dictionary<char, Bitmap> nacistObrazky(int velikost)
        {
            Dictionary<char, Bitmap> obrazky = new Dictionary<char, Bitmap>();
            foreach (var original in originaly)
            {
                obrazky[original.Key] = zmensit(original.Value, velikost);
            }
            return obrazky;
        }

        private static Bitmap zmensit(Bitmap original, int velikost)
        {
            Bitmap obrazek = new Bitmap(velikost, velikost);
            using Graphics graphics = Graphics.FromImage(obrazek);
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.DrawImage(original, 0, 0, velikost, velikost);
            return obrazek;
        }
    }
}
