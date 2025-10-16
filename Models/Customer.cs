using System.Collections.Generic;

namespace SmartSupplyGUI.Models;

public class Customer
{
    public string Name { get; }
    public List<Order> Orders { get; } = new();

    public Customer(string name)
    {
        Name = name;
    }

    public void CreateOrder(Order order) => Orders.Add(order);
}