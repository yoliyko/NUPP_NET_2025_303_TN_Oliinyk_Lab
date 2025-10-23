namespace Company.Common
{
    public class TeamLead : Employee
    {
        public string ProjectName { get; set; }
        public int TeamSize { get; set; }

        // Конструктор для десеріалізації
        public TeamLead() { }

        // Конструктор
        public TeamLead(string firstName, string lastName, string projectName, int teamSize)
            : base(firstName, lastName)
        {
            ProjectName = projectName;
            TeamSize = teamSize;
        }

        // Метод
        public override void Work()
        {
            Console.WriteLine($"{FirstName} {LastName} керує проєктом '{ProjectName}'.");
        }

        // Метод
        public void AssignTask(Task task, Developer developer)
        {
            Console.WriteLine($"Завдання '{task.Title}' призначено для розробника {developer.FirstName}.");
        }

        public override string ToString()
        {
            return base.ToString() + $", Team Lead of '{ProjectName}'";
        }
    }
}