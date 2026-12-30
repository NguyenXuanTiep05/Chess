using System;
using System.Numerics;

namespace šachys
{
    internal static class evaluaceFigurek
    {
        public const int PawnValue = 100;
        public const int KnightValue = 340;
        public const int BishopValue = 370;
        public const int RookValue = 500;
        public const int QueenValue = 1100;

        private static readonly int[,] pawn =
        {
            {  0,   0,   0,   0,   0,   0,   0,   0 },
            { 50,  50,  50,  50,  50,  50,  50,  50 },
            { 10,  10,  20,  30,  30,  20,  10,  10 },
            {  5,   5,  10,  25,  25,  10,   5,   5 },
            {  0,   0,   0,  20,  20,   0,   0,   0 },
            {  5,  -5, -10,   0,   0, -10,  -5,   5 },
            {  5,  10,  10, -20, -20,  10,  10,   5 },
            {  0,   0,   0,   0,   0,   0,   0,   0 }
        };

        private static readonly int[,] PawnsEnd =
        {
            {  0,   0,   0,   0,   0,   0,   0,   0 },
            { 40,  40,  40,  40,  40,  40,  40,  40 },
            { 30,  30,  30,  30,  30,  30,  30,  30 },
            { 20,  20,  20,  20,  20,  20,  20,  20 },
            { 10,  10,  10,  10,  10,  10,  10,  10 },
            {  5,   5,   5,   5,   5,   5,   5,   5 },
            {  0,   0,   0,   0,   0,   0,   0,   0 },
            {  0,   0,   0,   0,   0,   0,   0,   0 }
        };

        private static readonly int[,] Rooks =
        {
            {  0,   0,   5,  10,  10,   5,   0,   0 },
            { -5,   0,   0,   0,   0,   0,   0,  -5 },
            { -5,   0,   0,   0,   0,   0,   0,  -5 },
            { -5,   0,   0,   0,   0,   0,   0,  -5 },
            { -5,   0,   0,   0,   0,   0,   0,  -5 },
            { -5,   0,   0,   0,   0,   0,   0,  -5 },
            {  5,  10,  10,  10,  10,  10,  10,   5 },
            {  0,   0,   0,   5,   5,   0,   0,   0 }
        };

        private static readonly int[,] Knights =
        {
            {-50, -40, -30, -30, -30, -30, -40, -50 },
            {-40, -20,   0,   5,   5,   0, -20, -40 },
            {-30,   5,  10,  15,  15,  10,   5, -30 },
            {-30,  10,  15,  20,  20,  15,  10, -30 },
            {-30,   5,  15,  20,  20,  15,   5, -30 },
            {-30,   0,  10,  15,  15,  10,   0, -30 },
            {-40, -20,   0,   0,   0,   0, -20, -40 },
            {-50, -40, -30, -30, -30, -30, -40, -50 }
        };

        private static readonly int[,] Bishops =
        {
            {-20, -10, -10, -10, -10, -10, -10, -20 },
            {-10,   0,   0,   0,   0,   0,   0, -10 },
            {-10,   0,   5,  10,  10,   5,   0, -10 },
            {-10,   5,   5,  10,  10,   5,   5, -10 },
            {-10,   0,  10,  10,  10,  10,   0, -10 },
            {-10,  10,  10,  10,  10,  10,  10, -10 },
            {-10,   5,   0,   0,   0,   0,   5, -10 },
            {-20, -10, -10, -10, -10, -10, -10, -20 }
        };

        private static readonly int[,] Queens =
        {
            {-20, -10, -10,  -5,  -5, -10, -10, -20 },
            {-10,   0,   5,   0,   0,   0,   0, -10 },
            {-10,   5,   5,   5,   5,   5,   0, -10 },
            { -5,   0,   5,   5,   5,   5,   0,  -5 },
            {  0,   0,   5,   5,   5,   5,   0,  -5 },
            {-10,   5,   5,   5,   5,   5,   0, -10 },
            {-10,   0,   5,   0,   0,   0,   0, -10 },
            {-20, -10, -10,  -5,  -5, -10, -10, -20 }
        };

