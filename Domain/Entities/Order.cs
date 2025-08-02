using System;
using Domain.Enums;

namespace Domain.Entities;

public class Order : Entity
{
    public int CustomerId { get; set; }
    public int ProductId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }

    public override string DisplayInfo()
    {
        return $"CustomerId : {CustomerId} \n ProductId : {ProductId} \n OrderDate : {OrderDate} \n TotalAmount : {TotalAmount} \n Status :  {Status}";
    }
}
