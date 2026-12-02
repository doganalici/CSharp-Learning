using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.OOPPractice
{
    public class Dergi : Yayin
    {
        public int SayiNumarasi { get; set; }
        public int YayinAyi { get; set; }
        public Dergi(int id, string ad, string yayinEvi, int yayinYili, int sayfaSayisi, string kategori, int sayiNumarasi, int yayinAyi) : base(id, ad, yayinEvi, yayinYili, sayfaSayisi, kategori)
        {
            SayiNumarasi = sayiNumarasi;
            YayinAyi = yayinAyi;
        }

        public override void BilgiGoster()
        {
            base.BilgiGoster();
            Console.WriteLine($"Sayı Numarası: {SayiNumarasi}\nYayın Ayı: {YayinAyi}");
        }
    }
}
