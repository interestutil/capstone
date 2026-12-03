namespace SmartWarehouse.Domain.Entities;

public sealed class ShelfLed
{
    public int Id { get; set; }
    public int ShelfId { get; set; }
    public Shelf Shelf { get; set; } = null!;
    public string DeviceId { get; set; } = "";
    public int WorkerSlot { get; set; }
    public int LedIndex { get; set; }
}
