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

        public Yayin? YayinEkle(Yayin yayin)
        {
            if (yayinlar.Any(y => y.Id == yayin.Id))
            {
                Console.WriteLine($"{yayin.Ad} yayını zaten mevcut.");
                return null;
            }
            else
            {
                yayinlar.Add(yayin);
                Console.WriteLine($"{yayin.Ad} yayını eklendi.");
                return yayin;
            }
        }

        public void YayinSil(Yayin yayin)
        {
            if (yayin.OduncAlindiMi)
            {
                Console.WriteLine($"{yayin.Ad} ödünçte olduğu için silinemez.");
                return;
            }
            if (yayinlar.Remove(yayin))
            {
                Console.WriteLine($"{yayin.Ad} yayını silindi.");
            }
            else
            {
                Console.WriteLine($"{yayin.Ad} yayını listede bulunamadı.");
            }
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
        public Yayin? YayinBul(int id)
        {
            return yayinlar.FirstOrDefault(y => y.Id == id);
        }

        public IEnumerable<Yayin> YayinAra(string arama)
        {
            return yayinlar.Where(y => y.Ad.Contains(arama,StringComparison.OrdinalIgnoreCase));
        }

        public void DurumOzetiGoster()
        {
            Console.WriteLine("Kütüphane Durum Özeti:");
            Console.WriteLine($"Toplam Yayın Sayısı: {yayinlar.Count}");
            Console.WriteLine($"Ödünçteki Yayın Sayısı: {yayinlar.Count(y => y.OduncAlindiMi)}");
            Console.WriteLine($"Kütüphanedeki Mevcut Yayın Sayısı: {yayinlar.Count(y => !y.OduncAlindiMi)}");
        }
    }
}
