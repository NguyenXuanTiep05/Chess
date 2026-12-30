namespace šachys
{
    internal struct ZaznamPozice
    {
        public ulong Klic;
        public int Skore;
        public int Hloubka;
        public TypSkore Typ;
        public int Odkud;
        public int Kam;
    }

    internal enum TypSkore
    {
        Zadne,
        Presne,
        NejmeneTolik,
        NejviceTolik
    }
}
