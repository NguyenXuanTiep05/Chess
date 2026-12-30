using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace šachys.Properties
{
    public partial class Povyseni : Form
    {
        private char vybranaFigurka;

        public Povyseni(bool bily)
        {
            InitializeComponent();
            BackColor = Barvy.Pozadi;
            vybranaFigurka = bily ? 'Q' : 'q';

            Dictionary<char, Bitmap> obrazky = TridaFigurky.nacistObrazky(76);
            foreach (Button button in Controls)
            {
                char figurka = button.Tag.ToString()[0];
                figurka = bily ? figurka : char.ToLower(figurka);
                button.Tag = figurka;
                button.Image = obrazky[figurka];
                button.BackColor = Barvy.PoleSude;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(246, 226, 130);
            }
        }

        public char vratitFigurku()
        {
            return vybranaFigurka;
        }

        private void PovyseniClick(object sender, EventArgs e)
        {
            vybranaFigurka = (char)(sender as Button).Tag;
            this.Close();
        }
    }
}
