using DesignPatterns.Creational;

namespace Builder
{
    public class EmployeeBuilder
    {
        public readonly string firstName;
        public readonly string lastName;
        public readonly int age;
        public readonly int personalId;

        public string phone = "";
        public string address = "";
        public string mail = "";

        public EmployeeBuilder(string firstName, string lastName, int age, int personalId)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.age = age;
            this.personalId = personalId;
        }

        public EmployeeBuilder SetAddress(string address)
        {
            this.address = address;
            return this;
        }

        public EmployeeBuilder SetPhone(string phone)
        {
            this.phone = phone;
            return this;
        }

        public EmployeeBuilder SetMail(string mail)
        {
            this.mail = mail;
            return this;
        }
        public EmployeeWithBuilder Build()
        {
            return new EmployeeWithBuilder(this);
        }
    }
}