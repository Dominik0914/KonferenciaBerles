using System;
using System.Collections.Generic;
using System.Text;

namespace KonferenciaBerles
{
    public class Teremberles
    {
        public string CegNev { get; set; }
        public string TeremTipus { get; set; }
        public int BereltOrakSzama { get; set; }
        public int ResztvevokSzama { get; set; }
        public bool KaveSzunet { get; set; }

        public Teremberles(string sor)
        {
            string[] var = sor.Split(';');
            CegNev = var[0];
            TeremTipus = var[1];
            BereltOrakSzama = int.Parse(var[2]);
            ResztvevokSzama = int.Parse(var[3]);
            KaveSzunet = bool.Parse(var[4]);
        }
        public int FizetendoOsszeg()
        {
            double berdij = 0;
            if (TeremTipus == "KISTEREM") { berdij = 12000 * BereltOrakSzama; }
            else { berdij = 25000 * BereltOrakSzama; }
            if (KaveSzunet) { berdij += 1800 * ResztvevokSzama; }
            if (BereltOrakSzama >= 6) { berdij *= 0.9; }
            return (int)berdij;
        }

        public override string ToString()
        {
            return $"{CegNev} ({TeremTipus}): {BereltOrakSzama} óra, {ResztvevokSzama} fő [{(KaveSzunet ? "Kávészünettel " : "Kávészünet nélkül")}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
    }
}
