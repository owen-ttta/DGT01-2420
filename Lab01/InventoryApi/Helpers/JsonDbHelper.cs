using System.Text.Json;
using InventoryApi.Models;

namespace InventoryApi.Helpers;

public static class JsonDbHelper
{
    private const string FilePath = "db.json";
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public static List<Product> Load()
    {
        if (!File.Exists(FilePath)) return new List<Product>();
        var json = File.ReadAllText(FilePath);
        return JsonSerializer.Deserialize<List<Product>>(json, Options) ?? new List<Product>();
    }

    public static void Save(List<Product> products)
    {
        var json = JsonSerializer.Serialize(products, Options);
        File.WriteAllText(FilePath, json);
    }
}
