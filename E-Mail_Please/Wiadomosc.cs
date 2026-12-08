using System;
using System.Collections.Generic;
using System.Text;

namespace E_Mail_Please
{
    public class Wiadomosc
    {
        public string Temat { get; set; } = "";
        public string Nadawca { get; set; } = "";
        public string Tresc { get; set; } = "";
        public string Wyjasnienie { get; set; } = "";
        public List<string> PrawidloweElementy { get; set; } = new List<string>();
        public bool CzyPhishing { get; set; }
        public int PoziomTrudnosci { get; set; }

        public override string ToString()
        {
            return Temat;
        }
    }
}