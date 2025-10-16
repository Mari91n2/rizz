using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartSupplyGUI.Models;

public class Inventory
{
    private readonly Dictionary<Item, decimal> _stock = new();

    public void AddItem(Item item, decimal quantity)
    {
        if (_stock.ContainsKey(item))
            _stock[item] += quantity;
        else
            _stock[item] = quantity;
    }

    public void ReduceStock(Item item, decimal quantity)
    {
        if (_stock.ContainsKey(item))
            _stock[item] -= quantity;
    }

    public IEnumerable<Item> LowStockItems() => _stock.Where(s => s.Value < 5).Select(s => s.Key);
    public IEnumerable<KeyValuePair<Item, decimal>> GetStock() => _stock;
}