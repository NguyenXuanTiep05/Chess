using System.Collections.Generic;

namespace šachys
{
    internal static class TahFigurka
    {
        public const char Prazdne = ' ';

        public static readonly int[][] TahyKone = vytvorSkoky([-1, -2, 1, -2, -1, 2, 1, 2, -2, 1, -2, -1, 2, 1, 2, -1]);
        public static readonly int[][] TahyKrale = vytvorSkoky([0, -1, 0, 1, 1, 0, -1, 0, -1, 1, 1, 1, 1, -1, -1, -1]);
        public static readonly int[][] Paprsky = vytvorPaprsky([-1, 0, 1, 0, 0, 1, 0, -1, -1, 1, 1, -1, -1, -1, 1, 1]);

        public static bool jeBila(char figurka)
        {
            return figurka < 'a' && figurka != Prazdne;
        }

        public static bool jeCerna(char figurka)
        {
            return figurka >= 'a';
        }

        public static int vypocetTahu(char[] figurky, bool bilyNaRade, StavPartie stav, bool jenSebrani, TAH[] tahy)
        {
            int pocet = 0;
            for (int pole = 0; pole < 64; pole++)
            {
                char figurka = figurky[pole];
                if (bilyNaRade ? !jeBila(figurka) : !jeCerna(figurka))
                {
                    continue;
                }

                switch (figurka)
                {
                    case 'P':
                    case 'p':
                        pocet = tahyPesce(figurky, pole, bilyNaRade, jenSebrani, tahy, pocet);
                        break;
                    case 'N':
                    case 'n':
                        pocet = tahySkokem(figurky, pole, TahyKone[pole], bilyNaRade, jenSebrani, tahy, pocet);
                        break;
                    case 'K':
                    case 'k':
                        pocet = tahySkokem(figurky, pole, TahyKrale[pole], bilyNaRade, jenSebrani, tahy, pocet);
                        break;
                    case 'R':
                    case 'r':
                        pocet = tahyPaprskem(figurky, pole, 0, 4, bilyNaRade, jenSebrani, tahy, pocet);
                        break;
                    case 'B':
                    case 'b':
                        pocet = tahyPaprskem(figurky, pole, 4, 8, bilyNaRade, jenSebrani, tahy, pocet);
                        break;
                    case 'Q':
                    case 'q':
                        pocet = tahyPaprskem(figurky, pole, 0, 8, bilyNaRade, jenSebrani, tahy, pocet);
                        break;
                }
            }

            if (stav.EnPeasant != 0)
            {
                pocet = tahyEnPeasant(figurky, stav.EnPeasant, bilyNaRade, tahy, pocet);
            }
            if (!jenSebrani)
            {
                pocet = tahyCasteling(figurky, stav.Casteling, bilyNaRade, tahy, pocet);
            }
            return pocet;
        }

        private static int tahyEnPeasant(char[] figurky, int enPeasant, bool bily, TAH[] tahy, int pocet)
        {
            char pesec = bily ? 'P' : 'p';
            int polePodCilem = enPeasant + (bily ? 8 : -8);
            if (enPeasant % 8 > 0 && figurky[polePodCilem - 1] == pesec)
            {
                tahy[pocet++] = new TAH(polePodCilem - 1, enPeasant);
            }
            if (enPeasant % 8 < 7 && figurky[polePodCilem + 1] == pesec)
            {
                tahy[pocet++] = new TAH(polePodCilem + 1, enPeasant);
            }
            return pocet;
        }

        private static int tahyCasteling(char[] figurky, int casteling, bool bily, TAH[] tahy, int pocet)
        {
            int poleKrale = bily ? 60 : 4;
            int prvniRoh = bily ? 2 : 0;
            for (int roh = prvniRoh; roh < prvniRoh + 2; roh++)
            {
                int poleVeze = realizacePohybu.RohyVezi[roh];
                if ((casteling & (1 << roh)) != 0 && realizacePohybu.muzeCasteling(figurky, poleKrale, poleVeze))
                {
                    tahy[pocet++] = new TAH(poleKrale, poleVeze);
                }
            }
            return pocet;
        }

