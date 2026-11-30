using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.AlgorithmPractice
{
    public class Otomobil:Arac, IBakim
    {
        public int KapiSayisi { get; set; }

        public Otomobil(int id, string marka, string model, int kapiSayisi) : base(id, marka, model)
        {
            KapiSayisi = kapiSayisi;
        }
        public override void BilgiGoster()
        {
            base.BilgiGoster();
            Console.WriteLine($"Kapı Sayısı: {KapiSayisi}");
        }
        public override void YakitTuruGoster()
        {
            Console.WriteLine("Yakıt Türü: Benzin");
        }

        public void BakimYap()
        {
            Console.WriteLine($"{Marka} - {Model} aracının bakımı yapıldı.");
        }
    }
}
