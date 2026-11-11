int[] sayilar = { 12, 8, 26, 4, 16 };
int enBuyuk = sayilar[0];
int enKucuk = sayilar[0];
double toplam = sayilar[0];

for (int i = 1; i < sayilar.Length; i++)
{
    if (sayilar[i] > enBuyuk)
    {
        enBuyuk = sayilar[i];
    }

    if (sayilar[i] < enKucuk)
    {
        enKucuk = sayilar[i];
    }

    toplam += sayilar[i];
}

Console.WriteLine($"En büyük sayı : {enBuyuk}");
Console.WriteLine($"En küçük sayı : {enKucuk}");
Console.WriteLine($"Ortalama : {toplam / sayilar.Length}");

Console.WriteLine("*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/\n\n");

static int BuyukOlaniBul(int a, int b)
{
    if (a >= b)
    {
        return a;
    }
    else
    {
        return b;
    }
}

int a, b;
Console.WriteLine("İki sayı giriniz.");

Console.Write("Birinci sayı : ");
a = Convert.ToInt32(Console.ReadLine());

Console.Write("İkinci sayı : ");
b = Convert.ToInt32(Console.ReadLine());

var Sonuc = BuyukOlaniBul(a, b);
Console.WriteLine($"Büyük olan sayı : {Sonuc}");

Console.WriteLine("*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/*/\n\n");

int[] sayilar2 = { 12, 8, 27, 4, 16 };

//int sonuc = DizininEnBuyugunuBul(sayilar2);
int sonuc = DizininEnBuyugunuBul(new int[] { 45, 12, 90, 3 });

Console.WriteLine($"Dizinin en büyük sayısı: {sonuc}");

static int DizininEnBuyugunuBul(int[] dizi)
{
    int enBuyuk = dizi[0];

    for (int i = 1; i < dizi.Length; i++)
    {
        if (dizi[i] > enBuyuk)
        {
            enBuyuk = dizi[i];
        }
    }

    return enBuyuk;
}
