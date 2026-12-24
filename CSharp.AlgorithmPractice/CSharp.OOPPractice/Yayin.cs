using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.OOPPractice
{
    public abstract class Yayin
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string YayinEvi { get; set; }
        public int YayinYili { get; set; }
        public int SayfaSayisi { get; set; }
        public string Kategori { get; set; }
        public bool OduncAlindiMi { get; set; }
        public Uye? OduncAlanUye { get; private set; }


        public Yayin(int id, string ad, string yayinEvi, int yayinYili, int sayfaSayisi, string kategori)
        {
            Id = id;
            Ad = ad;
            YayinEvi = yayinEvi;
            YayinYili = yayinYili;
            SayfaSayisi = sayfaSayisi;
            Kategori = kategori;
            OduncAlindiMi = false;
        }

        public void OduncAl(Uye uye)
        {
            if (!OduncAlindiMi)
            {
                OduncAlindiMi = true;
                OduncAlanUye = uye;
            }
            else
            {

            }
        }
        public void IadeEt()
        {
            if (OduncAlindiMi)
            {
                OduncAlindiMi = false;
                OduncAlanUye = null;
            }
            else
            {

            }
        }

        public virtual void BilgiGoster()
        {
            Console.WriteLine($"Yayın Bilgileri\nId: {Id}\nAd:{Ad}\nYayın Evi: {YayinEvi}\nYayın Yılı: {YayinYili}\nSayfa Sayısı: {SayfaSayisi}\nKategori: {Kategori}");
            if (OduncAlindiMi && OduncAlanUye != null)
            {
                Console.WriteLine($"{Ad}, {OduncAlanUye.Ad} {OduncAlanUye.Soyad} tarafında ödünç alınmış.");
            }
            else
            {
                Console.WriteLine($"{Ad} kütüphanede mevcut.");
            }
        }
    }
}
