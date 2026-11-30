//int[] sayilar = { 12, 8, 26, 4, 16 };
//int enBuyuk = sayilar[0];
//int enKucuk = sayilar[0];
//double toplam = sayilar[0];

//for (int i = 1; i < sayilar.Length; i++)
//{
//    if (sayilar[i] > enBuyuk)
//    {
//        enBuyuk = sayilar[i];
//    }

//    if (sayilar[i] < enKucuk)
//    {
//        enKucuk = sayilar[i];
//    }

//    toplam += sayilar[i];
//}

//Console.WriteLine($"En büyük sayı : {enBuyuk}");
//Console.WriteLine($"En küçük sayı : {enKucuk}");
//Console.WriteLine($"Ortalama : {toplam / sayilar.Length}");

//Console.WriteLine("*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/\n\n");

//static int BuyukOlaniBul(int a, int b)
//{
//    if (a >= b)
//    {
//        return a;
//    }
//    else
//    {
//        return b;
//    }
//}

//int a, b;
//Console.WriteLine("İki sayı giriniz.");

//Console.Write("Birinci sayı : ");
//a = Convert.ToInt32(Console.ReadLine());

//Console.Write("İkinci sayı : ");
//b = Convert.ToInt32(Console.ReadLine());

//var Sonuc = BuyukOlaniBul(a, b);
//Console.WriteLine($"Büyük olan sayı : {Sonuc}");

//Console.WriteLine("*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/\n\n");

//int[] sayilar2 = { 12, 8, 27, 4, 16 };

//int sonuc = DizininEnBuyugunuBul(sayilar2);
//int sonuc = DizininEnBuyugunuBul(new int[] { 45, 12, 90, 3 });

//Console.WriteLine($"Dizinin en büyük sayısı: {sonuc}");

//static int DizininEnBuyugunuBul(int[] dizi)
//{
//    int enBuyuk = dizi[0];

//    for (int i = 1; i < dizi.Length; i++)
//    {
//        if (dizi[i] > enBuyuk)
//        {
//            enBuyuk = dizi[i];
//        }
//    }

//    return enBuyuk;
//}

//Console.WriteLine("*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/\n\n");

//static double OrtalamaBul(double x, double y, double z)
//{
//    double ortalama = (x + y + z) / 3;
//    return ortalama;
//}

//Console.WriteLine("Öğrenci Not Ortalama Sistemi");

//Console.Write("1. Sınav notunu giriniz: ");
//double not1 = Convert.ToDouble(Console.ReadLine());

//Console.Write("2. Sınav notunu giriniz: ");
//double not2 = Convert.ToDouble(Console.ReadLine());

//Console.Write("3. Sınav notunu giriniz: ");
//double not3 = Convert.ToDouble(Console.ReadLine());

//double sonuc2 = OrtalamaBul(not1, not2, not3);


//static void DurumYazdir(double ortalama)
//{
//    if (ortalama >= 60)
//    {
//        Console.WriteLine($"Tebrikler, geçtiniz. Ortalama: {ortalama}");
//    }
//    else
//    {
//        Console.WriteLine($"Maalesef, kaldınız. Ortalama: {ortalama}");
//    }
//}
//DurumYazdir(sonuc2);


//Console.WriteLine("*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/\n\n");


//Console.WriteLine("Öğrenci Not Ortalama Sistemi");
//Console.WriteLine("----------------------------");

//double note1 = NotAl(1);
//double note2 = NotAl(2);
//double note3 = NotAl(3);

//double ortalama = OrtalamaBul(note1, note2, note3);

//DurumYazdir(ortalama);


//static double NotAl(int sinavNo)
//{
//    while (true)
//    {
//        Console.Write($"{sinavNo}. sınav notunu giriniz: ");

//        string? giris = Console.ReadLine();

//        if (double.TryParse(giris, out double note)
//            && note >= 0
//            && note <= 100)
//        {
//            return note;
//        }

//        Console.WriteLine("Hatalı giriş! 0 ile 100 arasında bir sayı giriniz.");
//    }
//}



