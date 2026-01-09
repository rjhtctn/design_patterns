using System;

namespace Prototype
{
    public class Prototype : IPrototype
    {
        public string Field1 { get; set; }
        public string Field2 { get; set; }

        public Prototype(string f1, string f2)
        {
            Field1 = f1;
            Field2 = f2;
        }
        public IPrototype Clone()
        {
            return new Prototype(this.Field1, this.Field2);
        }

        public void ShowInfo(string label)
        {
            Console.WriteLine($"{label} -> F1: {Field1}, F2: {Field2}");
        }
    }
}