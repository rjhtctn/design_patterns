using DesignPatterns.Creational;
using System;

namespace Builder
{
    public class Program
    {
        public static void Main(string[] args)
        {
            EmployeeWithBuilder employee = new EmployeeBuilder("Firstame", "Lastname", 30, 123)
                .SetAddress("Adres")
                .SetMail("Email")
                .SetPhone("Telefon")
                .Build();

            Console.WriteLine(employee.ToString());
        }
    }
}