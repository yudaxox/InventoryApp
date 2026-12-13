using System.Text.Encodings.Web;
using System.Text.Json;
using InventoryApp.Models;

namespace InventoryApp.Services;

// 存檔員：只負責把商品存進 JSON 檔、從 JSON 檔讀回來（不管庫存規則、不印）
public class ProductStore
{
    // JSON 的設定：排整齊、中文照原樣（第 50 課）
    private static JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private string _path;   // 檔案路徑，new 的時候決定

    public ProductStore(string path)
    {
        _path = path;
    }

    // 存檔：List<Product> → JSON 文字 → 寫進檔案（整個蓋掉）
    public async Task SaveAsync(List<Product> products)
    {
        string json = JsonSerializer.Serialize(products, _jsonOptions);
        await File.WriteAllTextAsync(_path, json);
    }

    // 讀檔：檔案 → JSON 文字 → List<Product>
    public async Task<List<Product>> LoadAsync()
    {
        if (!File.Exists(_path))
        {
            return new List<Product>();        // 第一次執行，還沒有檔案 → 空的
        }
        string json = await File.ReadAllTextAsync(_path);
        List<Product>? products = JsonSerializer.Deserialize<List<Product>>(json);
        return products ?? new List<Product>();
    }
}