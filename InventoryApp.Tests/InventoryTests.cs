using InventoryApp.Models;
using InventoryApp.Services;

namespace InventoryApp.Tests;

public class InventoryTests
{
    // 每個測試都用這四個商品開始（和 AddSampleProducts 一樣）
    private static Inventory CreateSample()
    {
        Inventory inventory = new Inventory();
        inventory.Add(new Product("P001", "原子筆", "文具", 15m, 40, 10));
        inventory.Add(new Product("P002", "筆記本", "文具", 45m, 8, 10));
        inventory.Add(new Product("P003", "礦泉水", "飲料", 20m, 24, 12));
        inventory.Add(new Product("P004", "橡皮擦", "文具", 10m, 3, 5));
        return inventory;
    }

    [Fact]
    public void GetTotalValue_Sample_Returns1470()
    {
        Inventory inventory = CreateSample();

        decimal total = inventory.GetTotalValue();

        Assert.Equal(1470m, total);
    }

    [Fact]
    public void GetLowStock_Sample_LowestFirst()
    {
        Inventory inventory = CreateSample();

        List<Product> lowList = inventory.GetLowStock();
        List<string> ids = lowList.Select(p => p.Id).ToList();

        Assert.Equal(new List<string> { "P004", "P002" }, ids);
    }

    [Fact]
    public void Find_NotFound_ReturnsNull()
    {
        Inventory inventory = CreateSample();

        Product? p = inventory.Find("P999");

        Assert.Null(p);
    }

    [Fact]
    public void Add_DuplicateId_Throws()
    {
        Inventory inventory = CreateSample();
        Product dup = new Product("P001", "鉛筆", "文具", 10m, 5, 5);

        ArgumentException ex = Assert.Throws<ArgumentException>(() => inventory.Add(dup));

        Assert.Equal("編號 P001 已經有了", ex.Message);
    }
}