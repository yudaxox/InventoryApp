namespace InventoryApp.Models;

// 自訂例外（第 38 課）：庫存不夠
public class OutOfStockException : Exception
{
    public OutOfStockException(string message) : base(message)
    {
    }
}