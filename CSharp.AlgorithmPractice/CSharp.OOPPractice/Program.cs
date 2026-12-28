using CSharp.OOPPractice;

Kitap kitap = new Kitap(1, "C# Programming", "Tech Books Publishing", 2021, 350, "Programming", "John Doe", "123-4567890123");
Kitap kitap2 = new Kitap(2, "Advanced C#", "Tech Books Publishing", 2022, 400, "Programming", "Jane Smith", "123-4567890124");

Dergi dergi = new Dergi(3, "Tech Monthly", "Tech Magazines Inc.", 2023, 50, "Technology", 5, 6);
Dergi dergi2 = new Dergi(4, "Science Weekly", "Science Magazines Inc.", 2023, 30, "Science", 12, 7);

//kitap.OduncAl();
//kitap.OduncAl(); // Trying to borrow the book again

//kitap.IadeEt();
//kitap.IadeEt(); // Trying to return the book again

//dergi.OduncAl();

//Console.WriteLine($"Kitap ödünç durumu : {kitap.OduncAlindiMi}");
//Console.WriteLine($"Dergi ödünç durumu : {dergi.OduncAlindiMi}");

//kitap.OduncAl();
//dergi.OduncAl();
//Console.WriteLine("************");
Uye uye1 = new Uye(1, "Ali", "Veli", "12345678901", "Erkek", new DateTime(1990, 5, 15), "555-1234567");
Uye uye2 = new Uye(2, "Ayşe", "Yılmaz", "10987654321", "Kadın", new DateTime(1995, 8, 20), "555-9876543");

//uye1.OduncAl(kitap);
//uye2.OduncAl(kitap);

//uye2.IadeEt(kitap);

//uye1.IadeEt(kitap);
//uye2.OduncAl(kitap);
//kitap.BilgiGoster();
//uye1.OduncAl(kitap);
//uye1.OduncAl(dergi);
//Console.WriteLine("------------");
//dergi.BilgiGoster();
//Console.WriteLine("------------");
//uye1.OduncAlinanYayinlariListele();
//Console.WriteLine("------------");
//uye2.OduncAlinanYayinlariListele();
//Console.WriteLine("------------");
////Console.WriteLine($"Kitabı ödünç alan: {kitap.OduncAlanUye?.Ad}");
////Console.WriteLine("------------");
//kitap.BilgiGoster();
//Console.WriteLine("------------");
//uye1.IadeEt(kitap);
//kitap.BilgiGoster();
//Console.WriteLine($"İadeden sonra ödünç alan var mı? {kitap.OduncAlanUye != null}");
//Console.WriteLine("------------");
//uye1.OduncAlinanYayinlariListele();

uye1.OduncAl(kitap);
uye2.OduncAl(kitap2);
uye1.OduncAl(dergi);
Console.WriteLine();
//List<Yayin> yayinlar = new List<Yayin> { kitap, kitap2, dergi, dergi2 };

Kutuphane kutuphane = new Kutuphane();
kutuphane.YayinEkle(kitap);
kutuphane.YayinEkle(kitap2);
kutuphane.YayinEkle(dergi);
kutuphane.YayinEkle(dergi2);


kutuphane.OdunctekiYayinlariListele();
Console.WriteLine();
kutuphane.YayinSil(kitap);
kutuphane.YayinSil(dergi2);
kutuphane.YayinSil(dergi2);
uye1.IadeEt(kitap);
foreach (var item in kutuphane.YayinlariListele())
{
    item.BilgiGoster();
    Console.WriteLine("------------");
}
