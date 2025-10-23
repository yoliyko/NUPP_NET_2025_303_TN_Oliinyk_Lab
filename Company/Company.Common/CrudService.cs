using System.Text.Json;

namespace Company.Common
{
    public class CrudService<T> : ICrudService<T> where T : IEntity
    {
        private List<T> _items = new List<T>();

        public void Create(T element)
        {
            if (element != null)
            {
                _items.Add(element);
            }
        }

        public T Read(Guid id) => _items.FirstOrDefault(item => item.Id == id);

        public IEnumerable<T> ReadAll() => _items;

        public void Update(T element)
        {
            var existingItem = Read(element.Id);
            if (existingItem != null)
            {
                var index = _items.IndexOf(existingItem);
                _items[index] = element;
            }
        }

        public void Remove(T element)
        {
            if (element != null)
            {
                _items.Remove(element);
            }
        }

        public void Save(string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true, Converters = { new EmployeeConverter() } };
            string jsonString = JsonSerializer.Serialize(_items, options);
            File.WriteAllText(filePath, jsonString);
        }

        public void Load(string filePath)
        {
            if (File.Exists(filePath))
            {
                string jsonString = File.ReadAllText(filePath);
                var options = new JsonSerializerOptions { Converters = { new EmployeeConverter() } };
                _items = JsonSerializer.Deserialize<List<T>>(jsonString, options) ?? new List<T>();
            }
        }
    }
}