//static double OrtalamaBul2(double x, double y, double z)
//{
//    double ortalama = (x + y + z) / 3;
//    return ortalama;
//}


//static void DurumYazdir2(double ortalama)
//{
//    if (ortalama >= 50)
//    {
//        Console.WriteLine($"Tebrikler, geçtiniz. Ortalama: {ortalama:F2}");
//    }
//    else
//    {
//        Console.WriteLine($"Maalesef, kaldınız. Ortalama: {ortalama:F2}");
//    }
//}

//Console.WriteLine("*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/\n\n");

//Console.WriteLine("Öğrenci Not Ortalama Sistemi");
//Console.WriteLine("----------------------------");


//int sinavSayisi;
//Console.Write("Kaç sınav notu gireceksiniz? ");
//sinavSayisi = Convert.ToInt32(Console.ReadLine());
//double[] notlar = new double[sinavSayisi];

//for (int i = 0; i < sinavSayisi; i++)
//{
//    Console.Write($"{i + 1}. sınav notunu giriniz: ");
//    notlar[i] = Convert.ToDouble(Console.ReadLine());
//}
//double ortalama3 = OrtalamaBul3(notlar);
//DurumYazdir3(ortalama3);

//static double OrtalamaBul3(double[] notlar)
//{
//    double toplam = 0;
//    foreach (double not in notlar)
//    {
//        toplam += not;
//    }
//    return toplam / notlar.Length;
//}

//static void DurumYazdir3(double ortalama)
//{
//    if (ortalama >= 50)
//    {
//        Console.WriteLine($"Tebrikler, geçtiniz. Ortalama: {ortalama:F2}");
//    }
//    else
//    {
//        Console.WriteLine($"Maalesef, kaldınız. Ortalama: {ortalama:F2}");
//    }
//}
//Console.WriteLine("*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/\n\n");

using CSharp.AlgorithmPractice;

//Console.WriteLine("Öğrenci Not Ortalama Sistemi");
//Console.WriteLine("----------------------------");


//int sinavSayisi;
//Console.Write("Kaç sınav notu gireceksiniz? ");
//sinavSayisi = Convert.ToInt32(Console.ReadLine());
//double[] notlar = new double[sinavSayisi];

//for (int i = 0; i < sinavSayisi; i++)
//{
//    Console.Write($"{i + 1}. sınav notunu giriniz: ");
//    notlar[i] = Convert.ToDouble(Console.ReadLine());
//}
//double ortalama3 = Hesaplama.OrtalamaBul3(notlar);
//Hesaplama.DurumYazdir3(ortalama3);


//Hesaplama hesaplama = new Hesaplama();
//var sonuc = hesaplama.Carp(3, 5);
//Console.WriteLine($"Sonuç : {sonuc}");


//Hesaplama ciftSayiHesaplama = new Hesaplama();
//int[] sayilar = { 12, 7, 24, 9, 16, 3, 8 };
//int ciftSayiAdedi = ciftSayiHesaplama.CiftSayiAdedi(sayilar);
//Console.WriteLine($"Çift sayı adedi: {ciftSayiAdedi}");

//Kitap kitap = new Kitap
//{
//    Id = 1,
//    KitapAdi = "C# Programlama",
//    Yazar = "Doğan Alıcı",
//    SayfaSayisi = 350,
//    YayinYili = 2023
//};
//Console.WriteLine($"Kitap Bilgileri:\nId: {kitap.Id}\nKitap Adı: {kitap.KitapAdi}\nYazar: {kitap.Yazar}\nSayfa Sayısı: {kitap.SayfaSayisi}\nYayın Yılı: {kitap.YayinYili}");