        private static readonly int[,] KingStart =
        {
            {-30, -40, -40, -50, -50, -40, -40, -30 },
            {-30, -40, -40, -50, -50, -40, -40, -30 },
            {-30, -40, -40, -50, -50, -40, -40, -30 },
            {-30, -40, -40, -50, -50, -40, -40, -30 },
            {-20, -30, -30, -40, -40, -30, -30, -20 },
            {-10, -20, -20, -20, -20, -20, -20, -10 },
            { 20,  20,   0,   0,   0,   0,  20,  20 },
            { 20,  30,  10,   0,   0,  10,  30,  20 }
        };

        private static readonly int[,] KingEnd =
        {
            {-50, -30, -30, -30, -30, -30, -30, -50 },
            {-30, -20, -10, -10, -10, -10, -20, -30 },
            {-30, -10,  20,  30,  30,  20, -10, -30 },
            {-30, -10,  30,  40,  40,  30, -10, -30 },
            {-30, -10,  30,  40,  40,  30, -10, -30 },
            {-30, -10,  20,  30,  30,  20, -10, -30 },
            {-30, -20, -10, -10, -10, -10, -20, -30 },
            {-50, -30, -30, -30, -30, -30, -30, -50 }
        };

        private const int BezPesce = 8;
        private const int CelaFaze = 24;

        private const int IzolovanyZacatek = 10;
        private const int IzolovanyKonec = 22;
        private const int ZdvojenyZacatek = 5;
        private const int ZdvojenyKonec = 15;
        private const int KrytyPesec = 5;
        private const int BlokovanyPesec = 30;
        private const int KralUVolnehoPesce = 6;

        private const int DvojiceStrelcuZacatek = 20;
        private const int DvojiceStrelcuKonec = 40;
        private const int PevnyJezdec = 30;
        private const int VezVolnySloupec = 22;
        private const int VezPolovolnySloupec = 16;
        private const int VezSedmaRadaZacatek = 10;
        private const int VezSedmaRadaKonec = 25;

        private const int HrozbaPescem = 40;
        private const int VolnySloupecUKrale = 45;
        private const int VzdalenyPesecUKrale = 15;
        private const int UtokNaKraleDelitel = 5;
        private const int NejvetsiUtokNaKrale = 400;
        private const int BonusZaTah = 10;

        private static readonly int[] volnyPesecZacatek = [0, -10, -10, 5, 10, 70, 150, 0];
        private static readonly int[] volnyPesecKonec = [0, 25, 30, 50, 75, 110, 150, 0];

        private static readonly int[] figurkyZacatek = [PawnValue, KnightValue, BishopValue, RookValue, QueenValue];
        private static readonly int[] figurkyKonec = [75, 340, 355, 585, 1100];

        private static readonly int[] hodnotyZacatek = vytvorHodnoty(figurkyZacatek, pawn, KingStart);
        private static readonly int[] hodnotyKonec = vytvorHodnoty(figurkyKonec, PawnsEnd, KingEnd);
        private static readonly ulong[] skokyKone = vytvorMasky(TahFigurka.TahyKone);
        private static readonly ulong[] okoliKrale = vytvorMasky(TahFigurka.TahyKrale);

        public static int hodnotaFigurky(char figurka)
        {
            switch (figurka)
            {
                case 'P':
                case 'p':
                    return PawnValue;
                case 'N':
                case 'n':
                    return KnightValue;
                case 'B':
                case 'b':
                    return BishopValue;
                case 'R':
                case 'r':
                    return RookValue;
                case 'Q':
                case 'q':
                    return QueenValue;
                default:
                    return 0;
            }
        }

