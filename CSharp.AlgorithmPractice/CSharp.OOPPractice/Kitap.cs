using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp.OOPPractice
{
    public class Kitap : Yayin
    {
        public string Yazar { get; set; }
        public string ISBN { get; set; }
        public Kitap(int id, string ad, string yayinEvi, int yayinYili, int sayfaSayisi, string kategori, string yazar, string isbn) : base(id, ad, yayinEvi, yayinYili, sayfaSayisi, kategori)
        {
            Yazar = yazar;
            ISBN = isbn;
        }

        public override void BilgiGoster()
        {
            base.BilgiGoster();
            Console.WriteLine($"Yazar: {Yazar}\nISBN: {ISBN}");
        }
    }
}
