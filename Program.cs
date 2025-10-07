using System;
using System.Net.NetworkInformation;

namespace P002_CylinderVolume
{
    class Program
    {
        /*Silindir hacim hesaplama 
            hacim=pi sayısı* yarıçapın karesi* yükseklik 
            */
        static void Main(string[] args)
        {

            int r;
            int h;
            int pi = 3;
            Console.WriteLine("Silindir yarıçapını giriniz: ");
            r = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Silindir yüksekliğini giriniz: ");
            h = Convert.ToInt32(Console.ReadLine());
            int v = pi * r * r * h;
            Console.WriteLine("Silindir hacmi : " + v);
             

 
        }
    }
}
