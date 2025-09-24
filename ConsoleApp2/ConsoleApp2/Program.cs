
using System;
class Program
{

    static void Main()
    {
        int yas = 19;
        double boy = 1.61;
        string ad = "Sena";
        bool mezunMu = false;

        Console.WriteLine("Ad:" + ad);
        Console.WriteLine("Yaş:" + yas);
        Console.WriteLine("Boy:" + boy);
        Console.WriteLine("Mezun mu? " + mezunMu);

        Deneme();
   



        int not = 85;

        if (not >= 90)
            Console.WriteLine("Harf Notu AA");
        else if (not >= 80)
            Console.WriteLine("Harf Notu BA");
        else
            Console.WriteLine("Harf Notu BB");

        int gun = 3;

        switch (gun)
        {
            case 1:
                Console.WriteLine("Pazartesi");
                break;
            case 2:
                Console.WriteLine("Salı");
                break;
            case 3:
                Console.WriteLine("Çarşamba");
                break;
            default:
                Console.WriteLine("Bilinmeyen gün");
                break;
        }

        string[] sehirler = { "Ankara", "İstanbul", "İzmir" };
        foreach (string sehir in sehirler)
        { 
            Console.WriteLine(sehir); 
        }

        for (int i = 0; i <= sehirler.Length; i++)
        {         
            
            

            if (i==sehirler.Length)
            {
                Console.WriteLine("Toplam şehir sayısı: "+sehirler.Length);
            }
        }



    }

    static void Deneme()
    {
        Selamla("Sena");
        int sonuc = Topla(5, 3);
        Console.WriteLine("Toplam: " + sonuc);
    }
    static void Selamla(string isim)
    {
        Console.WriteLine("Merhaba " + isim);
    }

    static int Topla(int a, int b)
    {
        return a + b;
    }
    
}
