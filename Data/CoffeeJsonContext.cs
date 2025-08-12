using coffee_net.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace coffee_net.Data
{
    [JsonSerializable(typeof(IEnumerable<Coffee>))]
    [JsonSerializable(typeof(List<Coffee>))]
    [JsonSerializable(typeof(Coffee))]
    [JsonSerializable(typeof(JsonElement))]
    [JsonSourceGenerationOptions(WriteIndented = true)]
    public partial class CoffeeJsonContext : JsonSerializerContext
    {
    }
}
