using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace oyungelistirme
{
    //*************HAFTA 2 *******************
    //STACK SORULARI
    //--------------soru1*1..n arası sayıları push et. Sonra pop ederek toplamını yazdır.
    #region
    //using System;
    //using System.Collections.Generic;

    //class Program
    //{
    //    static void Main()
    //    {
    //        Stack<int> stack = new Stack<int>();
    //        int n = 5;
    //        int toplam = 0;

    //        for (int i = 1; i <= n; i++)
    //        {
    //            stack.Push(i);
    //        }

    //        while (stack.Count > 0)
    //        {
    //            toplam += stack.Pop();
    //        }

    //        Console.WriteLine(toplam);
    //    }
    //}


    #endregion
}

//--------soru2* Kelimeyi stack ile ters çevir.
#region
//class Program
//    {
//        static void Main()
//        {
//            string kelime = "game";
//            Stack<char> stack = new Stack<char>();

//            foreach (char c in kelime)
//            {
//                stack.Push(c);
//            }

//            while (stack.Count > 0)
//            {
//                Console.Write(stack.Pop());
//            }

//        }
//    }
#endregion

//--------soru3*undo sistemi yap.
#region
//class Program
//{
//    static void Main()
//    {
//        Stack<string> islemler = new Stack<string>();

//        islemler.Push("Add");
//        islemler.Push("Remove");
//        islemler.Push("Update");

//        string komut = "undo";

//        if (komut == "undo" && islemler.Count > 0)
//        {
//            Console.WriteLine("Geri alındı: " + islemler.Pop());
//        }


//    }

//}
#endregion

//-----------soru4*Peek ile çift mi kontrol et.
#region
//class Program
//{
//    static void Main()
//    {
//        Stack<int> stack = new Stack<int>();
//        stack.Push(3);

//        for (int i = 0; i < 10; i++)
//        {
//            int ust = stack.Peek();

//            if (ust % 2 == 0)
//                stack.Pop();
//            else
//                stack.Push(ust + 1);
//        }

//    }

//}
#endregion


//------------soru5*Parantez dengesi kontrolü.
#region
//class Program
//{
//    static void Main()
//    {
//        string metin = "(())()";
//        Stack<char> stack = new Stack<char>();

//        foreach (char c in metin)
//        {
//            if (c == '(')
//                stack.Push(c);
//            else if (c == ')')
//            {
//                if (stack.Count == 0)
//                {
//                    Console.WriteLine("Dengesiz");
//                    return;
//                }
//                stack.Pop();
//            }
//        }

//        if (stack.Count == 0)
//            Console.WriteLine("Dengeli");
//        else
//            Console.WriteLine("Dengesiz");

//    }

//}
#endregion

//---------------------------------------------------------
//heap(PriorityQueue) SORULARI
//------------soru1*Görevleri önceliğe göre çalıştır.
#region
//class Program
//{
//    static void Main()
//    {
//        var tasks = new List<(string task, int priority)>
//        {
//            ("Task1",3),
//            ("Task2",1),
//            ("Task3",5),
//            ("Task4",2),
//            ("Task5",4),
//            ("Task6",0)
//        };

//        var sorted = tasks.OrderBy(t => t.priority);

//        foreach (var item in sorted)
//        {
//            Console.WriteLine(item.task);
//        }
//    }
//}
#endregion

//----------------soru2*Bir int dizisinin en küçük 5 elemanını bul
#region
//class Program
//{
//    static void Main()
//    {
//        int[] numbers = { 9, 2, 7, 1, 6, 3, 8, 4, 5 };

//        var smallest = numbers.OrderBy(n => n).Take(5);

//        foreach (var item in smallest)
//        {
//            Console.WriteLine(item);
//        }
//    }
//}
#endregion

//------------soru3*Max Heap davranışı (en yüksek 3 oyuncu)
#region
//class Program
//{
//    static void Main()
//    {
//        var players = new List<(string name, int score)>
//        {
//            ("Ali",80),
//            ("Veli",85),
//            ("Ayse",95),
//            ("Mehmet",90),
//            ("Zeynep",92)
//        };

//        var best = players.OrderByDescending(p => p.score).Take(3);

//        foreach (var item in best)
//        {
//            Console.WriteLine(item.name);
//        }
//    }
//}
#endregion

//----------soru4*AI görev seçimi
#region
//class Program
//{
//    static void Main()
//    {
//        var tasks = new List<(string task, int priority)>
//        {
//            ("Patrol",5),
//            ("Chase",2),
//            ("Attack",1),
//            ("Run",0)
//        };

//        var sorted = tasks.OrderBy(t => t.priority);

//        foreach (var item in sorted)
//        {
//            Console.WriteLine(item.task);
//        }
//    }
//}
#endregion

//----------soru5*Aynı priority varsa eklenme sırasını koru (stability)
#region
//class Program
//{
//    static void Main()
//    {
//        var tasks = new List<(string task, int priority, int order)>
//        {
//            ("Task1",2,1),
//            ("Task2",1,2),
//            ("Task3",2,3),
//            ("Task4",1,4),
//            ("Task5",3,5)
//        };

//        var sorted = tasks
//            .OrderBy(t => t.priority)
//            .ThenBy(t => t.order);

//        foreach (var item in sorted)
//        {
//            Console.WriteLine(item.task);
//        }
//    }
//}
#endregion

//--------------soru6*K Adet En Yakın Noktayı Seçme (2D)
#region
//class Program
//{
//    static void Main()
//    {
//        var points = new List<(int x, int y)>
//       {
//        (3, 4), (1, 2), (0, 1), (10, 10), (2, 2)
//       };

//        int K = 3;

//        // Mesafeye (x*x + y*y) göre küçükten büyüğe sırala ve ilk K tanesini al
//        var closestPoints = points
//            .OrderBy(p => p.x * p.x + p.y * p.y)
//            .Take(K);

//        Console.WriteLine($"En yakin {K} nokta:");
//        foreach (var p in closestPoints)
//        {
//            Console.WriteLine($"Nokta: ({p.x}, {p.y})");
//        }
//    }
//}
#endregion

//---------------soru7*Akış (Stream) İçinden Median Bulma
#region
class Program
{
    static void Main()
    {
        // 7. Soru: Akis (Stream) Median
        List<int> numbers = new List<int>();
        int[] stream = { 5, 15, 1, 3, 2, 8, 7, 9, 10, 6, 11, 4 };

        Console.WriteLine("\nAkis Median Hesaplama:");
        foreach (var num in stream)
        {
            numbers.Add(num);
            numbers.Sort(); // Sayıları her adımda küçükten büyüğe dizer

            double median;
            int count = numbers.Count;
            if (count % 2 == 0)
            {
                /* [cite_start]*/// Çift sayıda eleman varsa ortadaki iki sayının ortalaması 
                median = (numbers[count / 2 - 1] + numbers[count / 2]) / 2.0;
            }
            else
            {
                /*[cite_start]*/// Tek sayıda eleman varsa tam ortadaki kök değer 
                median = numbers[count / 2];
            }
            Console.WriteLine($"Gelen Sayi: {num} -> Guncel Median: {median}");
        }
    }
}
#endregion