using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartSupplyGUI.Models;

public class Order
{
    public Customer Customer { get; }
    public DateTime Time { get; } = DateTime.Now;
    public List<OrderLine> OrderLines { get; } = new();

    public Order(Customer customer)
    {
        Customer = customer;
    }

    public void AddOrderLine(OrderLine line) => OrderLines.Add(line);
    public decimal TotalPrice => OrderLines.Sum(l => l.LineTotal);
}