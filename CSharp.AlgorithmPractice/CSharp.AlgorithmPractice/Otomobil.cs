using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.AlgorithmPractice
{
    public class Otomobil:Arac
    {
        public int KapiSayisi { get; set; }

        public Otomobil(int id, string marka, string model, int kapiSayisi) : base(id, marka, model)
        {
            KapiSayisi = kapiSayisi;
        }
    }
}
