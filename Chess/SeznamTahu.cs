using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace šachys
{
    internal class SeznamTahu : ScrollableControl
    {
        private readonly List<string> tahy = new List<string>();
        private int vybranyTah = -1;
        private int vyskaRadku;
        private int sirkaCisla;

        public SeznamTahu()
        {
            BackColor = Barvy.Panel;
            ForeColor = Barvy.Text;
            AutoScroll = true;
            DoubleBuffered = true;
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            vyskaRadku = Font.Height * 3 / 2;
            sirkaCisla = Font.Height * 12 / 5;
            AutoScrollMinSize = new Size(0, (tahy.Count + 1) / 2 * vyskaRadku);
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            vyberTah(vybranyTah);
        }

        public void pridejTah(string tah)
        {
            tahy.Add(tah);
            vybranyTah = tahy.Count - 1;
            int vyska = (tahy.Count + 1) / 2 * vyskaRadku;
            AutoScrollMinSize = new Size(0, vyska);
            AutoScrollPosition = new Point(0, vyska);
            Invalidate();
        }

        public void vymazTahy()
        {
            tahy.Clear();
            vybranyTah = -1;
            AutoScrollMinSize = Size.Empty;
            Invalidate();
        }

        public void vyberTah(int tah)
        {
            vybranyTah = tah;
            int y = tah / 2 * vyskaRadku;
            int posun = -AutoScrollPosition.Y;
            if (y < posun)
            {
                AutoScrollPosition = new Point(0, y);
            }
            else if (y + vyskaRadku > posun + ClientSize.Height)
            {
                AutoScrollPosition = new Point(0, y + vyskaRadku - ClientSize.Height);
            }
            Invalidate();
        }

        public int vratitVybranyTah()
        {
            return vybranyTah;
        }

        public List<string> vratitTahy()
        {
            return tahy;
        }

        public int tahNaPozici(Point pozice)
        {
            int radek = (pozice.Y - AutoScrollPosition.Y) / vyskaRadku;
            int tah = radek * 2 + (pozice.X >= sirkaCisla + sirkaSloupce() ? 1 : 0);
            return pozice.X >= sirkaCisla && tah < tahy.Count ? tah : -1;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using SolidBrush vyber = new SolidBrush(Barvy.PoleLiche);
            for (int i = 0; i < tahy.Count; i++)
            {
                int y = i / 2 * vyskaRadku + AutoScrollPosition.Y;
                if (y + vyskaRadku < 0 || y > Height)
                {
                    continue;
                }

                if (i % 2 == 0)
                {
                    TextRenderer.DrawText(e.Graphics, $"{i / 2 + 1}.", Font, new Rectangle(0, y, sirkaCisla - 8, vyskaRadku), Barvy.TextTlumeny,
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }

                Rectangle oblast = new Rectangle(sirkaCisla + i % 2 * sirkaSloupce(), y, sirkaSloupce(), vyskaRadku);
                if (i == vybranyTah)
                {
                    e.Graphics.FillRectangle(vyber, oblast);
                }
                TextRenderer.DrawText(e.Graphics, tahy[i], Font, oblast, ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }

        private int sirkaSloupce()
        {
            return (ClientSize.Width - sirkaCisla) / 2;
        }
    }
}
