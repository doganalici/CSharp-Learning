using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.AlgorithmPractice
{
    public class Motosiklet : Arac
    {
        public int MotorHacmi { get; set; }
        public Motosiklet(int id, string marka, string model, int motorHacmi) : base(id, marka, model)
        {
            MotorHacmi = motorHacmi;
        }
        public override void BilgiGoster()
        {
            base.BilgiGoster();
            Console.WriteLine($"Motor Hacmi: {MotorHacmi} cc");
        }
        public override void YakitTuruGoster()
        {
            Console.WriteLine("Yakıt Türü: Benzin");
        }
    }
}
