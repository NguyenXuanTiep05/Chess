using System;

namespace šachys
{
    internal static class realizacePohybu
    {
        public static readonly int[] RohyVezi = [0, 7, 56, 63];

        public static char tahni(char[] figurky, TAH tah, ref StavPartie stav, char povysenaFigurka)
        {
            char figurka = figurky[tah.Odkud];
            bool bily = TahFigurka.jeBila(figurka);
            char sebranaFigurka = TahFigurka.Prazdne;

            if (jeCasteling(figurka, tah))
            {
                int smer = tah.Kam > tah.Odkud ? 1 : -1;
                char vez = figurky[tah.Kam];
                odeberFigurku(figurky, tah.Odkud, ref stav);
                odeberFigurku(figurky, tah.Kam, ref stav);
                polozFigurku(figurky, tah.Odkud + 2 * smer, figurka, ref stav);
                polozFigurku(figurky, tah.Odkud + smer, vez, ref stav);
            }
            else
            {
                int poleSebrane = jeEnPeasant(figurka, tah, stav.EnPeasant) ? poleSebranehoPesce(tah) : tah.Kam;
                sebranaFigurka = figurky[poleSebrane];
                if (sebranaFigurka != TahFigurka.Prazdne)
                {
                    odeberFigurku(figurky, poleSebrane, ref stav);
                }
                odeberFigurku(figurky, tah.Odkud, ref stav);
                polozFigurku(figurky, tah.Kam, jePovyseni(figurka, tah.Kam) ? povysenaFigurka : figurka, ref stav);
            }

            bool pesec = figurka == 'P' || figurka == 'p';
            stav.TahyBezSebrani = pesec || sebranaFigurka != TahFigurka.Prazdne ? 0 : stav.TahyBezSebrani + 1;

            stav.Klic ^= KlicePozice.Casteling[stav.Casteling] ^ KlicePozice.EnPeasant[stav.EnPeasant] ^ KlicePozice.Cerny;
            stav.Casteling &= zbyleCasteling(tah.Odkud) & zbyleCasteling(tah.Kam);
            stav.EnPeasant = pesec && Math.Abs(tah.Odkud - tah.Kam) == 16 && jeVedlePesec(figurky, tah.Kam, bily ? 'p' : 'P') ? (tah.Odkud + tah.Kam) / 2 : 0;
            stav.Klic ^= KlicePozice.Casteling[stav.Casteling] ^ KlicePozice.EnPeasant[stav.EnPeasant];
            return sebranaFigurka;
        }

        public static void vratTah(char[] figurky, TAH tah, char figurka, char sebranaFigurka, int enPeasantPredTahem)
        {
            if (jeCasteling(figurka, tah))
            {
                int smer = tah.Kam > tah.Odkud ? 1 : -1;
                figurky[tah.Kam] = figurky[tah.Odkud + smer];
                figurky[tah.Odkud + smer] = TahFigurka.Prazdne;
                figurky[tah.Odkud + 2 * smer] = TahFigurka.Prazdne;
                figurky[tah.Odkud] = figurka;
                return;
            }

            figurky[tah.Kam] = TahFigurka.Prazdne;
            figurky[tah.Odkud] = figurka;
            figurky[jeEnPeasant(figurka, tah, enPeasantPredTahem) ? poleSebranehoPesce(tah) : tah.Kam] = sebranaFigurka;
        }

        public static bool jeCasteling(char figurka, TAH tah)
        {
            return (figurka == 'K' || figurka == 'k') && (Math.Abs(tah.Odkud - tah.Kam) is 3 or 4);
        }

        public static bool jeEnPeasant(char figurka, TAH tah, int enPeasant)
        {
            return enPeasant != 0 && tah.Kam == enPeasant && (figurka == 'P' || figurka == 'p');
        }

        public static bool jePovyseni(char figurka, int kam)
        {
            return (figurka == 'P' && kam < 8) || (figurka == 'p' && kam > 55);
        }

        public static bool muzeCasteling(char[] figurky, int poleKrale, int poleVeze)
        {
            bool bily = TahFigurka.jeBila(figurky[poleKrale]);
            int smer = poleVeze > poleKrale ? 1 : -1;
            for (int pole = poleKrale + smer; pole != poleVeze; pole += smer)
            {
                if (figurky[pole] != TahFigurka.Prazdne)
                {
                    return false;
                }
            }

            return !detekceSachu.jeNapadene(figurky, poleKrale, !bily)
                && !detekceSachu.jeNapadene(figurky, poleKrale + smer, !bily)
                && !detekceSachu.jeNapadene(figurky, poleKrale + 2 * smer, !bily);
        }

        private static int poleSebranehoPesce(TAH tah)
        {
            return tah.Odkud / 8 * 8 + tah.Kam % 8;
        }

        private static bool jeVedlePesec(char[] figurky, int pole, char pesec)
        {
            return (pole % 8 > 0 && figurky[pole - 1] == pesec) || (pole % 8 < 7 && figurky[pole + 1] == pesec);
        }

        private static int zbyleCasteling(int pole)
        {
            return pole switch
            {
                0 => ~1,
                7 => ~2,
                4 => ~3,
                56 => ~4,
                63 => ~8,
                60 => ~12,
                _ => ~0
            };
        }

        private static void odeberFigurku(char[] figurky, int pole, ref StavPartie stav)
        {
            stav.Klic ^= KlicePozice.Figurky[figurky[pole] * 64 + pole];
            figurky[pole] = TahFigurka.Prazdne;
        }

        private static void polozFigurku(char[] figurky, int pole, char figurka, ref StavPartie stav)
        {
            stav.Klic ^= KlicePozice.Figurky[figurka * 64 + pole];
            figurky[pole] = figurka;
        }
    }
}
