using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace šachys
{
    internal class ChessKomp
    {
        private const int TimeLimitMs = 5000;
        private const int Nekonecno = 10000000;
        private const int Mat = 1000000;
        private const int VelikostTabulky = 1 << 20;
        private const int MaxPly = 90;
        public const int MaxTahuBezSebrani = 100;

        private readonly List<int[]> NacteneHry = new List<int[]>();
        private readonly ZaznamPozice[] transpositionTable = new ZaznamPozice[VelikostTabulky];
        private readonly TAH[][] tahyPodlePly = new TAH[MaxPly + 40][];
        private readonly TAH[] killerTahy = new TAH[MaxPly + 40];
        private readonly int[] historie = new int[128 * 64];
        private readonly Stopwatch searchTimer = new Stopwatch();

        private readonly ulong[] klicePartie = new ulong[MaxTahuBezSebrani + MaxPly + 40];

        private char[] figurky;
        private StavPartie stav;
        private int pocetOdehranych;
        private bool searchAborted;
        private int pocetPozic;
        private TAH nejlepsiTah;

        public ChessKomp()
        {
            for (int i = 0; i < tahyPodlePly.Length; i++)
            {
                tahyPodlePly[i] = new TAH[256];
            }
            LoadOpenings();
        }

        private void LoadOpenings()
        {
            foreach (string radek in Properties.Resources.games2.Split('\n'))
            {
                string[] moves = radek.Trim().Split(' ');
                int[] hra = new int[moves.Length];
                for (int i = 0; i < moves.Length; i++)
                {
                    hra[i] = moves[i].Length == 2 ? (moves[i][0] - '0') * 8 + moves[i][1] - '0' : -1;
                }
                NacteneHry.Add(hra);
            }
        }

        private int[] zjistitHru(List<int> zahraneTahy)
        {
            List<int[]> stejneHry = new List<int[]>();
            foreach (int[] hra in NacteneHry)
            {
                if (hra.Length <= zahraneTahy.Count)
                {
                    continue;
                }

                bool match = true;
                for (int i = 0; i < zahraneTahy.Count; i++)
                {
                    if (hra[i] != zahraneTahy[i])
                    {
                        match = false;
                        break;
                    }
                }
                if (match)
                {
                    stejneHry.Add(hra);
                }
            }

            return stejneHry.Count > 0 ? stejneHry[Random.Shared.Next(stejneHry.Count)] : null;
        }

        public TAH AI(char[] hraciPole, bool bilyNaRade, StavPartie stavPartie, List<ulong> odehranePozice, List<int> zahraneTahy)
        {
            List<TAH> platneTahy = detekceSachu.tahyProtiSachuMatu(hraciPole, bilyNaRade, stavPartie);
            if (platneTahy.Count == 1)
            {
                return platneTahy[0];
            }

            int[] hra = zjistitHru(zahraneTahy);
            if (hra != null)
            {
                int bestScore = -Nekonecno;
                TAH tahZHry = new TAH();
                foreach (TAH tah in platneTahy)
                {
                    if (tah.Kam != hra[zahraneTahy.Count])
                    {
                        continue;
                    }

                    char[] poTahu = (char[])hraciPole.Clone();
                    StavPartie stavPoTahu = stavPartie;
                    realizacePohybu.tahni(poTahu, tah, ref stavPoTahu, bilyNaRade ? 'Q' : 'q');
                    int skore = evaluaceFigurek.evaluate(poTahu, bilyNaRade);
                    if (!bilyNaRade)
                    {
                        skore = -skore;
                    }
                    if (skore > bestScore)
                    {
                        bestScore = skore;
                        tahZHry = tah;
                    }
                }
                if (bestScore != -Nekonecno)
                {
                    return tahZHry;
                }
            }

            return najdiTah(hraciPole, bilyNaRade, stavPartie, odehranePozice);
        }

        private TAH najdiTah(char[] hraciPole, bool bilyNaRade, StavPartie stavPartie, List<ulong> odehranePozice)
        {
            figurky = (char[])hraciPole.Clone();
            stav = stavPartie;
            odehranePozice.CopyTo(klicePartie);
            pocetOdehranych = odehranePozice.Count - 1;

            Array.Clear(transpositionTable);
            Array.Clear(killerTahy);
            Array.Clear(historie);
            pocetPozic = 0;
            searchAborted = false;
            searchTimer.Restart();

            for (int depth = 1; depth <= MaxPly; depth++)
            {
                int skore = Minimax(depth, 0, bilyNaRade, -Nekonecno, Nekonecno, false);
                if (searchAborted || Math.Abs(skore) >= Mat || searchTimer.ElapsedMilliseconds > TimeLimitMs / 2)
                {
                    break;
                }
            }
            return nejlepsiTah;
        }

        private int Minimax(int depth, int ply, bool bilyNaRade, int alpha, int beta, bool muzeVynechatTah)
        {
            if (vyprselCas())
            {
                return 0;
            }

            klicePartie[pocetOdehranych + ply] = stav.Klic;
            if (ply > 0 && (stav.TahyBezSebrani >= MaxTahuBezSebrani || opakujeSePozice(ply)))
            {
                return 0;
            }

            bool sach = detekceSachu.jeKralSach(figurky, bilyNaRade);
            if (sach)
            {
                depth++;
            }
            if (depth <= 0 || ply >= MaxPly)
            {
                return captureMinMax(ply, bilyNaRade, alpha, beta);
            }

            int index = (int)(stav.Klic % VelikostTabulky);
            ZaznamPozice zaznam = transpositionTable[index];
            bool znamaPozice = zaznam.Typ != TypSkore.Zadne && zaznam.Klic == stav.Klic;
            if (znamaPozice && ply > 0 && zaznam.Hloubka >= depth)
            {
                if (zaznam.Typ == TypSkore.Presne
                    || (zaznam.Typ == TypSkore.NejmeneTolik && zaznam.Skore >= beta)
                    || (zaznam.Typ == TypSkore.NejviceTolik && zaznam.Skore <= alpha))
                {
                    return zaznam.Skore;
                }
            }

            if (muzeVynechatTah && !sach && depth >= 3 && maFigury(bilyNaRade))
            {
                StavPartie stavPredTahem = stav;
                stav.Klic ^= KlicePozice.Cerny ^ KlicePozice.EnPeasant[stav.EnPeasant] ^ KlicePozice.EnPeasant[0];
                stav.EnPeasant = 0;
                stav.TahyBezSebrani = 0;
                int skore = -Minimax(depth - 3, ply + 1, !bilyNaRade, -beta, -beta + 1, false);
                stav = stavPredTahem;
                if (searchAborted)
                {
                    return 0;
                }
                if (skore >= beta)
                {
                    return beta;
                }
            }

            TAH[] tahy = tahyPodlePly[ply];
            int pocet = TahFigurka.vypocetTahu(figurky, bilyNaRade, stav, false, tahy);
            ohodnotTahy(tahy, pocet, ply, znamaPozice, zaznam);

            StavPartie puvodniStav = stav;
            int puvodniAlpha = alpha;
            int bestScore = -Nekonecno;
            TAH bestMove = new TAH();
            int pocetLegalnich = 0;

            for (int i = 0; i < pocet; i++)
            {
                TAH tah = vyberDalsiTah(tahy, i, pocet);
                char figurka = figurky[tah.Odkud];
                char sebranaFigurka = realizacePohybu.tahni(figurky, tah, ref stav, bilyNaRade ? 'Q' : 'q');
                if (detekceSachu.jeKralSach(figurky, bilyNaRade))
                {
                    vratTahSearch(tah, figurka, sebranaFigurka, puvodniStav);
                    continue;
                }
                pocetLegalnich++;

                int skore;
                if (pocetLegalnich == 1)
                {
                    skore = -Minimax(depth - 1, ply + 1, !bilyNaRade, -beta, -alpha, true);
                }
                else
                {
                    int zkraceni = 0;
                    if (depth >= 3 && pocetLegalnich > 4 && !sach && sebranaFigurka == TahFigurka.Prazdne && !realizacePohybu.jePovyseni(figurka, tah.Kam))
                    {
                        zkraceni = pocetLegalnich > 12 ? 2 : 1;
                    }

                    skore = -Minimax(depth - 1 - zkraceni, ply + 1, !bilyNaRade, -alpha - 1, -alpha, true);
                    if (skore > alpha && (zkraceni > 0 || skore < beta))
                    {
                        skore = -Minimax(depth - 1, ply + 1, !bilyNaRade, -beta, -alpha, true);
                    }
                }

                vratTahSearch(tah, figurka, sebranaFigurka, puvodniStav);
                if (searchAborted)
                {
                    return 0;
                }

                if (skore > bestScore)
                {
                    bestScore = skore;
                    bestMove = tah;
                    if (ply == 0)
                    {
                        nejlepsiTah = tah;
                    }
                }
                alpha = Math.Max(alpha, skore);
                if (alpha >= beta)
                {
                    if (sebranaFigurka == TahFigurka.Prazdne)
                    {
                        killerTahy[ply] = tah;
                        historie[figurka * 64 + tah.Kam] += depth * depth;
                    }
                    break;
                }
            }

            if (pocetLegalnich == 0)
            {
                return sach ? -Mat - depth : 0;
            }

            TypSkore typ = TypSkore.Presne;
            if (bestScore >= beta)
            {
                typ = TypSkore.NejmeneTolik;
            }
            else if (bestScore <= puvodniAlpha)
            {
                typ = TypSkore.NejviceTolik;
            }
            transpositionTable[index] = new ZaznamPozice
            {
                Klic = stav.Klic,
                Skore = bestScore,
                Hloubka = depth,
                Typ = typ,
                Odkud = bestMove.Odkud,
                Kam = bestMove.Kam
            };
            return bestScore;
        }

        private int captureMinMax(int ply, bool bilyNaRade, int alpha, int beta)
        {
            if (vyprselCas())
            {
                return 0;
            }

            int eval = evaluaceFigurek.evaluate(figurky, bilyNaRade);
            int bestScore = bilyNaRade ? eval : -eval;
            if (bestScore >= beta || ply >= tahyPodlePly.Length)
            {
                return bestScore;
            }
            alpha = Math.Max(alpha, bestScore);

            TAH[] tahy = tahyPodlePly[ply];
            int pocet = TahFigurka.vypocetTahu(figurky, bilyNaRade, stav, true, tahy);
            for (int i = 0; i < pocet; i++)
            {
                tahy[i].Priorita = hodnotaSebrani(tahy[i]);
            }
            StavPartie puvodniStav = stav;

            for (int i = 0; i < pocet; i++)
            {
                TAH tah = vyberDalsiTah(tahy, i, pocet);
                char figurka = figurky[tah.Odkud];
                char sebranaFigurka = realizacePohybu.tahni(figurky, tah, ref stav, bilyNaRade ? 'Q' : 'q');
                if (detekceSachu.jeKralSach(figurky, bilyNaRade))
                {
                    vratTahSearch(tah, figurka, sebranaFigurka, puvodniStav);
                    continue;
                }

                int skore = -captureMinMax(ply + 1, !bilyNaRade, -beta, -alpha);
                vratTahSearch(tah, figurka, sebranaFigurka, puvodniStav);
                if (searchAborted)
                {
                    return 0;
                }

                bestScore = Math.Max(bestScore, skore);
                alpha = Math.Max(alpha, skore);
                if (alpha >= beta)
                {
                    break;
                }
            }
            return bestScore;
        }

        private bool vyprselCas()
        {
            pocetPozic++;
            if (pocetPozic % 2048 == 0 && searchTimer.ElapsedMilliseconds > TimeLimitMs)
            {
                searchAborted = true;
            }
            return searchAborted;
        }

        private void ohodnotTahy(TAH[] tahy, int pocet, int ply, bool znamaPozice, ZaznamPozice zaznam)
        {
            TAH killer = killerTahy[ply];
            for (int i = 0; i < pocet; i++)
            {
                TAH tah = tahy[i];
                if (znamaPozice && tah.Odkud == zaznam.Odkud && tah.Kam == zaznam.Kam)
                {
                    tahy[i].Priorita = int.MaxValue;
                }
                else if (realizacePohybu.jeCasteling(figurky[tah.Odkud], tah))
                {
                    tahy[i].Priorita = 999999999;
                }
                else if (figurky[tah.Kam] != TahFigurka.Prazdne || realizacePohybu.jePovyseni(figurky[tah.Odkud], tah.Kam))
                {
                    tahy[i].Priorita = 1000000000 + hodnotaSebrani(tah);
                }
                else if (tah.Odkud == killer.Odkud && tah.Kam == killer.Kam)
                {
                    tahy[i].Priorita = 1000000000;
                }
                else
                {
                    tahy[i].Priorita = Math.Min(historie[figurky[tah.Odkud] * 64 + tah.Kam], 999999999);
                }
            }
        }

        private int hodnotaSebrani(TAH tah)
        {
            int hodnota = evaluaceFigurek.hodnotaFigurky(figurky[tah.Kam]) * 16 - evaluaceFigurek.hodnotaFigurky(figurky[tah.Odkud]);
            if (realizacePohybu.jePovyseni(figurky[tah.Odkud], tah.Kam))
            {
                hodnota += evaluaceFigurek.QueenValue * 16;
            }
            return hodnota;
        }

        private static TAH vyberDalsiTah(TAH[] tahy, int odIndexu, int pocet)
        {
            int nejlepsi = odIndexu;
            for (int i = odIndexu + 1; i < pocet; i++)
            {
                if (tahy[i].Priorita > tahy[nejlepsi].Priorita)
                {
                    nejlepsi = i;
                }
            }
            TAH tah = tahy[nejlepsi];
            tahy[nejlepsi] = tahy[odIndexu];
            tahy[odIndexu] = tah;
            return tah;
        }

        private void vratTahSearch(TAH tah, char figurka, char sebranaFigurka, StavPartie puvodniStav)
        {
            stav = puvodniStav;
            realizacePohybu.vratTah(figurky, tah, figurka, sebranaFigurka, puvodniStav.EnPeasant);
        }

        private bool opakujeSePozice(int ply)
        {
            int posledni = pocetOdehranych + ply;
            int prvni = Math.Max(0, posledni - stav.TahyBezSebrani);
            for (int i = posledni - 4; i >= prvni; i -= 2)
            {
                if (klicePartie[i] == stav.Klic)
                {
                    return true;
                }
            }
            return false;
        }

        private bool maFigury(bool bily)
        {
            return figurky.AsSpan().IndexOfAny(bily ? "QRBN" : "qrbn") != -1;
        }
    }
}
