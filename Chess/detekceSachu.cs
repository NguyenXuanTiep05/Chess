using System;
using System.Collections.Generic;

namespace šachys
{
    internal static class detekceSachu
    {
        public static bool jeKralSach(char[] figurky, bool bily)
        {
            int pole = Array.IndexOf(figurky, bily ? 'K' : 'k');
            return pole != -1 && jeNapadene(figurky, pole, !bily);
        }

        public static bool jeNapadene(char[] figurky, int pole, bool odBileho)
        {
            char dama = odBileho ? 'Q' : 'q';
            char vez = odBileho ? 'R' : 'r';
            char strelec = odBileho ? 'B' : 'b';
            char kun = odBileho ? 'N' : 'n';
            char kral = odBileho ? 'K' : 'k';
            char pesec = odBileho ? 'P' : 'p';

            for (int smer = 0; smer < 8; smer++)
            {
                foreach (int odkud in TahFigurka.Paprsky[pole * 8 + smer])
                {
                    char figurka = figurky[odkud];
                    if (figurka == TahFigurka.Prazdne)
                    {
                        continue;
                    }
                    if (figurka == dama || figurka == (smer < 4 ? vez : strelec))
                    {
                        return true;
                    }
                    break;
                }
            }

            foreach (int odkud in TahFigurka.TahyKone[pole])
            {
                if (figurky[odkud] == kun)
                {
                    return true;
                }
            }

            foreach (int odkud in TahFigurka.TahyKrale[pole])
            {
                if (figurky[odkud] == kral)
                {
                    return true;
                }
            }

            int radekPesce = pole / 8 + (odBileho ? 1 : -1);
            if (radekPesce < 0 || radekPesce > 7)
            {
                return false;
            }
            int sloupec = pole % 8;
            return (sloupec > 0 && figurky[radekPesce * 8 + sloupec - 1] == pesec)
                || (sloupec < 7 && figurky[radekPesce * 8 + sloupec + 1] == pesec);
        }

        public static List<TAH> tahyProtiSachuMatu(char[] figurky, bool bilyNaRade, StavPartie stav)
        {
            TAH[] tahy = new TAH[256];
            int pocet = TahFigurka.vypocetTahu(figurky, bilyNaRade, stav, false, tahy);
            List<TAH> legalniTahy = new List<TAH>();
            for (int i = 0; i < pocet; i++)
            {
                char[] poTahu = (char[])figurky.Clone();
                StavPartie stavPoTahu = stav;
                realizacePohybu.tahni(poTahu, tahy[i], ref stavPoTahu, bilyNaRade ? 'Q' : 'q');
                if (!jeKralSach(poTahu, bilyNaRade))
                {
                    legalniTahy.Add(tahy[i]);
                }
            }
            return legalniTahy;
        }
    }
}
