using System;
using Domain.Entities;

namespace Infrastructure.Services;

public class OrderService
{
    List<Order> orders = [];
    void CreateOrder(Order order)
    {
        orders.Add(order);
    }
    public List<Order> GetOrders()
    {
        return orders;
    }
    public void UpdateOrderStatus(Order order)
    {
        var a = orders.FirstOrDefault(a => a.Id == order.Id);
        a.CustomerId = order.CustomerId;
        a.ProductId = order.ProductId;
        a.OrderDate = order.OrderDate;
        a.TotalAmount = order.TotalAmount;
        a.Status = order.Status;
    }
    public void DeleteOrder(int OrderId)
    {
        var a = orders.FirstOrDefault(a => a.Id == OrderId);
        orders.Remove(a);
    }
    public List<Order> SearchByName(int customerId)
    {
       return  orders.Where(x => x.CustomerId == customerId).ToList();
       
    }
}
