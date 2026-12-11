using InventoryApp.Models;
using InventoryApp.Services;

// 第 57 課：先用固定的資料試跑（第 58 課會改成選單）
Inventory inventory = new Inventory();
inventory.Add(new Product("P001", "原子筆", "文具", 15m, 40, 10));
inventory.Add(new Product("P002", "筆記本", "文具", 45m, 8, 10));
inventory.Add(new Product("P003", "礦泉水", "飲料", 20m, 24, 12));

PrintAll(inventory);

Console.WriteLine();
Console.WriteLine("===== 賣出 =====");
TrySell(inventory, "P001", 5);     // 成功
TrySell(inventory, "P002", 20);    // 庫存不夠
TrySell(inventory, "P009", 1);     // 沒有這個編號

Console.WriteLine();
Console.WriteLine("===== 進貨 =====");
TryRestock(inventory, "P002", 12); // 成功
TryRestock(inventory, "P003", 0);  // 數量不對

Console.WriteLine();
PrintAll(inventory);

Console.WriteLine();
Console.WriteLine("===== 改價格 =====");
TryChangePrice(inventory, "P001", 18m);  // 成功
TryChangePrice(inventory, "P001", 0m);   // 價格不對
TryChangePrice(inventory, "P009", 50m);  // 沒有這個編號

Console.WriteLine();
PrintAll(inventory);

Console.WriteLine();
Console.WriteLine("===== 刪除商品 =====");
TryRemove(inventory, "P003");      // 還有庫存 → 不能刪
TrySell(inventory, "P003", 24);    // 賣光
TryRemove(inventory, "P003");      // 成功
TryRemove(inventory, "P003");      // 已經刪掉了 → 找不到

Console.WriteLine();
PrintAll(inventory);

partial class Program
{
    // 印出全部商品，低於安全庫存的後面加（要補貨）
    static void PrintAll(Inventory inventory)
    {
        Console.WriteLine("===== 全部商品 =====");
        List<Product> all = inventory.GetAll();
        foreach (Product p in all)
        {
            if (p.IsLowStock)
            {
                Console.WriteLine($"{p}（要補貨）");
            }
            else
            {
                Console.WriteLine(p);
            }
        }
        Console.WriteLine($"共 {all.Count} 項");
    }

    // 賣出：成功或失敗都印一行
    static void TrySell(Inventory inventory, string id, int qty)
    {
        try
        {
            inventory.Sell(id, qty);
            Console.WriteLine($"賣出 {id} {qty} 個：成功");
        }
        catch (OutOfStockException ex)
        {
            Console.WriteLine($"賣出 {id} {qty} 個：庫存不夠，{ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"賣出 {id} {qty} 個：失敗，{ex.Message}");
        }
    }

    // 進貨：成功或失敗都印一行
    static void TryRestock(Inventory inventory, string id, int qty)
    {
        try
        {
            inventory.Restock(id, qty);
            Console.WriteLine($"進貨 {id} {qty} 個：成功");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"進貨 {id} {qty} 個：失敗，{ex.Message}");
        }
    }

    static void TryChangePrice(Inventory inventory, string id, decimal newPrice) 
    {
        try
        {
            inventory.ChangePrice(id, newPrice);
            Console.WriteLine($"改價 {id} 改成 {newPrice:N0} 元：成功");
        }
        catch (ArgumentException ex) 
        {
            Console.WriteLine($"改價 {id} 改成 {newPrice:N0} 元：失敗，{ex.Message}");
        }
    }

    static void TryRemove(Inventory inventory, string id) 
    {
        try
        {
            inventory.Remove(id);
            Console.WriteLine($"刪除 {id}：成功");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"刪除 {id}：失敗，{ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"刪除 {id}：失敗，{ex.Message}");
        }
    }
}