using System;

namespace Domain.Entities;

public class Product : Entity
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public override string DisplayInfo()
    {
        return $"Name : {Name} \n Price : {Price} \n Quantity : {Quantity}";
    }
    
}
