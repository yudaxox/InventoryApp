using InventoryApp.Models;
using InventoryApp.Services;

namespace InventoryApp.Tests;

public class ProductStoreTests
{
    // 測 async 方法 → 測試方法也寫成 public async Task
    [Fact]
    public async Task SaveAsync_ThenLoadAsync_SameProducts()
    {
        // ① 準備：測試專用的檔名，先刪掉上次留下的
        string path = "test_save.json";
        File.Delete(path);
        ProductStore store = new ProductStore(path);
        List<Product> products = new List<Product>
        {
            new Product("P001", "原子筆", "文具", 15m, 40, 10),
            new Product("P004", "橡皮擦", "文具", 10m, 3, 5)
        };

        // ② 執行：存進去，再讀回來（都要 await）
        await store.SaveAsync(products);
        List<Product> loaded = await store.LoadAsync();

        // ③ 檢查：個數和內容一樣
        Assert.Equal(2, loaded.Count);
        Assert.Equal("橡皮擦", loaded[1].Name);
        Assert.Equal(3, loaded[1].Stock);
        Assert.True(loaded[1].IsLowStock);
    }

    [Fact]
    public async Task LoadAsync_NoFile_ReturnsEmpty()
    {
        string path = "test_nofile.json";
        File.Delete(path);
        ProductStore store = new ProductStore(path);

        List<Product> loaded = await store.LoadAsync();

        Assert.Empty(loaded);
    }
}