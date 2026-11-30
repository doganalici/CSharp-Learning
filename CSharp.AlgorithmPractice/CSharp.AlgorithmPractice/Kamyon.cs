using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.AlgorithmPractice
{
    public class Kamyon : Arac, IBakim
    {
        public decimal YukKapasitesi { get; set; }
        public Kamyon(int id, string marka, string model, decimal yukKapasitesi) : base(id, marka, model)
        {
            YukKapasitesi = yukKapasitesi;
        }
        
        public override void BilgiGoster()
        {
            base.BilgiGoster();
            Console.WriteLine($"Yük Kapasitesi: {YukKapasitesi} kg");
        }
        public override void YakitTuruGoster()
        {
            Console.WriteLine("Yakıt Türü: Dizel");
        }

        public void BakimYap()
        {
            Console.WriteLine($"{Marka} - {Model} kamyonun ağır bakımı yapıldı.");
        }
    }
}
