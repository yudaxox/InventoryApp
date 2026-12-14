using InventoryApp.Models;

namespace InventoryApp.Tests;

public class ProductTests
{
    // 測物件：① new 一個商品 → ② 叫 void 方法 → ③ 看屬性
    [Fact]
    public void AddStock_10_StockBecomes50()
    {
        // ① 準備：new 一個商品，庫存 40
        Product p = new Product("P001", "原子筆", "文具", 15m, 40, 10);

        // ② 執行：AddStock 是 void，沒有東西可以接
        p.AddStock(10);

        // ③ 檢查：庫存屬性變成多少
        Assert.Equal(50, p.Stock);
    }

    [Fact]
    public void RemoveStock_5_StockBecomes35()
    {
        Product p = new Product("P001", "原子筆", "文具", 15m, 40, 10);

        p.RemoveStock(5);

        Assert.Equal(35, p.Stock);
    }

    // 第 54 課的 Theory：安全庫存 10，邊界兩邊各測一個
    [Theory]
    [InlineData(9, true)]     // 9 < 10 → 要補貨
    [InlineData(10, false)]   // 10 < 10 是 false → 不用補貨
    public void IsLowStock_Boundary(int stock, bool expected)
    {
        Product p = new Product("P001", "原子筆", "文具", 15m, stock, 10);

        Assert.Equal(expected, p.IsLowStock);
    }

    // Assert.Throws 交回例外 → 檢查訊息＋庫存沒變
    [Fact]
    public void RemoveStock_TooMany_ThrowsOutOfStock()
    {
        Product p = new Product("P002", "筆記本", "文具", 45m, 8, 10);

        OutOfStockException ex = Assert.Throws<OutOfStockException>(() => p.RemoveStock(9));

        Assert.Equal("筆記本 只剩 8 個", ex.Message);   // 訊息對不對
        Assert.Equal(8, p.Stock);                        // 失敗了，庫存不能少
    }

    [Fact]
    public void Constructor_PriceZero_Throws()
    {
        ArgumentException ex = Assert.Throws<ArgumentException>(
            () => new Product("P009", "測試", "文具", 0m, 1, 1));

        Assert.Equal("價格要大於 0", ex.Message);
    }
}

    