        private static int tahyPesce(char[] figurky, int pole, bool bily, bool jenSebrani, TAH[] tahy, int pocet)
        {
            int radek = pole / 8;
            int sloupec = pole % 8;
            int krok = bily ? -8 : 8;
            int predPolem = pole + krok;
            if (predPolem < 0 || predPolem > 63)
            {
                return pocet;
            }

            if (sloupec > 0 && jeSouper(figurky[predPolem - 1], bily))
            {
                tahy[pocet++] = new TAH(pole, predPolem - 1);
            }
            if (sloupec < 7 && jeSouper(figurky[predPolem + 1], bily))
            {
                tahy[pocet++] = new TAH(pole, predPolem + 1);
            }

            bool povyseni = predPolem < 8 || predPolem > 55;
            if (figurky[predPolem] != Prazdne || (jenSebrani && !povyseni))
            {
                return pocet;
            }
            tahy[pocet++] = new TAH(pole, predPolem);

            if (!jenSebrani && radek == (bily ? 6 : 1) && figurky[predPolem + krok] == Prazdne)
            {
                tahy[pocet++] = new TAH(pole, predPolem + krok);
            }
            return pocet;
        }

        private static int tahySkokem(char[] figurky, int pole, int[] cile, bool bily, bool jenSebrani, TAH[] tahy, int pocet)
        {
            foreach (int kam in cile)
            {
                char cil = figurky[kam];
                if (cil == Prazdne ? !jenSebrani : jeSouper(cil, bily))
                {
                    tahy[pocet++] = new TAH(pole, kam);
                }
            }
            return pocet;
        }

        private static int tahyPaprskem(char[] figurky, int pole, int odSmeru, int doSmeru, bool bily, bool jenSebrani, TAH[] tahy, int pocet)
        {
            for (int smer = odSmeru; smer < doSmeru; smer++)
            {
                foreach (int kam in Paprsky[pole * 8 + smer])
                {
                    char cil = figurky[kam];
                    if (cil == Prazdne)
                    {
                        if (!jenSebrani)
                        {
                            tahy[pocet++] = new TAH(pole, kam);
                        }
                        continue;
                    }
                    if (jeSouper(cil, bily))
                    {
                        tahy[pocet++] = new TAH(pole, kam);
                    }
                    break;
                }
            }
            return pocet;
        }

        private static bool jeSouper(char figurka, bool bily)
        {
            return bily ? jeCerna(figurka) : jeBila(figurka);
        }

        private static int[][] vytvorSkoky(int[] posuny)
        {
            int[][] skoky = new int[64][];
            for (int pole = 0; pole < 64; pole++)
            {
                List<int> cile = new List<int>();
                for (int i = 0; i < posuny.Length; i += 2)
                {
                    int y = pole / 8 + posuny[i];
                    int x = pole % 8 + posuny[i + 1];
                    if (y >= 0 && y < 8 && x >= 0 && x < 8)
                    {
                        cile.Add(y * 8 + x);
                    }
                }
                skoky[pole] = cile.ToArray();
            }
            return skoky;
        }

        private static int[][] vytvorPaprsky(int[] smery)
        {
            int[][] paprsky = new int[64 * 8][];
            for (int pole = 0; pole < 64; pole++)
            {
                for (int smer = 0; smer < 8; smer++)
                {
                    List<int> cile = new List<int>();
                    int y = pole / 8 + smery[smer * 2];
                    int x = pole % 8 + smery[smer * 2 + 1];
                    while (y >= 0 && y < 8 && x >= 0 && x < 8)
                    {
                        cile.Add(y * 8 + x);
                        y += smery[smer * 2];
                        x += smery[smer * 2 + 1];
                    }
                    paprsky[pole * 8 + smer] = cile.ToArray();
                }
            }
            return paprsky;
        }
    }
}
