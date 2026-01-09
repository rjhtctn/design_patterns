using System;

namespace Prototype
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Prototype p1 = new Prototype("V1", "V2");
            p1.ShowInfo("Orijinal Nesne");

            Prototype p2 = (Prototype)p1.Clone();
            p2.ShowInfo("Klonlanmış Nesne");

            Console.WriteLine("--- Klon Değiştiriliyor ---");

            p2.Field1 = "Değişti!";

            p2.ShowInfo("Güncel Klon");
            p1.ShowInfo("Orijinal (Hala taş gibi)");
        }
    }
}