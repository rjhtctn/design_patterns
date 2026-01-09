using System;
using System.Collections.Generic;

namespace Composite
{
    public class CompositeDemo
    {
        public void Run()
        {
            Department finance = new FinanceDepartment();
            Department sales = new SalesDepartment();

            Department regionalDirectorate = new RegionalDirectorate(new List<Department> { finance, sales });

            Console.WriteLine("Departman İsimleri: " + regionalDirectorate.GetName());
            Console.WriteLine("Tüm Çalışanlar: " + string.Join(", ", regionalDirectorate.GetEmployees()));
            Console.WriteLine("Rapor Sayısı: " + regionalDirectorate.GetReports().Count);
        }
    }
}