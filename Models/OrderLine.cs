namespace SmartSupplyGUI.Models;

public class OrderLine
{
    public Item Item { get; }
    public decimal Quantity { get; }

    public OrderLine(Item item, decimal quantity)
    {
        Item = item;
        Quantity = quantity;
    }

    public decimal LineTotal => Item.PricePerUnit * Quantity;
}