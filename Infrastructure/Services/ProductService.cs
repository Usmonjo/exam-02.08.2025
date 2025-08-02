using System;
using Domain.Entities;

namespace Infrastructure.Services;

public class ProductService
{
    public List<Product> products = new List<Product>();

    public void AddProduct(Product product)
    {
        products.Add(product);
    }
    public List<Product> GetProduct()
    {
        return products;
    }
    public void UpdateProduct(Product product)
    {
          var a = products.FirstOrDefault(p => p.Id == product.Id);
        a.Name = product.Name;
        a.Price = product.Price;
        a.Quantity = product.Quantity;
    }
    public void DeleteProduct(int productId)
    {
      var a = products.FirstOrDefault(p => p.Id == productId);
        products.Remove(a);
    }
    public List<Product> SearchByName(string name)
    {
       return  products.Where(x => x.Name == name).ToList();
       
    }
}
