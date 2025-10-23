using System.Text.Json;
using System.Text.Json.Serialization;

namespace Company.Common
{
    public class EmployeeConverter : JsonConverter<Employee>
    {
        public override Employee Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (JsonDocument doc = JsonDocument.ParseValue(ref reader))
            {
                var root = doc.RootElement;
                if (root.TryGetProperty("ProgrammingLanguage", out _))
                {
                    return JsonSerializer.Deserialize<Developer>(root.GetRawText(), options);
                }
                if (root.TryGetProperty("ProjectName", out _))
                {
                    return JsonSerializer.Deserialize<TeamLead>(root.GetRawText(), options);
                }
                throw new NotSupportedException("Cannot deserialize Employee. Unknown type.");
            }
        }

        public override void Write(Utf8JsonWriter writer, Employee value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, (object)value, options);
        }
    }
}