        public static int evaluate(char[] figurky, bool bilyNaRade)
        {
            Span<int> obsazenaPole = stackalloc int[64];
            Span<int> pesciBily = stackalloc int[10];
            Span<int> pesciCerny = stackalloc int[10];
            pesciBily.Fill(BezPesce);
            pesciCerny.Fill(BezPesce);
            Strana bily = new Strana();
            Strana cerny = new Strana();
            int pocet = 0;

            for (int pole = 0; pole < 64; pole++)
            {
                char figurka = figurky[pole];
                if (figurka == TahFigurka.Prazdne)
                {
                    continue;
                }
                obsazenaPole[pocet++] = pole;
                if (TahFigurka.jeBila(figurka))
                {
                    pridejDoStrany(ref bily, pesciBily, figurka, pole, true);
                }
                else
                {
                    pridejDoStrany(ref cerny, pesciCerny, char.ToUpper(figurka), pole, false);
                }
            }

            for (int i = 0; i < pocet; i++)
            {
                int pole = obsazenaPole[i];
                char figurka = figurky[pole];
                if (TahFigurka.jeBila(figurka))
                {
                    ohodnotFigurku(figurky, figurka, pole, true, ref bily, cerny, pesciBily, pesciCerny);
                }
                else
                {
                    ohodnotFigurku(figurky, char.ToUpper(figurka), pole, false, ref cerny, bily, pesciCerny, pesciBily);
                }
            }
            ohodnotStranu(ref bily, cerny, pesciBily, pesciCerny);
            ohodnotStranu(ref cerny, bily, pesciCerny, pesciBily);

            int zacatek = bily.Zacatek - cerny.Zacatek;
            int konec = bily.Konec - cerny.Konec;
            int faze = Math.Min(bily.Faze + cerny.Faze, CelaFaze);
            int skore = (zacatek * faze + konec * (CelaFaze - faze)) / CelaFaze;
            skore = skore > 0 ? upravVyhru(skore, bily, cerny) : -upravVyhru(-skore, cerny, bily);
            return skore + (bilyNaRade ? BonusZaTah : -BonusZaTah);
        }

        private static void pridejDoStrany(ref Strana strana, Span<int> pesci, char figurka, int pole, bool bily)
        {
            strana.Figurky |= 1UL << pole;
            switch (figurka)
            {
                case 'P':
                    int sloupec = pole % 8;
                    int predPolem = pole + (bily ? -8 : 8);
                    strana.Pesci |= 1UL << pole;
                    pesci[sloupec + 1] = Math.Min(pesci[sloupec + 1], radekStrany(pole, bily));
                    if (sloupec > 0)
                    {
                        strana.UtokPescu |= 1UL << (predPolem - 1);
                    }
                    if (sloupec < 7)
                    {
                        strana.UtokPescu |= 1UL << (predPolem + 1);
                    }
                    break;
                case 'N':
                    strana.Faze++;
                    break;
                case 'B':
                    strana.Faze++;
                    strana.PocetStrelcu++;
                    break;
                case 'R':
                    strana.Faze += 2;
                    break;
                case 'Q':
                    strana.Faze += 4;
                    break;
                case 'K':
                    strana.Kral = pole;
                    break;
            }
        }

