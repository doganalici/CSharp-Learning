using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.OOPPractice
{
    public class Kutuphane
    {
        private readonly List<Yayin> yayinlar = new List<Yayin>();

        public void YayinEkle(Yayin yayin)
        {
            yayinlar.Add(yayin);
        }

        public void YayinSil(Yayin yayin)
        {
            yayinlar.Remove(yayin);
        }

        public IEnumerable<Yayin> YayinlariListele()
        {
            return yayinlar;
        }

        public void OdunctekiYayinlariListele()
        {
            var oduncAlinanYayinlar = yayinlar.Where(y => y.OduncAlindiMi);
            foreach (var yayin in oduncAlinanYayinlar)
            {
                yayin.BilgiGoster();
                Console.WriteLine("------------");
            }
        }
    }
}
