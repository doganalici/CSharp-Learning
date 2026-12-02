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

kitap.OduncAl();
dergi.OduncAl();
Console.WriteLine("************");
List<Yayin> yayinlar = new List<Yayin> { kitap, kitap2, dergi, dergi2 };
foreach (var item in yayinlar)
{
    item.BilgiGoster();
    Console.WriteLine("------------");
}