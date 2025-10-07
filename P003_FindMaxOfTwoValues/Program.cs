using System;

namespace P003_FindMaxOfTwoValues
{
    class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            Console.WriteLine("Birinci Sayıyı girn ");

            a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("İkinci  Sayıyı girn ");
            b = Convert.ToInt32(Console.ReadLine());
            if (a > b)
            {
Console.WriteLine("İki sayıdan b,yik olanı: " + a);

            }
            else
            {
                Console.WriteLine("İki sayıdan Büyük olanı:"+b);

            }
           
        }
    }
}
