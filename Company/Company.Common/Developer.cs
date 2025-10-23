//developer.cs
namespace Company.Common
{
    public class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; }
        public string Level { get; set; }

        // Конструктор для десеріалізації
        public Developer() { }

        // Конструктор
        public Developer(string firstName, string lastName, string language, string level)
            : base(firstName, lastName)
        {
            ProgrammingLanguage = language;
            Level = level;
        }

        // Метод
        public override void Work()
        {
            Console.WriteLine($"{FirstName} {LastName} пише код на {ProgrammingLanguage}.");
        }

        public override string ToString()
        {
            return base.ToString() + $", Level: {Level} {ProgrammingLanguage} Developer";
        }
    }
}