using System;

class Program
{
    static double Topla(double a, double b) => a + b;
    static double Cikar(double a, double b) => a - b;
    static double Carp(double a, double b) => a * b;
    static double Bol(double a, double b) => b != 0 ? a / b : throw new DivideByZeroException("Sıfıra bölünemez.");

    static void Main(string[] args)
    {
        Console.WriteLine("Kaç adet sayı gireceksiniz?");
        int adet = Convert.ToInt32(Console.ReadLine());

        double[] sayilar = new double[adet];

        for (int i = 0; i < adet; i++)
        {
            Console.Write($"Sayı {i + 1}: ");
            sayilar[i] = Convert.ToDouble(Console.ReadLine());
        }

        Console.Write("İşlem türünü seçin (+, -, *, /): ");
        string islem = Console.ReadLine();

        double sonuc = sayilar[0];

        for (int i = 1; i < adet; i++)
        {
            switch (islem)
            {
                case "+":
                    sonuc = Topla(sonuc, sayilar[i]);
                    break;
                case "-":
                    sonuc = Cikar(sonuc, sayilar[i]);
                    break;
                case "*":
                    sonuc = Carp(sonuc, sayilar[i]);
                    break;
                case "/":
                    sonuc = Bol(sonuc, sayilar[i]);
                    break;
                default:            
                    Console.WriteLine("Geçersiz işlem.");
                    return;
            }
        }

        Console.WriteLine($"Sonuç: {sonuc}");
    }
}
