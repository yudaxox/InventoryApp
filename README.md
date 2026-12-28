# InventoryApp 庫存管理系統

C# 主控台程式（.NET 10），幫小店管理商品庫存：賣出、進貨、看報表，資料存成 JSON，關掉再開還在。

## 功能
- 列出全部商品，庫存低於安全庫存的會標示「要補貨」
- 賣出、進貨、改價格、刪除商品、新增商品（輸入不對會顯示原因，程式不會當掉）
- 要補貨清單（庫存少的排前面）、匯出補貨單（restock.json）
- 分類報表（各分類有幾項、庫存金額）、查分類（便宜的排前面）
- 關掉再開資料還在（存成 products.json），存檔壞掉也能開

## 用到的技術
- 物件導向：類別、封裝（private set）、自訂例外
- LINQ：Where、OrderBy、Sum、GroupBy、FirstOrDefault
- 事件（event）：低庫存通知（Observer 模式）
- JSON 序列化（System.Text.Json）、async / await
- xUnit 單元測試（22 個）
- Git / GitHub

## 專案結構
```
InventoryApp/
├─ Models/      Product、OutOfStockException、CategorySummary（資料和規則）
├─ Services/    Inventory（管商品、報表）、ProductStore（存檔讀檔）
└─ Program.cs   選單、問使用者、印出結果
InventoryApp.Tests/   xUnit 單元測試
```

## 怎麼執行
1. 用 Visual Studio 打開 `InventoryApp.slnx`
2. 按 F5 執行
3. 跑測試：測試 → 測試總管 → 執行所有測試（或終端機打 `dotnet test`）

## 作者
Yuda（C# 自學中）
