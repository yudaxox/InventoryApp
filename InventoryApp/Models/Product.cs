namespace InventoryApp.Models;

// 商品：自己的數字規則自己管（庫存不能變負的、數量要大於 0）
public class Product
{
    public string Id { get; }                   // 編號，例如 P001
    public string Name { get; }                 // 名稱
    public string Category { get; }             // 分類，例如 文具、飲料
    public decimal Price { get; private set; }  // 價格（外面不能直接改）
    public int Stock { get; private set; }      // 庫存（外面不能直接改）
    public int SafetyStock { get; }             // 安全庫存：低於這個數字就要補貨
    
    // 計算屬性：庫存低於安全庫存 → true
    public bool IsLowStock => Stock < SafetyStock;

    public Product(string id, string name, string category, decimal price, int stock, int safetyStock)
    {
        if (price <= 0)
        {
            throw new ArgumentException("價格要大於 0");
        }
        if (stock < 0)
        {
            throw new ArgumentException("庫存不能是負的");
        }
        Id = id;
        Name = name;
        Category = category;
        Price = price;
        Stock = stock;
        SafetyStock = safetyStock;
    }

    // 進貨：庫存增加
    public void AddStock(int qty)
    {
        if (qty <= 0)
        {
            throw new ArgumentException("數量要大於 0");
        }
        Stock += qty;
    }

    // 賣出：庫存減少，不夠就丟出 OutOfStockException
    public void RemoveStock(int qty)
    {
        if (qty <= 0)
        {
            throw new ArgumentException("數量要大於 0");
        }
        if (qty > Stock)
        {
            throw new OutOfStockException($"{Name} 只剩 {Stock} 個");
        }
        Stock -= qty;
    }

    public override string ToString()
    {
        return $"{Id} {Name}（{Category}）{Price:N0} 元，庫存 {Stock}";
    }

    public void ChangePrice(decimal newPrice) 
    {
        if (newPrice <= 0) 
        {
            throw new ArgumentException("價格要大於 0");
        }
        Price = newPrice;
    }
}