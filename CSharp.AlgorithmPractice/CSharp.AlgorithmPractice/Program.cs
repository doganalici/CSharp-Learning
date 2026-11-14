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


Hesaplama hesaplama = new Hesaplama();
var sonuc = hesaplama.Carp(3, 5);
Console.WriteLine($"Sonuç : {sonuc}");
