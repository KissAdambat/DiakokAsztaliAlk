using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;

namespace Diakok
{
    public class Nev
    {
        public string Keresztnev { get; set; }
        public string Vezeteknev { get; set; }  
        public Nev(string keresztnev, string vezeteknev)
        {
            Keresztnev = keresztnev;
            Vezeteknev = vezeteknev;
        }
    }
    public class Diak
    {

        public Nev Név { get; set; }
        public string telefonszam { get; set; }
        public string emailcim { get; set; }
        public int zsebpenz { get; set; }
        public string telefonTipus { get; set; }
        public Diak(Nev név, string telefonszam, string emailcim, int zsebpenz, string telefonTipus)
        {
            Név = név;
            this.telefonszam = telefonszam;
            this.emailcim = emailcim;
            this.zsebpenz = zsebpenz;
            this.telefonTipus = telefonTipus;
        }
    }
}
