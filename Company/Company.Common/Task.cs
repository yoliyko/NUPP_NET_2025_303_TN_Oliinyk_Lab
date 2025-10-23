namespace Company.Common
{
    // Делегат
    public delegate void TaskCompletedEventHandler(object sender, TaskEventArgs e);

    public class TaskEventArgs : EventArgs
    {
        public string TaskTitle { get; }
        public DateTime CompletionTime { get; }

        public TaskEventArgs(string title)
        {
            TaskTitle = title;
            CompletionTime = DateTime.Now;
        }
    }

    public class Task : IEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; private set; }

        // Подія
        public event TaskCompletedEventHandler OnTaskCompleted;

        // Конструктор
        public Task(string title, string description)
        {
            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            IsCompleted = false;
        }

        // Метод
        public void CompleteTask()
        {
            if (!IsCompleted)
            {
                IsCompleted = true;
                Console.WriteLine($"Завдання '{Title}' було виконано!");
                OnTaskCompleted?.Invoke(this, new TaskEventArgs(this.Title));
            }
        }

        public override string ToString()
        {
            return $"ID: {Id}, Title: {Title}, Completed: {IsCompleted}";
        }
    }
}