using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.AlgorithmPractice
{
    public class BankaHesabi
    {
        public int Id { get; set; }
        public string HesapSahibi { get; set; }
        public decimal Bakiye { get; private set; }

        public BankaHesabi(int id, string hesapSahibi, decimal bakiye)
        {
            if (bakiye < 0)
            {
                throw new ArgumentException("Bakiye negatif olamaz.");
            }
            Id = id;
            HesapSahibi = hesapSahibi;
            Bakiye = bakiye;
        }
        public void ParaYatir(decimal miktar)
        {
            if (miktar > 0)
            {
                Bakiye += miktar;
                Console.WriteLine($"{miktar} TL yatırıldı. Yeni bakiye: {Bakiye} TL");
            }
            else
            {
                Console.WriteLine("Yatırılacak miktar pozitif olmalıdır.");
            }
        }
        public void ParaCek(decimal miktar)
        {
            if (miktar > 0 && miktar <= Bakiye)
            {
                Bakiye -= miktar;
                Console.WriteLine($"{miktar} TL çekildi. Yeni bakiye: {Bakiye} TL");
            }
            else if (miktar > Bakiye)
            {
                Console.WriteLine("Çekilecek miktar bakiyeden fazla olmamalıdır.");
            }
            else
            {
                Console.WriteLine("Geçersiz miktar.");
            }
        }
    }

}
