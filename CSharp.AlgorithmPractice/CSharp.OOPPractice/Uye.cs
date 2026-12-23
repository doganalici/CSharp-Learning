using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.OOPPractice
{
    public class Uye
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string TCno { get; set; }
        public string Cinsiyet { get; set; }
        public DateTime DogumTarihi { get; set; }
        public string TelefonNo { get; set; }
        public DateTime UyelikTarihi { get; set; }

        private List<Yayin> oduncAlinanYayinlar = new List<Yayin>();

        public Uye(int id, string ad, string soyad, string tcno, string cinsiyet, DateTime dogumTarihi, string telefonNo)
        {
            Id = id;
            Ad = ad;
            Soyad = soyad;
            TCno = tcno;
            Cinsiyet = cinsiyet;
            DogumTarihi = dogumTarihi;
            TelefonNo = telefonNo;
            UyelikTarihi = DateTime.Now;
        }

        public void OduncAl(Yayin yayin)
        {
            if (!yayin.OduncAlindiMi)
            {
                yayin.OduncAl(this);
                oduncAlinanYayinlar.Add(yayin);

                Console.WriteLine($"{yayin.Ad}, {Id} numaralı {Ad} {Soyad} tarafından ödünç alındı.");
            }
            else
            {
                Console.WriteLine($"{yayin.Ad} zaten ödünç alınmış.");
            }
        }
        public void IadeEt(Yayin yayin)
        {
            if (oduncAlinanYayinlar.Contains(yayin))
            {
                yayin.IadeEt();
                oduncAlinanYayinlar.Remove(yayin);

                Console.WriteLine($"{yayin.Ad}, {Id} numaralı {Ad} {Soyad} tarafından iade edildi.");
            }
            else
            {
                Console.WriteLine($"{yayin.Ad}, {Id} numaralı {Ad} {Soyad} tarafından ödünç alınmamış.");
            }
        }

        public void OduncAlinanYayinlariListele()
        {
            if (oduncAlinanYayinlar.Count > 0)
            {
                Console.WriteLine($"{Id} numaralı {Ad} {Soyad} tarafından ödünç alınan yayınlar:");
                foreach (var yayin in oduncAlinanYayinlar)
                {
                    Console.WriteLine($"{yayin.Id} - {yayin.Ad}");
                }
            }
            else
            {
                Console.WriteLine($"{Id} numaralı {Ad} {Soyad} tarafından ödünç alınan yayın bulunmamaktadır.");
            }
        }
    }
}
