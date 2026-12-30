using šachys.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace šachys
{
    public partial class Form1 : Form
    {
        const int velikostPolicka = 70;
        const int sirkaSachovnice = velikostPolicka * 8;
        const int vyskaSebranych = 36;
        const int okraj = 24;
        const int mezera = 12;
        const int sirkaPanelu = 260;
        const int vyskaTlacitka = 44;
        const int panelX = okraj + sirkaSachovnice + okraj;
        const int sachovniceY = okraj + vyskaSebranych + mezera;
        const int spodek = sachovniceY + sirkaSachovnice + mezera + vyskaSebranych;
        const int sirkaOkna = panelX + sirkaPanelu + okraj;
        const int vyskaOkna = spodek + okraj;
        const string PostaveniFigurek = "r00r07n01n06b02b05q03k04p10p11p12p13p14p15p16p17P60P61P62P63P64P65P66P67R70R77N71N76B72B75Q73K74";

        Stopwatch casomira = new Stopwatch();
        Timer aktualizaceCasomiry;

        ChessKomp ChessKomp = new ChessKomp();
        vypisTahu vypisTahu = new vypisTahu();

        Sachovnice sachovnice = new Sachovnice();
        SebraneFigurky cernySebran = new SebraneFigurky();
        SebraneFigurky bilySebran = new SebraneFigurky();
        SeznamTahu poleTahy = new SeznamTahu();
        Label stavHry = new Label();
        Label cas = new Label();
        Tlacitko OnOffAI = new Tlacitko("Počítač: zapnutý");
        Tlacitko HratSam = new Tlacitko("Nechat hrát počítač");
        Tlacitko Nacist = new Tlacitko("Načíst");
        Tlacitko Ulozit = new Tlacitko("Uložit");

        char[] figurky;
        List<int> posledniTahy = new List<int>();
        int vybranePole = -1;
        bool zrusitPoPusteni = false;
        StavPartie stav;
        List<ulong> odehranePozice = new List<ulong>();
        bool bilyNaRade = true;
        bool hratProtiAI = true;
        int aktualniPolicko = 0;
        bool pocitacHrajeSam = false;
        bool pocitacPremysli = false;

        public Form1()
        {
            InitializeComponent();
            kresleniHracihoPole();
            novaHra();

            aktualizaceCasomiry = new Timer();
            aktualizaceCasomiry.Interval = 1000;
            aktualizaceCasomiry.Tick += Tick;
            aktualizaceCasomiry.Start();
        }

        private void kresleniHracihoPole()
        {
            this.BackColor = Barvy.Pozadi;
            this.DoubleBuffered = true;
            this.ClientSize = new Size(sirkaOkna, vyskaOkna);
            this.MinimumSize = this.SizeFromClientSize(new Size(sirkaOkna / 2, vyskaOkna / 2));

            sachovnice.MouseDown += pole_MouseDown;
            sachovnice.MouseMove += pole_MouseMove;
            sachovnice.MouseUp += pole_MouseUp;
            stavHry.ForeColor = Barvy.TextTlumeny;
            cas.ForeColor = Barvy.Text;
            poleTahy.MouseClick += poleTahyIndex;
            HratSam.Click += HratSamClick;
            OnOffAI.BackColor = Barvy.PoleLiche;
            OnOffAI.Click += OnOff;
            Ulozit.Click += SaveXml;
            Nacist.Click += LoadXml;

            this.Controls.AddRange([sachovnice, stavHry, cas, HratSam, OnOffAI, Ulozit, Nacist, poleTahy, cernySebran, bilySebran]);
            this.Resize += (sender, e) => rozlozeni();
            rozlozeni();
        }

        private void rozlozeni()
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                return;
            }

            int policko = Math.Min(this.ClientSize.Width * velikostPolicka / sirkaOkna, this.ClientSize.Height * velikostPolicka / vyskaOkna);
            if (policko != aktualniPolicko)
            {
                aktualniPolicko = policko;
                zmenitVelikostObsahu();
            }

            const int ulozitY = spodek - vyskaTlacitka;
            const int onOffY = ulozitY - mezera - vyskaTlacitka;
            const int hratSamY = onOffY - mezera - vyskaTlacitka;
            const int seznamY = okraj + 88;
            const int sirkaPolovicniho = (sirkaPanelu - mezera) / 2;

            this.SuspendLayout();
            umistit(cernySebran, okraj, okraj, sirkaSachovnice, vyskaSebranych);
            umistit(sachovnice, okraj, sachovniceY, sirkaSachovnice, sirkaSachovnice);
            umistit(bilySebran, okraj, spodek - vyskaSebranych, sirkaSachovnice, vyskaSebranych);
            umistit(stavHry, panelX, okraj, sirkaPanelu, 26);
            umistit(cas, panelX - 6, okraj + 24, sirkaPanelu, 52);
            umistit(poleTahy, panelX, seznamY, sirkaPanelu, hratSamY - mezera - seznamY);
            umistit(HratSam, panelX, hratSamY, sirkaPanelu, vyskaTlacitka);
            umistit(OnOffAI, panelX, onOffY, sirkaPanelu, vyskaTlacitka);
            umistit(Ulozit, panelX, ulozitY, sirkaPolovicniho, vyskaTlacitka);
            umistit(Nacist, panelX + sirkaPolovicniho + mezera, ulozitY, sirkaPolovicniho, vyskaTlacitka);
            this.ResumeLayout();
        }

        private void umistit(Control prvek, int x, int y, int sirka, int vyska)
        {
            int posunX = (this.ClientSize.Width - zvetsit(sirkaOkna)) / 2;
            int posunY = (this.ClientSize.Height - zvetsit(vyskaOkna)) / 2;
            prvek.SetBounds(posunX + zvetsit(x), posunY + zvetsit(y), zvetsit(sirka), zvetsit(vyska));
        }

        private int zvetsit(int rozmer)
        {
            return rozmer * aktualniPolicko / velikostPolicka;
        }

        private void zmenitVelikostObsahu()
        {
            float meritko = (float)aktualniPolicko / velikostPolicka;
            Font pismoTlacitek = new Font("Segoe UI", 10.5f * meritko, FontStyle.Bold);
            HratSam.Font = pismoTlacitek;
            OnOffAI.Font = pismoTlacitek;
            Ulozit.Font = pismoTlacitek;
            Nacist.Font = pismoTlacitek;
            stavHry.Font = new Font("Segoe UI", 11f * meritko);
            poleTahy.Font = new Font("Segoe UI", 11f * meritko);
            cas.Font = new Font("Segoe UI", 26f * meritko, FontStyle.Bold);

            sachovnice.nastavVelikost(aktualniPolicko);
            cernySebran.nastavVelikost(zvetsit(vyskaSebranych - 4));
            bilySebran.nastavVelikost(zvetsit(vyskaSebranych - 4));
        }

        private void Tick(object sender, EventArgs e)
        {
            if (casomira.IsRunning)
            {
                cas.Text = casomira.Elapsed.ToString(@"mm\:ss");
            }
        }

        private void OnOff(object sender, EventArgs e)
        {
            hratProtiAI = !hratProtiAI;
            OnOffAI.Text = hratProtiAI ? "Počítač: zapnutý" : "Počítač: vypnutý";
            OnOffAI.BackColor = hratProtiAI ? Barvy.PoleLiche : Barvy.PanelSvetly;
        }

        private void HratSamClick(object sender, EventArgs e)
        {
            nastavHraniSam(!pocitacHrajeSam);
            if (pocitacHrajeSam && !pocitacPremysli)
            {
                prohlednoutTah(vypisTahu.vratitListPozici().Count - 1);
                zrusitVyber();
                casomira.Start();
                hratSam();
            }
        }

        private void nastavHraniSam(bool hrajeSam)
        {
            pocitacHrajeSam = hrajeSam;
            HratSam.Text = hrajeSam ? "Zastavit počítač" : "Nechat hrát počítač";
            HratSam.BackColor = hrajeSam ? Barvy.PoleLiche : Barvy.PanelSvetly;
        }

        private async void hratSam()
        {
            while (pocitacHrajeSam)
            {
                await tahPocitace();
            }
        }

        private void poleTahyIndex(object sender, MouseEventArgs e)
        {
            prohlednoutTah(poleTahy.tahNaPozici(e.Location));
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Left:
                    prohlednoutTah(poleTahy.vratitVybranyTah() - 1);
                    return true;
                case Keys.Right:
                    prohlednoutTah(poleTahy.vratitVybranyTah() + 1);
                    return true;
                case Keys.Escape:
                    zrusitVyber();
                    return true;
                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        private void prohlednoutTah(int tah)
        {
            if (tah < 0 || tah >= vypisTahu.vratitListPozici().Count || pocitacPremysli)
            {
                return;
            }
            zrusitVyber();
            poleTahy.vyberTah(tah);
            zobrazitPozici(tah);
        }

        private void zobrazitPozici(int tah)
        {
            List<string> historie = vypisTahu.vratitListPozici();
            string predTahem = tah > 0 ? historie[tah - 1] : PostaveniFigurek;
            sachovnice.kresleniFigurek(vypisTahu.zmenaStringNaPole(predTahem), vypisTahu.zmenaStringNaPole(historie[tah]));
            sachovnice.Enabled = tah == historie.Count - 1;
            aktualizovatStav();
        }

        private void aktualizovatStav()
        {
            if (!sachovnice.Enabled)
            {
                stavHry.Text = "Prohlížíte starší tah";
            }
            else if (pocitacPremysli)
            {
                stavHry.Text = "Počítač přemýšlí…";
            }
            else
            {
                stavHry.Text = bilyNaRade ? "Na tahu je bílý" : "Na tahu je černý";
            }
        }

        private void pole_MouseDown(object sender, MouseEventArgs e)
        {
            if (pocitacPremysli)
            {
                return;
            }
            if (e.Button != MouseButtons.Left)
            {
                zrusitVyber();
                return;
            }

            int pole = sachovnice.poleNaPozici(e.Location);
            if (vybranePole != -1 && zahratTah(vybranePole, pole))
            {
                dokoncitTah();
                return;
            }
            if (!jeNaRade(figurky[pole]))
            {
                zrusitVyber();
                return;
            }

            zrusitPoPusteni = pole == vybranePole;
            vybranePole = pole;
            mozneTahy();
            sachovnice.zacitTazeni(pole);
        }

        private void pole_MouseMove(object sender, MouseEventArgs e)
        {
            int pole = sachovnice.poleNaPozici(e.Location);
            bool lzeVybrat = !pocitacPremysli && pole != -1 && jeNaRade(figurky[pole]);
            sachovnice.Cursor = lzeVybrat ? Cursors.Hand : Cursors.Default;
        }

        private void pole_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || !sachovnice.ukoncitTazeni() || vybranePole == -1)
            {
                return;
            }

            int pole = sachovnice.poleNaPozici(e.Location);
            if (pole == vybranePole)
            {
                if (zrusitPoPusteni)
                {
                    zrusitVyber();
                }
            }
            else if (pole != -1 && zahratTah(vybranePole, pole))
            {
                dokoncitTah();
            }
        }

        private async void dokoncitTah()
        {
            casomira.Start();
            if (konecHry() || !hratProtiAI)
            {
                return;
            }

            await tahPocitace();
            hratSam();
        }

        private async Task tahPocitace()
        {
            nastavPremysleni(true);
            Task nejkratsiCekani = Task.Delay(pocitacHrajeSam ? 200 : 0);
            TAH tah = await Task.Run(() => ChessKomp.AI(figurky, bilyNaRade, stav, odehranePozice, posledniTahy));
            await nejkratsiCekani;
            nastavPremysleni(false);

            provedTah(tah, bilyNaRade ? 'Q' : 'q');
            konecHry();
        }

        private void nastavPremysleni(bool premysli)
        {
            pocitacPremysli = premysli;
            Nacist.Enabled = !premysli;
            Ulozit.Enabled = !premysli;
            aktualizovatStav();
        }

        private void zrusitVyber()
        {
            vybranePole = -1;
            sachovnice.ukoncitTazeni();
            sachovnice.vyberPole(-1, []);
        }

        private bool jeNaRade(char figurka)
        {
            return bilyNaRade ? TahFigurka.jeBila(figurka) : TahFigurka.jeCerna(figurka);
        }

        private void mozneTahy()
        {
            List<int> cile = new List<int>();
            foreach (TAH tah in detekceSachu.tahyProtiSachuMatu(figurky, bilyNaRade, stav))
            {
                if (tah.Odkud == vybranePole)
                {
                    cile.Add(tah.Kam);
                    if (realizacePohybu.jeCasteling(figurky[tah.Odkud], tah))
                    {
                        cile.Add(tah.Kam > tah.Odkud ? tah.Odkud + 2 : tah.Odkud - 2);
                    }
                }
            }
            sachovnice.vyberPole(vybranePole, cile);
        }

        private bool zahratTah(int odkud, int kam)
        {
            if (char.ToLower(figurky[odkud]) == 'r' && char.ToLower(figurky[kam]) == 'k')
            {
                (odkud, kam) = (kam, odkud);
            }
            else if (char.ToLower(figurky[odkud]) == 'k' && Math.Abs(odkud - kam) == 2)
            {
                kam = kam > odkud ? odkud + 3 : odkud - 4;
            }

            if (!detekceSachu.tahyProtiSachuMatu(figurky, bilyNaRade, stav).Any(tah => tah.Odkud == odkud && tah.Kam == kam))
            {
                return false;
            }

            zrusitVyber();
            char povysenaFigurka = TahFigurka.Prazdne;
            if (realizacePohybu.jePovyseni(figurky[odkud], kam))
            {
                using Povyseni povyseni = new Povyseni(bilyNaRade);
                povyseni.ShowDialog(this);
                povysenaFigurka = povyseni.vratitFigurku();
            }
            provedTah(new TAH(odkud, kam), povysenaFigurka);
            return true;
        }

        private void provedTah(TAH tah, char povysenaFigurka)
        {
            char figurka = figurky[tah.Odkud];
            bool castled = realizacePohybu.jeCasteling(figurka, tah);
            bool enPeasant = realizacePohybu.jeEnPeasant(figurka, tah, stav.EnPeasant);
            bool povyseni = realizacePohybu.jePovyseni(figurka, tah.Kam);

            char[] poTahu = (char[])figurky.Clone();
            char sebranaFigurka = realizacePohybu.tahni(poTahu, tah, ref stav, povysenaFigurka);

            poleTahy.pridejTah(vypisTahu.pridavaniTahuDoPole(figurky, poTahu, tah, castled, enPeasant, povyseni));
            sachovnice.kresleniFigurek(figurky, poTahu);

            if (sebranaFigurka != TahFigurka.Prazdne)
            {
                (bilyNaRade ? bilySebran : cernySebran).pridejFigurku(sebranaFigurka);
            }

            figurky = poTahu;
            posledniTahy.Add(tah.Kam);
            bilyNaRade = !bilyNaRade;
            if (stav.TahyBezSebrani == 0)
            {
                odehranePozice.Clear();
            }
            odehranePozice.Add(stav.Klic);
            aktualizovatStav();
        }

        private bool konecHry()
        {
            string vysledek = "½–½";
            string zprava;
            if (detekceSachu.tahyProtiSachuMatu(figurky, bilyNaRade, stav).Count == 0)
            {
                zprava = "No nic remíza";
                if (detekceSachu.jeKralSach(figurky, bilyNaRade))
                {
                    string vyherce = !bilyNaRade ? "BÍLÝ" : "ČERNÝ";
                    vysledek = !bilyNaRade ? "1–0" : "0–1";
                    zprava = $"Šachmat, {vyherce} vyhrál!!!!!!! [*_*]";
                }
            }
            else if (SachmatRemiza.nedostatekMaterialu(figurky))
            {
                zprava = "No nic remíza | Nedostatek materiálu";
            }
            else if (odehranePozice.Count(klic => klic == stav.Klic) >= 3)
            {
                zprava = "No nic remíza | Třikrát stejná pozice";
            }
            else if (stav.TahyBezSebrani >= ChessKomp.MaxTahuBezSebrani)
            {
                zprava = "No nic remíza | 50 tahů bez sebrání figurky";
            }
            else
            {
                return false;
            }

            poleTahy.pridejTah(vysledek);
            MessageBox.Show(zprava);
            novaHra();
            return true;
        }

        private void novaHra()
        {
            nastavHraniSam(false);
            casomira.Reset();
            cas.Text = "00:00";
            posledniTahy.Clear();
            cernySebran.vymazFigurky();
            bilySebran.vymazFigurky();
            poleTahy.vymazTahy();
            vypisTahu.vymazPriKonci();
            bilyNaRade = true;
            figurky = vypisTahu.zmenaStringNaPole(PostaveniFigurek);
            stav = new StavPartie { Casteling = 15 };
            stav.Klic = KlicePozice.vypocetKlice(figurky, bilyNaRade, stav);
            odehranePozice.Clear();
            odehranePozice.Add(stav.Klic);
            zrusitVyber();
            sachovnice.kresleniFigurek(figurky, figurky);
            sachovnice.Enabled = true;
            aktualizovatStav();
        }

        private void LoadXml(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "XML Files|*.xml",
                Title = "Načti save"

            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    XDocument xmlDocument = XDocument.Load(openFileDialog.FileName);

                    novaHra();
                    figurky = vypisTahu.zmenaStringNaPole(xmlDocument.Root.Name.LocalName);
                    var pozice = xmlDocument.Descendants("Pozice").Elements("Item").Select(item => item.Value).ToList();
                    vypisTahu.sebratListPozic(pozice);

                    var tahy = xmlDocument.Descendants("Tahy").Elements("Item").Select(item => item.Value).ToList();
                    foreach (var v in tahy)
                    {
                        poleTahy.pridejTah(v);
                    }

                    var bilyNaRade1 = xmlDocument.Descendants("bilyNaRade").FirstOrDefault()?.Value;
                    var kingBMove1 = xmlDocument.Descendants("KingBMove").FirstOrDefault()?.Value;
                    var kingWMove1 = xmlDocument.Descendants("KingWMove").FirstOrDefault()?.Value;
                    bilyNaRade = Convert.ToBoolean(bilyNaRade1);

                    var rookMoves1 = xmlDocument.Descendants("RookMoves").Elements("Item").Select(item => item.Value).ToList();
                    stav = new StavPartie();
                    for (int i = 0; i < rookMoves1.Count; i++)
                    {
                        bool bilaVez = i >= 2;
                        bool kralSePohnul = Convert.ToBoolean(bilaVez ? kingWMove1 : kingBMove1);
                        if (!kralSePohnul && rookMoves1[i] != "N" && figurky[realizacePohybu.RohyVezi[i]] == (bilaVez ? 'R' : 'r') && figurky[bilaVez ? 60 : 4] == (bilaVez ? 'K' : 'k'))
                        {
                            stav.Casteling |= 1 << i;
                        }
                    }

                    var cernyCapturedString1 = xmlDocument.Descendants("cernyCapturedString").Elements("Item").Select(item => item.Value).ToList();
                    foreach(var c in cernyCapturedString1)
                    {
                        cernySebran.pridejFigurku(c[0]);
                    }

                    var bilyCapturedString1 = xmlDocument.Descendants("bilyCapturedString").Elements("Item").Select(item => item.Value).ToList();
                    foreach (var c in bilyCapturedString1)
                    {
                        bilySebran.pridejFigurku(c[0]);
                    }

                    var Enpeasant1 = xmlDocument.Descendants("Enpeasant").Elements("Item").Select(item => item.Value).ToList();
                    stav.EnPeasant = Convert.ToInt32(Enpeasant1[0]) * 8 + Convert.ToInt32(Enpeasant1[1]);
                    stav.TahyBezSebrani = Convert.ToInt32(xmlDocument.Descendants("TahyBezSebrani").FirstOrDefault()?.Value);
                    stav.Klic = KlicePozice.vypocetKlice(figurky, bilyNaRade, stav);

                    var odehranePozice1 = xmlDocument.Descendants("OdehranePozice").Elements("Item").Select(item => ulong.Parse(item.Value)).ToList();
                    odehranePozice = odehranePozice1.Count > 0 ? odehranePozice1 : new List<ulong> { stav.Klic };

                    var minTahy = xmlDocument.Descendants("Minuletahy").Elements("Item").Select(item => item.Value).ToList();
                    foreach(var c in minTahy)
                    {
                        posledniTahy.Add((c[0] - '0') * 8 + c[1] - '0');
                    }

                    zobrazitPozici(pozice.Count - 1);
                    MessageBox.Show("\n" + openFileDialog.FileName, "Soubor se úspěšně načetl");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Chyba při načtení: " + ex.Message);
                }
            }
        }

        private void SaveXml(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "XML Files|*.xml",
                Title = "Ulož si hru"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    List<string> tahy = poleTahy.vratitTahy();
                    List<string> pozice = vypisTahu.vratitListPozici();
                    List<string> RookMovesTemp = new List<string>();
                    for (int i = 0; i < 4; i++)
                    {
                        RookMovesTemp.Add((stav.Casteling & (1 << i)) != 0 ? "A" : "N");
                    }

                    List<string> MinTahy = new List<string>();
                    foreach (int pole in posledniTahy)
                    {
                        MinTahy.Add($"{pole / 8}{pole % 8}");
                    }

                    XDocument xmlDocument = new XDocument(
                        new XElement(pozice[pozice.Count - 1],
                            new XElement("Pozice", pozice.Select(p => new XElement("Item", p))),
                            new XElement("Tahy", tahy.Select(t => new XElement("Item", t))),
                            new XElement("bilyNaRade", [bilyNaRade]),
                            new XElement("KingBMove", [(stav.Casteling & 3) == 0]),
                            new XElement("KingWMove", [(stav.Casteling & 12) == 0]),
                            new XElement("RookMoves", RookMovesTemp.Select(t => new XElement("Item", t))),
                            new XElement("cernyCapturedString", cernySebran.vratitFigurky().Select(t => new XElement("Item", t))),
                            new XElement("bilyCapturedString", bilySebran.vratitFigurky().Select(t => new XElement("Item", t))),
                            new XElement("Enpeasant", new XElement("Item", stav.EnPeasant / 8), new XElement("Item", stav.EnPeasant % 8)),
                            new XElement("CisloTahu", posledniTahy.Count),
                            new XElement("Minuletahy", MinTahy.Select(p => new XElement("Item", p))),
                            new XElement("TahyBezSebrani", stav.TahyBezSebrani),
                            new XElement("OdehranePozice", odehranePozice.Select(p => new XElement("Item", p)))
                        )
                    );
                    xmlDocument.Save(saveFileDialog.FileName);
                    MessageBox.Show("Uloženo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error při uložení: " + ex.Message, "Error");
                }
            }
        }
    }
}
