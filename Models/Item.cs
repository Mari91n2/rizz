using System;

namespace SmartSupplyGUI.Models;

public abstract class Item
{
    public string Name { get; }
    public decimal PricePerUnit { get; }

    protected Item(string name, decimal pricePerUnit)
    {
        Name = name;
        PricePerUnit = pricePerUnit;
    }
}

public class BulkItem : Item
{
    public string MeasurementUnit { get; }

    public BulkItem(string name, decimal pricePerUnit, string unit)
        : base(name, pricePerUnit)
    {
        MeasurementUnit = unit;
    }
}

public class UnitItem : Item
{
    public double Weight { get; }

    public UnitItem(string name, decimal pricePerUnit, double weight)
        : base(name, pricePerUnit)
    {
        Weight = weight;
    }
}