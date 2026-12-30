namespace šachys
{
    internal static class SachmatRemiza
    {
        public static bool nedostatekMaterialu(char[] figurky)
        {
            int WB = 0;
            int BB = 0;
            int WN = 0;
            int BN = 0;
            int bileFigurky = 0;
            int cerneFigurky = 0;

            foreach (char figurka in figurky)
            {
                switch (figurka)
                {
                    case TahFigurka.Prazdne:
                        break;
                    case 'K':
                        bileFigurky++;
                        break;
                    case 'k':
                        cerneFigurky++;
                        break;
                    case 'B':
                        WB++;
                        bileFigurky++;
                        break;
                    case 'b':
                        BB++;
                        cerneFigurky++;
                        break;
                    case 'N':
                        WN++;
                        bileFigurky++;
                        break;
                    case 'n':
                        BN++;
                        cerneFigurky++;
                        break;
                    default:
                        return false;
                }
            }

            if (bileFigurky == 1 && cerneFigurky == 1)
            {
                return true;
            }
            if (bileFigurky == 2 && cerneFigurky == 1 && (WB == 1 || WN == 1))
            {
                return true;
            }
            if (bileFigurky == 1 && cerneFigurky == 2 && (BB == 1 || BN == 1))
            {
                return true;
            }
            if (bileFigurky == 2 && cerneFigurky == 2 && WB == 1 && BB == 1)
            {
                return true;
            }
            return false;
        }
    }
}
