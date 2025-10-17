//İstifadəçidən 5 ədəd daxil etməsini istə və onları massivdə saxla.
//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Program
//{
//    static void Main()
//    {
//        // 1. İstifadəçidən 5 ədəd daxil et və massivdə saxla
//        int[] massiv = new int[5];
//        Console.WriteLine("Zəhmət olmasa 5 ədəd daxil edin:");
//        for (int i = 0; i < 5; i++)
//        {
//            Console.Write($"Ədəd {i + 1}: ");
//            massiv[i] = Convert.ToInt32(Console.ReadLine());
//        }

//        Console.WriteLine("\nDaxil edilmiş massiv:");
//        Console.WriteLine(string.Join(", ", massiv));
//    }
//}
//Daha sonra bu massivdəki elementlərin ümumi cəmini ekrana çıxar.
//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] massiv = new int[5];
//        int cem = 0;

//        Console.WriteLine("Zəhmət olmasa 5 ədəd daxil edin:");

//        for (int i = 0; i < massiv.Length; i++)
//        {
//            Console.Write($"Ədəd {i + 1}: ");
//            massiv[i] = Convert.ToInt32(Console.ReadLine());
//            cem += massiv[i];  // Daxil edilən ədədi cəmə əlavə et
//        }

//        Console.WriteLine($"\nDaxil etdiyiniz ədədlərin cəmi: {cem}");
//    }
//}


//Massivdə olan bütün ədədləri böyüyə doğru sırala və ekrana çıxar.
//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] massiv = new int[5];

//        Console.WriteLine("Zəhmət olmasa 5 ədəd daxil edin:");

//        for (int i = 0; i < massiv.Length; i++)
//        {
//            Console.Write($"Ədəd {i + 1}: ");
//            massiv[i] = Convert.ToInt32(Console.ReadLine());
//        }

//        // Massivi böyüyə doğru sırala
//        Array.Sort(massiv);

//        Console.WriteLine("\nMassiv böyüyə doğru sıralanmışdır:");
//        foreach (int eded in massiv)
//        {
//            Console.Write(eded + " ");
//        }
//        Console.WriteLine();
//    }
//}




//Massivdə olan bütün ədədləri tərsinə çevir və ekrana çıxar.

//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] massiv = new int[5];

//        Console.WriteLine("Zəhmət olmasa 5 ədəd daxil edin:");

//        for (int i = 0; i < massiv.Length; i++)
//        {
//            Console.Write($"Ədəd {i + 1}: ");
//            massiv[i] = Convert.ToInt32(Console.ReadLine());
//        }

//        // Massivi tərsinə çevir
//        Array.Reverse(massiv);

//        Console.WriteLine("\nMassiv tərsinə çevrilmişdir:");
//        foreach (int eded in massiv)
//        {
//            Console.Write(eded + " ");
//        }
//        Console.WriteLine();
//    }
//}



//Massivdə ən böyük və ən kiçik ədədi tap və ekrana çıxar.


//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] massiv = new int[5];

//        Console.WriteLine("Zəhmət olmasa 5 ədəd daxil edin:");

//        for (int i = 0; i < massiv.Length; i++)
//        {
//            Console.Write($"Ədəd {i + 1}: ");
//            massiv[i] = Convert.ToInt32(Console.ReadLine());
//        }

//        int enBoyuk = massiv[0];
//        int enKicik = massiv[0];

//        for (int i = 1; i < massiv.Length; i++)
//        {
//            if (massiv[i] > enBoyuk)
//                enBoyuk = massiv[i];

//            if (massiv[i] < enKicik)
//                enKicik = massiv[i];
//        }

//        Console.WriteLine($"\nMassivdə ən böyük ədəd: {enBoyuk}");
//        Console.WriteLine($"Massivdə ən kiçik ədəd: {enKicik}");
//    }
//}

//Massivdə müəyyən bir ədədin mövcud olub-olmadığını yoxla.
//Əgər varsa “tapıldı”, yoxdursa “tapılmadı” mesajı çıxar.

//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] massiv = new int[5];

//        Console.WriteLine("Zəhmət olmasa 5 ədəd daxil edin:");

