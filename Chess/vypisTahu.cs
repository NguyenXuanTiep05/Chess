using System;
using System.Collections.Generic;

namespace šachys
{
    internal class vypisTahu
    {
        private List<string> historieHracihoPolePriPohybu = new List<string>();

        public string pridavaniTahuDoPole(char[] predTahem, char[] poTahu, TAH tah, bool castled, bool enPeasant, bool povyseni)
        {
            historieHracihoPolePriPohybu.Add(zmenaPoleNaString(poTahu));

            char figurka = predTahem[tah.Odkud];
            bool bilyNaRade = TahFigurka.jeBila(figurka);
            string konec = detekceSachu.jeKralSach(poTahu, !bilyNaRade) ? "+" : "";

            if (castled)
            {
                return (tah.Kam > tah.Odkud ? "O-O" : "O-O-O") + konec;
            }

            bool sebrana = enPeasant || predTahem[tah.Kam] != TahFigurka.Prazdne;
            string zacatek;
            if (char.ToLower(figurka) == 'p')
            {
                zacatek = sebrana ? sloupecPole(tah.Odkud) : "";
                if (povyseni)
                {
                    konec = $"=>{poTahu[tah.Kam]}{konec}";
                }
                if (enPeasant)
                {
                    konec = " e.p. " + konec;
                }
            }
            else
            {
                zacatek = figurka + rozliseniFigurky(predTahem, tah, bilyNaRade);
            }

            if (sebrana)
            {
                zacatek += "x";
            }
            return zacatek + sloupecPole(tah.Kam) + radekPole(tah.Kam) + konec;
        }

        private static string rozliseniFigurky(char[] figurky, TAH tah, bool bilyNaRade)
        {
            bool stejnaFigurka = false;
            bool stejnySloupec = false;
            bool stejnyRadek = false;
            foreach (TAH jinyTah in detekceSachu.tahyProtiSachuMatu(figurky, bilyNaRade, new StavPartie()))
            {
                if (jinyTah.Kam == tah.Kam && jinyTah.Odkud != tah.Odkud && figurky[jinyTah.Odkud] == figurky[tah.Odkud])
                {
                    stejnaFigurka = true;
                    stejnySloupec |= jinyTah.Odkud % 8 == tah.Odkud % 8;
                    stejnyRadek |= jinyTah.Odkud / 8 == tah.Odkud / 8;
                }
            }

            if (!stejnaFigurka)
            {
                return "";
            }
            if (!stejnySloupec)
            {
                return sloupecPole(tah.Odkud);
            }
            if (!stejnyRadek)
            {
                return radekPole(tah.Odkud);
            }
            return sloupecPole(tah.Odkud) + radekPole(tah.Odkud);
        }

        private static string sloupecPole(int pole)
        {
            return ((char)('a' + pole % 8)).ToString();
        }

        private static string radekPole(int pole)
        {
            return (8 - pole / 8).ToString();
        }

        public static string zmenaPoleNaString(char[] figurky)
        {
            string poleNaString = "";
            for (int pole = 0; pole < 64; pole++)
            {
                if (figurky[pole] != TahFigurka.Prazdne)
                {
                    poleNaString += $"{figurky[pole]}{pole / 8}{pole % 8}";
                }
            }
            return poleNaString;
        }

        public static char[] zmenaStringNaPole(string postaveniFigurek)
        {
            char[] figurky = new char[64];
            Array.Fill(figurky, TahFigurka.Prazdne);
            for (int i = 0; i < postaveniFigurek.Length; i += 3)
            {
                figurky[(postaveniFigurek[i + 1] - '0') * 8 + postaveniFigurek[i + 2] - '0'] = postaveniFigurek[i];
            }
            return figurky;
        }

        public void vymazPriKonci()
        {
            historieHracihoPolePriPohybu.Clear();
        }

        public List<string> vratitListPozici()
        {
            return historieHracihoPolePriPohybu;
        }

        public void sebratListPozic(List<string> temp)
        {
            historieHracihoPolePriPohybu = temp;
        }
    }
}