//List<Kitap> kitapListesi = new List<Kitap>
//{
//    new Kitap { Id = 1, KitapAdi = "C# Programlama", Yazar = "Doğan Alıcı", SayfaSayisi = 350, YayinYili = 2023 },
//    new Kitap { Id = 2, KitapAdi = "Java Programlama", Yazar = "Ahmet Yılmaz", SayfaSayisi = 400, YayinYili = 2022 },
//    new Kitap { Id = 3, KitapAdi = "Python Programlama", Yazar = "Mehmet Demir", SayfaSayisi = 300, YayinYili = 2021 }
//};
//foreach (var k in kitapListesi)
//{
//    Console.WriteLine($"Id: {k.Id}, Kitap Adı: {k.KitapAdi}, Yazar: {k.Yazar}, Sayfa Sayısı: {k.SayfaSayisi}, Yayın Yılı: {k.YayinYili}");
//}

//Console.Write("\nAranacak kitap Id : ");
//int kitapId = Convert.ToInt32(Console.ReadLine());
//Kitap arananKitap = kitapListesi.FirstOrDefault(k => k.Id == kitapId);
//if (arananKitap != null)
//{
//    Console.WriteLine($"Aranan Kitap Bilgileri:\nId: {arananKitap.Id}\nKitap Adı: {arananKitap.KitapAdi}\nYazar: {arananKitap.Yazar}\nSayfa Sayısı: {arananKitap.SayfaSayisi}\nYayın Yılı: {arananKitap.YayinYili}");
//}
//else
//{
//    Console.WriteLine("Aradığınız kitap bulunamadı.");
//}

//Kitap kitap1 = new Kitap(1, "C# Programlama", "Doğan Alıcı", 350, 2023);
//Kitap kitap2 = new Kitap(2, "Java Programlama", "Ahmet Yılmaz", 400, 2022);
//Kitap kitap3 = new Kitap(3, "Python Programlama", "Mehmet Demir", 300, 2021);
//kitap1.KitapAdi = "C# Programlama - Güncellenmiş";
//Console.WriteLine($"Kitap 1: {kitap1.KitapAdi} - {kitap1.Yazar}");
//Console.WriteLine($"Kitap 2: {kitap2.KitapAdi} - {kitap2.Yazar}");
//Console.WriteLine($"Kitap 3: {kitap3.KitapAdi} - {kitap3.Yazar}");


//BankaHesabi hesap = new BankaHesabi(1, "Doğan Alıcı", 1000);
//hesap.ParaYatir(500);
//hesap.ParaCek(300);
//hesap.ParaCek(2000);
//hesap.ParaYatir(-100);
//var bakiye = hesap.Bakiye;
//Console.WriteLine($"Son bakiye: {bakiye} TL");

//BankaHesabi hesap2 = new BankaHesabi(2, "Ahmet Yılmaz", 0);
//BankaHesabi hesap3 = new BankaHesabi(3, "Mehmet Demir", -500);

//Otomobil otomobil = new Otomobil(1, "Toyota", "Corolla", 4);
//Motosiklet motosiklet = new Motosiklet(2, "Honda", "CBR500R", 500);

//otomobil.BilgiGoster();
//Console.WriteLine("-------");
//motosiklet.BilgiGoster();
//Console.WriteLine("-------");
//otomobil.KilometreArtir(150);
//otomobil.KilometreArtir(50); 
//otomobil.KilometreArtir(-100); // Hatalı giriş örneği

//otomobil.BilgiGoster();

List<Arac> araclar = new List<Arac>
{
    new Otomobil(1, "Toyota", "Corolla", 4),
    new Motosiklet(2, "Honda", "CBR500R", 500),
    new Otomobil(3, "Ford", "Focus", 5),
    new Motosiklet(4, "Yamaha", "MT-07", 700),
    new Kamyon(5, "Mercedes", "Actros", 18000),
    new Kamyon(6, "Volvo", "FH16", 20000)
};

foreach (var arac in araclar)
{
    arac.KilometreArtir(100); // Her araca 100 km ekliyoruz
    arac.BilgiGoster();
    arac.YakitTuruGoster();


    if (arac is IBakim bakimYapilabilir)
    {
        bakimYapilabilir.BakimYap();
    }
    else
    {
        Console.WriteLine($"{arac.Marka} - {arac.Model} araç bakım kapsamında değil.");
    }
    Console.WriteLine("----------------------------------");
}
