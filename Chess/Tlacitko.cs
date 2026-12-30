using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace šachys
{
    internal class Tlacitko : Button
    {
        private bool podMysi = false;

        public Tlacitko(string text)
        {
            FlatStyle = FlatStyle.Flat;
            Text = text;
            BackColor = Barvy.PanelSvetly;
            ForeColor = Barvy.Text;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            podMysi = true;
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            podMysi = false;
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color barva = podMysi && Enabled ? ControlPaint.Light(BackColor, 0.2f) : BackColor;
            using SolidBrush vypln = new SolidBrush(barva);
            int zaobleni = Height / 4;
            e.Graphics.Clear(Barvy.Pozadi);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillRoundedRectangle(vypln, new Rectangle(0, 0, Width - 1, Height - 1), new Size(zaobleni, zaobleni));
            if (Focused && ShowFocusCues)
            {
                using Pen obrys = new Pen(Barvy.Text, 2);
                e.Graphics.DrawRoundedRectangle(obrys, new Rectangle(2, 2, Width - 5, Height - 5), new Size(zaobleni, zaobleni));
            }
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, Enabled ? ForeColor : Barvy.TextTlumeny,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
