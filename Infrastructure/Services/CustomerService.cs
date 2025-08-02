using System;
using Domain.Entities;

namespace Infrastructure.Services;

public class CustomerService
{
    List<Customer> customers = new List<Customer>();
    public void AddCustomer(Customer customer)
    {
        customers.Add(customer);
    }
    public List<Customer> GetCustomers()
    {
        return customers;
    }
    public void UpdateCustomer(Customer customer)
    {
        var a = customers.FirstOrDefault(p => p.Id == customer.Id);
        a.Name = customer.Name;
        a.Email = customer.Email;
        a.Phone = customer.Phone;
    }
    public void DeleteCustomer(int customerId)
    {
        var a = customers.FirstOrDefault(p => p.Id == customerId);
        customers.Remove(a);
    }
    public List<Customer> SearchByName(string name)
    {
       return  customers.Where(x => x.Name == name).ToList();
       
    }
}
