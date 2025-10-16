using System.Collections.Generic;
using System.Linq;

namespace SmartSupplyGUI.Models;

public class OrderBook
{
    private readonly List<Order> _queuedOrders = new();
    private readonly List<Order> _processedOrders = new();

    public void QueueOrder(Order order) => _queuedOrders.Add(order);

    public void ProcessNextOrder(Inventory inventory)
    {
        if (!_queuedOrders.Any()) return;

        var order = _queuedOrders.First();
        _queuedOrders.RemoveAt(0);
        _processedOrders.Add(order);

        foreach (var line in order.OrderLines)
            inventory.ReduceStock(line.Item, line.Quantity);
    }

    public IEnumerable<Order> GetQueued() => _queuedOrders;
    public IEnumerable<Order> GetProcessed() => _processedOrders;
    public decimal TotalRevenue() => _processedOrders.Sum(o => o.TotalPrice);
}