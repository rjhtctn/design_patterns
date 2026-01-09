using System;

namespace Singleton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Singleton singleton1 = Singleton.getInstance();
            Console.WriteLine(singleton1.getInfo());

            Singleton singleton2 = Singleton.getInstance();
            singleton2.setInfo("Changed value");

            Console.WriteLine(singleton2.getInfo());
            Console.WriteLine(singleton1.getInfo());
        }
    }
}