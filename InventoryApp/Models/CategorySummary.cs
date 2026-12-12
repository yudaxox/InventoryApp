namespace InventoryApp.Models;

// 分類報表的一列：分類、有幾項商品、庫存金額（第 27 課的 record）
public record CategorySummary(string Category, int Count, decimal TotalValue);