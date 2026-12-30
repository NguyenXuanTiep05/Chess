using System;

namespace šachys
{
    internal static class KlicePozice
    {
        public static readonly ulong[] Figurky = vytvorKlice(128 * 64);
        public static readonly ulong[] Casteling = vytvorKlice(16);
        public static readonly ulong[] EnPeasant = vytvorKlice(64);
        public const ulong Cerny = 0x9E3779B97F4A7C15;

        public static ulong vypocetKlice(char[] figurky, bool bilyNaRade, StavPartie stav)
        {
            ulong klic = Casteling[stav.Casteling] ^ EnPeasant[stav.EnPeasant];
            if (!bilyNaRade)
            {
                klic ^= Cerny;
            }
            for (int pole = 0; pole < 64; pole++)
            {
                if (figurky[pole] != TahFigurka.Prazdne)
                {
                    klic ^= Figurky[figurky[pole] * 64 + pole];
                }
            }
            return klic;
        }

        private static ulong[] vytvorKlice(int pocet)
        {
            Random random = new Random(pocet);
            ulong[] klice = new ulong[pocet];
            for (int i = 0; i < pocet; i++)
            {
                klice[i] = (ulong)random.NextInt64();
            }
            return klice;
        }
    }
}
