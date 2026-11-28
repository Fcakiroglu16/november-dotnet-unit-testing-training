namespace M04.TestDoubles.Ports;

public interface IInventory
{
    int AvailableQuantity(string productCode);

    void Reserve(string productCode, int quantity);
}
