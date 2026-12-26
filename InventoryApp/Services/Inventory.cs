using InventoryApp.Models;

namespace InventoryApp.Services;

// 倉庫：保管全部商品、用編號找商品、編號不能重複
public class Inventory
{
    private List<Product> _products = new List<Product>();

    // 低庫存通知（第 62 課，Observer）：賣出之後要補貨，就通知所有訂閱的
    public event Action<Product>? LowStock;

    public void Add(Product product)
    {
        if (Find(product.Id) != null)
        {
            throw new ArgumentException($"編號 {product.Id} 已經有了");
        }
        _products.Add(product);
    }

    public Product? Find(string id)
    {
        foreach (Product p in _products)
        {
            if (p.Id == id)
            {
                return p;
            }
        }
        return null;
    }

    public void Restock(string id, int qty)
    {
        Product product = GetProduct(id);
        product.AddStock(qty);
    }

    public void Sell(string id, int qty)
    {
        Product product = GetProduct(id);
        product.RemoveStock(qty);
        if (product.IsLowStock)
        {
            LowStock?.Invoke(product);      
        }
    }

    public void ChangePrice(string id, decimal newPrice)
    {
        Product product = GetProduct(id);
        product.ChangePrice(newPrice);
    }

    public void Remove(string id)
    {
        Product product = GetProduct(id);
        if (product.Stock > 0)
        {
            throw new InvalidOperationException($"{product.Name} 還有 {product.Stock} 個，不能刪除");
        }
        _products.Remove(product);
    }

    public List<Product> GetAll()
    {
        return _products.OrderBy(p => p.Id).ToList();
    }

    // ===== 報表（第 58 課）：只交回資料，不印 =====

    // 要補貨的商品，庫存少的排前面
    public List<Product> GetLowStock()
    {
        return _products
            .Where(p => p.IsLowStock)
            .OrderBy(p => p.Stock)
            .ToList();
    }

    // 全部庫存金額：每個商品 價格 × 庫存，再加起來
    public decimal GetTotalValue()
    {
        return _products.Sum(p => p.Price * p.Stock);
    }

    // 全部商品一共幾個：每個商品的庫存加起來（第 61 課）
    public int GetTotalStock()
    {
        return _products.Sum(p => p.Stock);
    }

    // 缺貨（庫存是 0）的商品，照編號排
    public List<Product> GetOutOfStock()
    {
        return _products
            .Where(p => p.Stock == 0)
            .OrderBy(p => p.Id)
            .ToList();
    }

    // 各分類：有幾項、庫存金額，金額大的排前面
    public List<CategorySummary> GetCategorySummaries()
    {
        return _products
            .GroupBy(p => p.Category)
            .Select(g => new CategorySummary(g.Key, g.Count(), g.Sum(p => p.Price * p.Stock)))
            .OrderByDescending(s => s.TotalValue)
            .ToList();
    }

    public List<Product> GetByCategory(string category)
    {
        return _products
            .Where(p => p.Category == category)
            .OrderBy(p => p.Price)
            .ToList();
    }

    private Product GetProduct(string id)
    {
        Product? product = Find(id);
        if (product == null)
        {
            throw new ArgumentException($"找不到編號 {id}");
        }
        return product;
    }  
}