using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace šachys
{
    internal class Sachovnice : Control
    {
        private readonly SolidBrush barvaLicha = new SolidBrush(Barvy.PoleLiche);
        private readonly SolidBrush barvaSuda = new SolidBrush(Barvy.PoleSude);
        private readonly SolidBrush barvaVyberu = new SolidBrush(Color.FromArgb(150, 246, 214, 70));
        private readonly SolidBrush barvaPoslednihoTahu = new SolidBrush(Color.FromArgb(95, 246, 214, 70));
        private readonly SolidBrush barvaSachu = new SolidBrush(Color.FromArgb(190, 214, 60, 50));
        private readonly SolidBrush barvaTecky = new SolidBrush(Color.FromArgb(75, 0, 0, 0));
        private readonly Pen peroSebrani = new Pen(Color.FromArgb(75, 0, 0, 0));

        private Font pismoSouradnic;
        private Dictionary<char, Bitmap> obrazky;
        private int velikostPolicka;
        private int okrajFigurky;
        private readonly bool[] mozneTahy = new bool[64];
        private readonly bool[] posledniTah = new bool[64];
        private char[] figurky = new char[64];
        private int vybranePole = -1;
        private int poleSachu = -1;
        private int tazenePole = -1;
        private Point poziceMysi;

        public Sachovnice()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.StandardDoubleClick, false);
        }

        public void nastavVelikost(int velikostPolicka)
        {
            this.velikostPolicka = velikostPolicka;
            okrajFigurky = velikostPolicka / 16;
            obrazky = TridaFigurky.nacistObrazky(velikostPolicka - 2 * okrajFigurky);
            pismoSouradnic = new Font("Segoe UI", velikostPolicka * 0.12f, FontStyle.Bold);
            peroSebrani.Width = velikostPolicka / 14f;
            Invalidate();
        }

        public void kresleniFigurek(char[] predTahem, char[] poTahu)
        {
            figurky = poTahu;
            for (int pole = 0; pole < 64; pole++)
            {
                posledniTah[pole] = predTahem[pole] != poTahu[pole];
            }

            poleSachu = -1;
            if (detekceSachu.jeKralSach(figurky, true))
            {
                poleSachu = Array.IndexOf(figurky, 'K');
            }
            else if (detekceSachu.jeKralSach(figurky, false))
            {
                poleSachu = Array.IndexOf(figurky, 'k');
            }
            Invalidate();
        }

        public void vyberPole(int pole, List<int> cile)
        {
            vybranePole = pole;
            Array.Clear(mozneTahy);
            foreach (int cil in cile)
            {
                mozneTahy[cil] = true;
            }
            Invalidate();
        }

        public void zacitTazeni(int pole)
        {
            tazenePole = pole;
            poziceMysi = Point.Empty;
        }

        public bool ukoncitTazeni()
        {
            bool tahlo = tazenePole != -1;
            tazenePole = -1;
            Invalidate();
            return tahlo;
        }

        public int poleNaPozici(Point pozice)
        {
            if (!ClientRectangle.Contains(pozice))
            {
                return -1;
            }
            return pozice.Y / velikostPolicka * 8 + pozice.X / velikostPolicka;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (tazenePole != -1)
            {
                poziceMysi = e.Location;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            bool tahneSe = tazenePole != -1 && !poziceMysi.IsEmpty;
            for (int pole = 0; pole < 64; pole++)
            {
                int radek = pole / 8;
                int sloupec = pole % 8;
                bool sude = (radek + sloupec) % 2 == 0;
                Rectangle oblast = new Rectangle(sloupec * velikostPolicka, radek * velikostPolicka, velikostPolicka, velikostPolicka);

                e.Graphics.FillRectangle(sude ? barvaSuda : barvaLicha, oblast);
                if (pole == vybranePole)
                {
                    e.Graphics.FillRectangle(barvaVyberu, oblast);
                }
                else if (pole == poleSachu)
                {
                    e.Graphics.FillRectangle(barvaSachu, oblast);
                }
                else if (posledniTah[pole])
                {
                    e.Graphics.FillRectangle(barvaPoslednihoTahu, oblast);
                }

                SolidBrush barvaSouradnic = sude ? barvaLicha : barvaSuda;
                if (sloupec == 0)
                {
                    e.Graphics.DrawString((8 - radek).ToString(), pismoSouradnic, barvaSouradnic, oblast.X + 1, oblast.Y + 1);
                }
                if (radek == 7)
                {
                    e.Graphics.DrawString(((char)('a' + sloupec)).ToString(), pismoSouradnic, barvaSouradnic, oblast.Right - velikostPolicka / 5, oblast.Bottom - velikostPolicka / 4);
                }

                bool figurkaVRuce = tahneSe && pole == tazenePole;
                if (!figurkaVRuce && obrazky.TryGetValue(figurky[pole], out Bitmap obrazek))
                {
                    e.Graphics.DrawImage(obrazek, oblast.X + okrajFigurky, oblast.Y + okrajFigurky, obrazek.Width, obrazek.Height);
                }
                if (mozneTahy[pole])
                {
                    kresleniMoznehoTahu(e.Graphics, oblast, figurky[pole] != TahFigurka.Prazdne);
                }
            }

            if (tahneSe)
            {
                Bitmap tazenaFigurka = obrazky[figurky[tazenePole]];
                e.Graphics.DrawImage(tazenaFigurka, poziceMysi.X - tazenaFigurka.Width / 2, poziceMysi.Y - tazenaFigurka.Height / 2, tazenaFigurka.Width, tazenaFigurka.Height);
            }
        }

        private void kresleniMoznehoTahu(Graphics graphics, Rectangle oblast, bool obsazene)
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (obsazene)
            {
                graphics.DrawEllipse(peroSebrani, Rectangle.Inflate(oblast, -okrajFigurky, -okrajFigurky));
            }
            else
            {
                int okraj = velikostPolicka / 3;
                graphics.FillEllipse(barvaTecky, Rectangle.Inflate(oblast, -okraj, -okraj));
            }
            graphics.SmoothingMode = SmoothingMode.None;
        }
    }
}