//        for (int i = 0; i < massiv.Length; i++)
//        {
//            Console.Write($"Ədəd {i + 1}: ");
//            massiv[i] = Convert.ToInt32(Console.ReadLine());
//        }

//        Console.Write("\nAxtarmaq istədiyiniz ədədi daxil edin: ");
//        int axtarilan = Convert.ToInt32(Console.ReadLine());

//        bool tapildi = false;
//        foreach (int eded in massiv)
//        {
//            if (eded == axtarilan)
//            {
//                tapildi = true;
//                break;
//            }
//        }

//        if (tapildi)
//            Console.WriteLine("Tapıldı.");
//        else
//            Console.WriteLine("Tapılmadı.");
//    }
//}




//2 fərqli ədədlər massivini bir massivdə birləşdir və ekrana çıxar.
//using System;
//using System.Linq;

//class Program
//{
//    static void Main()
//    {
//        int[] massiv1 = { 1, 2, 3 };
//        int[] massiv2 = { 4, 5, 6 };

//        // Massivləri birləşdiririk
//        int[] birlesmisMassiv = massiv1.Concat(massiv2).ToArray();

//        Console.WriteLine("Birləşdirilmiş massiv:");
//        foreach (int eded in birlesmisMassiv)
//        {
//            Console.Write(eded + " ");
//        }
//        Console.WriteLine();
//    }
//}

//Massivdəki təkrarlanan elementləri çıxar və unikal ədədləri ekrana yaz.

//using System;
//using System.Linq;

//class Program
//{
//    static void Main()
//    {
//        int[] massiv = new int[5];

//        Console.WriteLine("Zəhmət olmasa 5 ədəd daxil edin:");

//        for (int i = 0; i < massiv.Length; i++)
//        {
//            Console.Write($"Ədəd {i + 1}: ");
//            massiv[i] = Convert.ToInt32(Console.ReadLine());
//        }

//        // Təkrarlananları çıxarırıq, unikal ədədləri alırıq
//        int[] unikalMassiv = massiv.Distinct().ToArray();

//        Console.WriteLine("\nUnikal ədədlər:");
//        foreach (int eded in unikalMassiv)
//        {
//            Console.Write(eded + " ");
//        }
//        Console.WriteLine();
//    }
//}


//Massivdəki bütün ədədlərin orta qiymətini hesabla və ekrana çıxar.
//using System;
//using System.Linq;

//class Program
//{
//    static void Main()
//    {
//        int[] massiv = new int[5];

//        Console.WriteLine("Zəhmət olmasa 5 ədəd daxil edin:");

//        for (int i = 0; i < massiv.Length; i++)
//        {
//            Console.Write($"Ədəd {i + 1}: ");
//            massiv[i] = Convert.ToInt32(Console.ReadLine());
//        }

//        double orta = massiv.Average();

//        Console.WriteLine($"\nMassivdəki ədədlərin orta qiyməti: {orta:F2}");
//    }
//}

//Massivdəki elementlərin hamısını bir stringə çevir, aralarında - qoy (məsələn: "1-2-3-4").

//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] massiv = new int[5];

//        Console.WriteLine("Zəhmət olmasa 5 ədəd daxil edin:");

//        for (int i = 0; i < massiv.Length; i++)
//        {
//            Console.Write($"Ədəd {i + 1}: ");
//            massiv[i] = Convert.ToInt32(Console.ReadLine());
//        }

//        string birlesmisString = string.Join("-", massiv);

//        Console.WriteLine($"\nMassivin string formatı: {birlesmisString}");
//    }
//}

//Bir massivdəki ilk 3 elementi başqa bir masssivə köçür və yeni massivdə saxla.
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] massiv = new int[5];

        Console.WriteLine("Zəhmət olmasa 5 ədəd daxil edin:");

        for (int i = 0; i < massiv.Length; i++)
        {
            Console.Write($"Ədəd {i + 1}: ");
            massiv[i] = Convert.ToInt32(Console.ReadLine());
        }

        // İlk 3 elementi seçirik və yeni massivə köçürürük
        int[] yeniMassiv = massiv.Take(3).ToArray();

        Console.WriteLine("\nYeni massiv (ilk 3 element):");
        foreach (int eded in yeniMassiv)
        {
            Console.Write(eded + " ");
        }
        Console.WriteLine();
    }
}
