//employee.cs
namespace Company.Common
{
    public abstract class Employee : IEntity
    {
        // Статичне поле
        private static int employeeCounter;

        // Статичний конструктор
        static Employee()
        {
            employeeCounter = 0;
        }

        // Властивості
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime HireDate { get; set; }

        // Конструктор для десеріалізації
        public Employee() { }

        // Конструктор
        public Employee(string firstName, string lastName)
        {
            Id = Guid.NewGuid();
            FirstName = firstName;
            LastName = lastName;
            HireDate = DateTime.Now;
            employeeCounter++;
        }

        // Абстрактний метод
        public abstract void Work();

        // Статичний метод
        public static int GetTotalEmployees()
        {
            return employeeCounter;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {FirstName} {LastName}, Hired: {HireDate.ToShortDateString()}";
        }
    }
}