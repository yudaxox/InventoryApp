using InventoryApp.Models;

namespace InventoryApp.Services;

// 倉庫：保管全部商品、用編號找商品、編號不能重複
public class Inventory
{
    private List<Product> _products = new List<Product>();

    // 新增商品：編號重複就丟出例外
    public void Add(Product product)
    {
        if (Find(product.Id) != null)
        {
            throw new ArgumentException($"編號 {product.Id} 已經有了");
        }
        _products.Add(product);
    }

    // 用編號找商品：找不到交回 null（第 39 課）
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

    // 進貨
    public void Restock(string id, int qty)
    {
        Product product = GetProduct(id);
        product.AddStock(qty);
    }

    // 賣出
    public void Sell(string id, int qty)
    {
        Product product = GetProduct(id);
        product.RemoveStock(qty);
    }

    // 全部商品（照編號排好，交回一份新的 List）
    public List<Product> GetAll()
    {
        return _products.OrderBy(p => p.Id).ToList();
    }

    // 找商品，找不到就丟出例外（只給自己的方法用，所以 private）
    private Product GetProduct(string id)
    {
        Product? product = Find(id);
        if (product == null)
        {
            throw new ArgumentException($"找不到編號 {id}");
        }
        return product;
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
}