using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace šachys
{
    internal class SebraneFigurky : Control
    {
        private const int MaxFigurek = 15;

        private readonly SolidBrush vypln = new SolidBrush(Color.FromArgb(104, 110, 114));
        private Dictionary<char, Bitmap> obrazky;
        private readonly List<char> figurky = new List<char>();
        private int velikostFigurky;

        public SebraneFigurky()
        {
            BackColor = Barvy.Pozadi;
            DoubleBuffered = true;
        }

        public void nastavVelikost(int velikostFigurky)
        {
            this.velikostFigurky = velikostFigurky;
            obrazky = TridaFigurky.nacistObrazky(velikostFigurky);
            Invalidate();
        }

        public void pridejFigurku(char figurka)
        {
            figurky.Add(figurka);
            Invalidate();
        }

        public void vymazFigurky()
        {
            figurky.Clear();
            Invalidate();
        }

        public List<char> vratitFigurky()
        {
            return figurky;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (figurky.Count == 0)
            {
                return;
            }

            int sirkaFigurky = (Width - 12) / MaxFigurek;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillRoundedRectangle(vypln, new Rectangle(0, 0, figurky.Count * sirkaFigurky + 11, Height - 1), new Size(12, 12));
            for (int i = 0; i < figurky.Count; i++)
            {
                e.Graphics.DrawImage(obrazky[figurky[i]], 6 + i * sirkaFigurky + (sirkaFigurky - velikostFigurky) / 2, 1, velikostFigurky, velikostFigurky);
            }
        }
    }
}
