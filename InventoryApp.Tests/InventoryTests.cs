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

    [Fact]
    public void Sell_NotFound_Throws()
    {
        Inventory inventory = CreateSample();

        ArgumentException ex = Assert.Throws<ArgumentException>(() => inventory.Sell("P009", 1));

        Assert.Equal("找不到編號 P009", ex.Message);
    }

    [Fact]
    public void Remove_HasStock_Throws()
    {
        Inventory inventory = CreateSample();

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => inventory.Remove("P003"));

        Assert.Equal("礦泉水 還有 24 個，不能刪除", ex.Message);
        Assert.Equal(4, inventory.GetAll().Count);
    }

    [Fact]
    public void Remove_NoStock_Removed()
    {
        Inventory inventory = CreateSample();
        inventory.Sell("P003", 24);

        inventory.Remove("P003");

        Assert.Null(inventory.Find("P003"));
        Assert.Equal(3, inventory.GetAll().Count);
    }

    // ===== 第 61 課：範例 =====

    [Fact]
    public void GetTotalStock_Sample_Returns75()
    {
        Inventory inventory = CreateSample();

        int total = inventory.GetTotalStock();

        Assert.Equal(75, total);                      // 40 + 8 + 24 + 3
        Assert.Equal(4, inventory.GetAll().Count);    // 商品還是 4 項
    }

    // ===== 第 61 課：第 3 題 =====

    [Fact]
    public void GetOutOfStock_Sample_ReturnsEmpty()
    {
        Inventory inventory = CreateSample();

        List<Product> outList = inventory.GetOutOfStock();

        Assert.Empty(outList);
    }

    [Fact]
    public void GetOutOfStock_SellAll_ByIdOrder()
    {
        Inventory inventory = CreateSample();
        inventory.Sell("P004", 3);
        inventory.Sell("P002", 8);
        inventory.Add(new Product("P000", "尺", "文具", 25m, 0, 5));   // 編號最小，但最後才加入

        List<Product> outList = inventory.GetOutOfStock();
        List<string> ids = outList.Select(p => p.Id).ToList();

        Assert.Equal(new List<string> { "P000", "P002", "P004" }, ids);
    }

    // ===== 第 62 課：範例 =====

    [Fact]
    public void Sell_BecomesLow_RaisesLowStock()
    {
        Inventory inventory = CreateSample();
        List<string> alerts = new List<string>();
        inventory.LowStock += p => alerts.Add(p.Id);    // 訂閱：通知來了就記下編號

        inventory.Sell("P001", 35);                      // 40 → 5，低於安全庫存 10

        Assert.Equal(new List<string> { "P001" }, alerts);
    }

    [Fact]
    public void Sell_StillEnough_NoLowStock()
    {
        Inventory inventory = CreateSample();
        List<string> alerts = new List<string>();
        inventory.LowStock += p => alerts.Add(p.Id);

        inventory.Sell("P001", 5);                       // 40 → 35，還夠

        Assert.Empty(alerts);
    }

    // ===== 第 63 課：範例（參考型別） =====

    [Fact]
    public void GetAll_ClearList_InventoryKeepsProducts()
    {
        Inventory inventory = CreateSample();

        List<Product> list = inventory.GetAll();   // ToList 做出一張新的清單
        list.Clear();                               // 清掉的是這張新清單

        Assert.Equal(4, inventory.GetAll().Count);  // 倉庫的 _products 還是 4 項
    }

    [Fact]
    public void GetAll_ChangeProduct_SameObject()
    {
        Inventory inventory = CreateSample();

        Product p = inventory.GetAll()[0];          // 從新清單拿出 P001（40 個）
        p.AddStock(10);                             // 對它進貨 10 個

        Assert.Equal(85, inventory.GetTotalStock()); // 75 + 10：倉庫裡的 P001 也變了
    }
}