        private static void ohodnotFigurku(char[] figurky, char figurka, int pole, bool bily, ref Strana strana, in Strana souper, Span<int> pesci, Span<int> pesciSoupere)
        {
            int poleTabulky = bily ? pole : pole ^ 56;
            strana.Zacatek += hodnotyZacatek[figurka * 64 + poleTabulky];
            strana.Konec += hodnotyKonec[figurka * 64 + poleTabulky];

            int sloupec = pole % 8 + 1;
            int radek = radekStrany(pole, bily);
            switch (figurka)
            {
                case 'P':
                    ohodnotPesce(figurky, pole, bily, ref strana, souper, pesci, pesciSoupere);
                    break;
                case 'N':
                    pridejPohyb(ref strana, souper, skokyKone[pole], 4, 3, 2, 4);
                    bool kryty = (strana.UtokPescu & (1UL << pole)) != 0;
                    if (kryty && radek >= 3 && radek <= 5 && 7 - pesciSoupere[sloupec - 1] <= radek && 7 - pesciSoupere[sloupec + 1] <= radek)
                    {
                        strana.Zacatek += PevnyJezdec;
                        strana.Konec += PevnyJezdec / 2;
                    }
                    break;
                case 'B':
                    pridejPohyb(ref strana, souper, napadenaPole(figurky, pole, 4, 8), 6, 4, 4, 3);
                    break;
                case 'R':
                    pridejPohyb(ref strana, souper, napadenaPole(figurky, pole, 0, 4), 7, 3, 4, 3);
                    if (pesci[sloupec] == BezPesce)
                    {
                        strana.Zacatek += pesciSoupere[sloupec] == BezPesce ? VezVolnySloupec : VezPolovolnySloupec;
                        strana.Konec += VezPolovolnySloupec;
                    }
                    if (radek == 6)
                    {
                        strana.Zacatek += VezSedmaRadaZacatek;
                        strana.Konec += VezSedmaRadaKonec;
                    }
                    break;
                case 'Q':
                    pridejPohyb(ref strana, souper, napadenaPole(figurky, pole, 0, 8), 13, 1, 2, 5);
                    break;
            }
        }

        private static void ohodnotPesce(char[] figurky, int pole, bool bily, ref Strana strana, in Strana souper, Span<int> pesci, Span<int> pesciSoupere)
        {
            int sloupec = pole % 8 + 1;
            int radek = radekStrany(pole, bily);
            bool kryty = (strana.UtokPescu & (1UL << pole)) != 0;
            if (kryty)
            {
                strana.Zacatek += KrytyPesec;
                strana.Konec += KrytyPesec;
            }
            if (pesci[sloupec - 1] == BezPesce && pesci[sloupec + 1] == BezPesce)
            {
                strana.Zacatek -= IzolovanyZacatek;
                strana.Konec -= IzolovanyKonec;
            }
            if (pesci[sloupec] < radek)
            {
                strana.Zacatek -= ZdvojenyZacatek;
                strana.Konec -= ZdvojenyKonec;
            }

            int nejblizsiPesec = Math.Min(pesciSoupere[sloupec], Math.Min(pesciSoupere[sloupec - 1], pesciSoupere[sloupec + 1]));
            if (7 - nejblizsiPesec > radek)
            {
                return;
            }

            int predPolem = pole + (bily ? -8 : 8);
            strana.Zacatek += volnyPesecZacatek[radek];
            strana.Konec += volnyPesecKonec[radek];
            strana.Konec += (vzdalenost(souper.Kral, predPolem) * 2 - vzdalenost(strana.Kral, predPolem)) * radek * KralUVolnehoPesce / 2;
            if (figurky[predPolem] != TahFigurka.Prazdne)
            {
                strana.Konec -= BlokovanyPesec;
            }
        }

        private static void pridejPohyb(ref Strana strana, in Strana souper, ulong napadena, int obvyklyPocet, int hodnotaZacatek, int hodnotaKonec, int silaUtoku)
        {
            int volnaPole = BitOperations.PopCount(napadena & ~strana.Figurky & ~souper.UtokPescu) - obvyklyPocet;
            strana.Zacatek += volnaPole * hodnotaZacatek;
            strana.Konec += volnaPole * hodnotaKonec;

            ulong uKrale = napadena & okoliKrale[souper.Kral];
            if (uKrale != 0)
            {
                strana.PocetUtocniku++;
                strana.UtokNaKrale += BitOperations.PopCount(uKrale) * silaUtoku;
            }
        }

