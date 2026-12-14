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
}