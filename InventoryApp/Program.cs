using InventoryApp.Models;
using InventoryApp.Services;
using System.Text.Json;

// ===== 開始：從檔案讀商品（第 59 課） =====
ProductStore store = new ProductStore("products.json");
Inventory inventory = new Inventory();

// 訂閱低庫存通知（第 62 課）：Inventory 不印，通知來了由 Program 決定怎麼顯示
inventory.LowStock += p => Console.WriteLine($"⚠ 低庫存通知：{p.Name} 只剩 {p.Stock} 個，要補貨了");

List<Product> loaded = await TryLoadAsync(store);      // 存檔壞掉也不會當掉
if (loaded.Count == 0)
{
    AddSampleProducts(inventory);                     // 第一次執行：放入範例商品
    Console.WriteLine("（放入範例商品）");
}
else
{
    foreach (Product p in loaded)
    {
        inventory.Add(p);                             // 讀回來的商品一個一個放進倉庫
    }
    Console.WriteLine($"（讀取存檔：{loaded.Count} 項商品）");
}

bool isRunning = true;
while (isRunning)
{
    Console.WriteLine();
    Console.WriteLine("===== 庫存管理系統 =====");
    Console.WriteLine("1. 列出全部  2. 賣出  3. 進貨  4. 改價格  5. 刪除商品");
    Console.WriteLine("6. 要補貨清單  7. 分類報表  8. 查分類  9. 新增商品  10. 匯出補貨單  0. 離開");
    string choice = ReadText("請選擇：");

    switch (choice)
    {
        case "1":
            PrintAll(inventory);
            break;
        case "2":
            AskSell(inventory);
            break;
        case "3":
            AskRestock(inventory);
            break;
        case "4":
            AskChangePrice(inventory);
            break;
        case "5":
            AskRemove(inventory);
            break;
        case "6":
            PrintLowStock(inventory);
            break;
        case "7":
            PrintCategoryReport(inventory);
            break;
        case "8":
            AskCategory(inventory);
            break;
        case "9":
            AskAdd(inventory);
            break;
        case "10":
            await ExportLowStockAsync(inventory);
            break;
        case "0":
            await store.SaveAsync(inventory.GetAll());   // 離開前存檔（第 59 課）
            Console.WriteLine("已存檔");
            isRunning = false;
            break;
        default:
            Console.WriteLine("沒有這個選項");
            break;
    }
}
Console.WriteLine("謝謝使用，再見！");

partial class Program
{
    // ===== 範例商品（第一次執行用，第 59 課） =====

    static void AddSampleProducts(Inventory inventory)
    {
        inventory.Add(new Product("P001", "原子筆", "文具", 15m, 40, 10));
        inventory.Add(new Product("P002", "筆記本", "文具", 45m, 8, 10));
        inventory.Add(new Product("P003", "礦泉水", "飲料", 20m, 24, 12));
        inventory.Add(new Product("P004", "橡皮擦", "文具", 10m, 3, 5));
    }

    // ===== 讀輸入的小幫手 =====

    static string ReadText(string prompt)
    {
        Console.Write(prompt);
        string text = Console.ReadLine() ?? "";
        text = text.Trim();
        return text;
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            string text = ReadText(prompt);
            if (int.TryParse(text, out int number))
            {
                return number;
            }
            Console.WriteLine("請輸入整數");
        }
    }

    static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            string text = ReadText(prompt);
            if (decimal.TryParse(text, out decimal number))
            {
                return number;
            }
            Console.WriteLine("請輸入數字");
        }
    }

    // ===== Ask：問使用者，問完交給 Try =====

    static void AskSell(Inventory inventory)
    {
        string id = ReadText("商品編號：").ToUpper();
        int qty = ReadInt("賣出數量：");
        TrySell(inventory, id, qty);
    }

    static void AskRestock(Inventory inventory)
    {
        string id = ReadText("商品編號：").ToUpper();
        int qty = ReadInt("進貨數量：");
        TryRestock(inventory, id, qty);
    }

    static void AskChangePrice(Inventory inventory)
    {
        string id = ReadText("商品編號：").ToUpper();
        decimal newPrice = ReadDecimal("新價格：");
        TryChangePrice(inventory, id, newPrice);
    }

    static void AskRemove(Inventory inventory)
    {
        string id = ReadText("商品編號：").ToUpper();
        TryRemove(inventory, id);
    }

    static void AskCategory(Inventory inventory)
    {
        string category = ReadText("分類：");
        Console.WriteLine($"===== {category} =====");
        List<Product> list = inventory.GetByCategory(category);
        if (list.Count == 0)
        {
            Console.WriteLine($"沒有「{category}」這個分類的商品");
        }
        else
        {
            foreach (Product p in list)
            {
                Console.WriteLine(p);
            }
            Console.WriteLine($"共 {list.Count} 項");
        }
    }

    static void AskAdd(Inventory inventory)
    {
        string id = ReadText("編號：").ToUpper();
        string name = ReadText("名稱：");
        string category = ReadText("分類：");
        decimal price = ReadDecimal("價格：");
        int stock = ReadInt("庫存：");
        int safetyStock = ReadInt("安全庫存：");
        try
        {
            Product product = new Product(id, name, category, price, stock, safetyStock);
            inventory.Add(product);
            Console.WriteLine($"新增 {id}：成功");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"新增 {id}：失敗，{ex.Message}");
        }
    }

    // ===== 印出 =====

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

    static void PrintLowStock(Inventory inventory)
    {
        Console.WriteLine("===== 要補貨清單 =====");
        List<Product> lowList = inventory.GetLowStock();
        if (lowList.Count == 0)
        {
            Console.WriteLine("沒有要補貨的商品");
        }
        else
        {
            foreach (Product p in lowList)
            {
                Console.WriteLine($"{p.Id} {p.Name}：庫存 {p.Stock}，安全庫存 {p.SafetyStock}");
            }
        }
    }

    static void PrintCategoryReport(Inventory inventory)
    {
        Console.WriteLine("===== 分類報表 =====");
        List<CategorySummary> summaries = inventory.GetCategorySummaries();
        foreach (CategorySummary s in summaries)
        {
            Console.WriteLine($"{s.Category}：{s.Count} 項，庫存金額 {s.TotalValue:N0} 元");
        }
        Console.WriteLine($"全部庫存金額 {inventory.GetTotalValue():N0} 元");
    }

    // ===== Try：叫 inventory，catch 決定怎麼顯示 =====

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

    static async Task<List<Product>> TryLoadAsync(ProductStore store) 
    {
        try
        {
            return await store.LoadAsync();
        }
        catch (JsonException)
        {
            Console.WriteLine("（存檔格式壞掉了，讀不出來）");
            return new List<Product>();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"（存檔資料不對：{ex.Message}）");
            return new List<Product>();
        }
    }

    static async Task ExportLowStockAsync(Inventory inventory) 
    {
        List<Product> lowList = inventory.GetLowStock();
        if (lowList.Count == 0)
        {
            Console.WriteLine("沒有要補貨的商品，不用匯出");
        }
        else
        {
            ProductStore restockStore = new ProductStore("restock.json");
            await restockStore.SaveAsync(lowList);
            Console.WriteLine($"已匯出 {lowList.Count} 項到 restock.json");
        }
    }
}