using Builder;

namespace DesignPatterns.Creational
{
    public class EmployeeWithBuilder
    {
        private readonly string firstName;
        private readonly string lastName;
        private readonly int age;
        private readonly int personalId;
        private readonly string phone;
        private readonly string address;
        private readonly string mail;
        public EmployeeWithBuilder(EmployeeBuilder builder)
        {
            firstName = builder.firstName;
            lastName = builder.lastName;
            age = builder.age;
            personalId = builder.personalId;
            phone = builder.phone;
            address = builder.address;
            mail = builder.mail;
        }

        public override string ToString()
        {
            return $"Employee: {firstName} {lastName}, Yaş: {age}, ID: {personalId}\n" +
                   $"Tel: {phone}, Adres: {address}, Mail: {mail}";
        }
    }
}