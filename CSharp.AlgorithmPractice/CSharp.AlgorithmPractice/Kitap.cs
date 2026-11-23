using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.AlgorithmPractice
{
    public class Kitap
    {
        public int Id { get; set; }
        public string KitapAdi { get; set; }
        public string Yazar { get; set; }
        public int SayfaSayisi { get; set; }
        public int YayinYili { get; set; }


        public Kitap(int id, string kitapAdi, string yazar, int sayfaSayisi, int yayinYili)
        {
            Id = id;
            KitapAdi = kitapAdi;
            Yazar = yazar;
            SayfaSayisi = sayfaSayisi;
            YayinYili = yayinYili;
        }
    }
}
