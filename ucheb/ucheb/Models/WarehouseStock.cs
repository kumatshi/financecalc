public class WarehouseStock
{
    public int WarehouseStockId { get; set; }
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }
    public int Quantity { get; set; }

    // Связи с другими таблицами
    public Product Product { get; set; }
}