        private static void ohodnotStranu(ref Strana strana, in Strana souper, Span<int> pesci, Span<int> pesciSoupere)
        {
            if (strana.PocetStrelcu > 1)
            {
                strana.Zacatek += DvojiceStrelcuZacatek;
                strana.Konec += DvojiceStrelcuKonec;
            }

            int hrozby = BitOperations.PopCount(strana.UtokPescu & souper.Figurky & ~souper.Pesci);
            strana.Zacatek += hrozby * HrozbaPescem;
            strana.Konec += hrozby * HrozbaPescem;

            if (strana.PocetUtocniku > 1)
            {
                strana.Zacatek += Math.Min(strana.UtokNaKrale * strana.UtokNaKrale / UtokNaKraleDelitel, NejvetsiUtokNaKrale);
            }

            int sloupecKrale = strana.Kral % 8 + 1;
            for (int sloupec = Math.Max(1, sloupecKrale - 1); sloupec <= Math.Min(8, sloupecKrale + 1); sloupec++)
            {
                if (pesci[sloupec] == BezPesce)
                {
                    strana.Zacatek -= pesciSoupere[sloupec] == BezPesce ? VolnySloupecUKrale : VolnySloupecUKrale / 2;
                }
                else if (pesci[sloupec] > 2)
                {
                    strana.Zacatek -= VzdalenyPesecUKrale;
                }
            }
        }

        private static int upravVyhru(int skore, in Strana silnejsi, in Strana slabsi)
        {
            if (silnejsi.Pesci == 0 && silnejsi.Faze - slabsi.Faze <= 1)
            {
                return skore / 8;
            }
            if (slabsi.Faze == 0 && slabsi.Pesci == 0)
            {
                int odStredu = Math.Max(3 - slabsi.Kral / 8, slabsi.Kral / 8 - 4) + Math.Max(3 - slabsi.Kral % 8, slabsi.Kral % 8 - 4);
                return skore + odStredu * 15 + (7 - vzdalenost(silnejsi.Kral, slabsi.Kral)) * 10;
            }
            return skore;
        }

        private static ulong napadenaPole(char[] figurky, int pole, int odSmeru, int doSmeru)
        {
            ulong napadena = 0;
            for (int smer = odSmeru; smer < doSmeru; smer++)
            {
                foreach (int kam in TahFigurka.Paprsky[pole * 8 + smer])
                {
                    napadena |= 1UL << kam;
                    if (figurky[kam] != TahFigurka.Prazdne)
                    {
                        break;
                    }
                }
            }
            return napadena;
        }

        private static int radekStrany(int pole, bool bily)
        {
            return bily ? 7 - pole / 8 : pole / 8;
        }

        private static int vzdalenost(int prvniPole, int druhePole)
        {
            return Math.Max(Math.Abs(prvniPole / 8 - druhePole / 8), Math.Abs(prvniPole % 8 - druhePole % 8));
        }

        private static ulong[] vytvorMasky(int[][] skoky)
        {
            ulong[] masky = new ulong[64];
            for (int pole = 0; pole < 64; pole++)
            {
                foreach (int kam in skoky[pole])
                {
                    masky[pole] |= 1UL << kam;
                }
            }
            return masky;
        }

        private static int[] vytvorHodnoty(int[] hodnotyFigurek, int[,] tabulkaPesce, int[,] tabulkaKrale)
        {
            int[] hodnoty = new int[128 * 64];
            pridejFigurku(hodnoty, 'P', hodnotyFigurek[0], tabulkaPesce);
            pridejFigurku(hodnoty, 'N', hodnotyFigurek[1], Knights);
            pridejFigurku(hodnoty, 'B', hodnotyFigurek[2], Bishops);
            pridejFigurku(hodnoty, 'R', hodnotyFigurek[3], Rooks);
            pridejFigurku(hodnoty, 'Q', hodnotyFigurek[4], Queens);
            pridejFigurku(hodnoty, 'K', 0, tabulkaKrale);
            return hodnoty;
        }

        private static void pridejFigurku(int[] hodnoty, char figurka, int hodnota, int[,] tabulka)
        {
            for (int pole = 0; pole < 64; pole++)
            {
                hodnoty[figurka * 64 + pole] = hodnota + tabulka[pole / 8, pole % 8];
            }
        }
    }
}
