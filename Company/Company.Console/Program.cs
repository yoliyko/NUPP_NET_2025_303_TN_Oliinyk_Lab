// Файл: Program.cs (в проєкті Company.Console)

// --- ВИПРАВЛЕНО ---
// Підключаємо простір імен нашої бібліотеки
using Company.Common;
// Цей рядок вирішує конфлікт між нашим Task та системним Task
using Task = Company.Common.Task;

Console.WriteLine("--- Демонстрація CRUD сервісу для компанії ---");

var employeeService = new CrudService<Employee>();

Console.WriteLine("\n1. Створення нових об'єктів...");
var dev1 = new Developer("Іван", "Іваненко", "C#", "Senior");
var dev2 = new Developer("Петро", "Петренко", "JavaScript", "Middle");
var teamLead = new TeamLead("Марія", "Марченко", "E-commerce Platform", 5);

employeeService.Create(dev1);
employeeService.Create(dev2);
employeeService.Create(teamLead);

Console.WriteLine($"\nЗагальна кількість співробітників: {Employee.GetTotalEmployees()}");

Console.WriteLine("\n2. Виведення всіх співробітників:");
foreach (var emp in employeeService.ReadAll())
{
    Console.WriteLine(emp);
    emp.Work();
}

Console.WriteLine("\n3. Демонстрація методу розширення:");
Console.WriteLine($"Корпоративна пошта для {dev1.FirstName}: {dev1.GetCompanyEmail()}");

Console.WriteLine("\n4. Демонстрація подій:");
var task1 = new Task("Implement Login Page", "Create a secure login page.");
task1.OnTaskCompleted += (sender, e) =>
{
    Console.WriteLine($"[EVENT HANDLER]: Завдання '{e.TaskTitle}' було завершено о {e.CompletionTime}.");
};
teamLead.AssignTask(task1, dev2);
task1.CompleteTask();

Console.WriteLine("\n5. Збереження даних у файл...");
string filePath = "employees.json";
employeeService.Save(filePath);
Console.WriteLine($"Дані збережено у файл '{filePath}'.");

Console.WriteLine("\n6. Завантаження даних з файлу...");
var newEmployeeService = new CrudService<Employee>();
newEmployeeService.Load(filePath);
Console.WriteLine("Список співробітників після завантаження:");
foreach (var emp in newEmployeeService.ReadAll())
{
    Console.WriteLine(emp);
}

Console.WriteLine("\n7. Видалення об'єкта.");
Console.WriteLine($"Видалення співробітника {dev1.FirstName}...");
// --- ВИПРАВЛЕНО ---
// Викликаємо Remove, передаючи сам об'єкт, а не його Id
employeeService.Remove(dev1);
Console.WriteLine("Список співробітників після видалення:");
foreach (var emp in employeeService.ReadAll())
{
    Console.WriteLine(emp);
}