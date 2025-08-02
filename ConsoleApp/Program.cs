

using Infrastructure.Services;
using Domain.Entities;
ProductService productService = new ProductService();
CustomerService customerService = new CustomerService();
OrderService orderService = new OrderService();

// Добавление продуктов
productService.AddProduct(new Product { Id = 1, Name = "Laptop", Price = 999.99m, Quantity = 10 });
productService.AddProduct(new Product { Id = 2, Name = "Phone", Price = 499.99m, Quantity = 20 });

// Добавление клиентов
customerService.AddCustomer(new Customer { Id = 1, Name = "john doe", Email = "john@example.com", Phone = "1234567890" });
customerService.AddCustomer(new Customer { Id = 2, Name = "jane smith", Email = "jane@example.com", Phone = "0987654321" });

// Создание заказа
orderService.CreateOrder(new Order { Id = 1, CustomerId = 1, ProductId = 1, OrderDate = DateTime.NowTotalAmount = 999.99m, Status = OrderStatus.New });

// Отображение данных
Console.WriteLine("Products:");
foreach (var item in productService.GetProduct())
{
    System.Console.WriteLine(item.Id + item.Name + item.Price + item.Quantity);
}
        
Console.WriteLine("Customers:");
foreach (var item in customerService.GetCustomers())
{
    System.Console.WriteLine(item.Id + " " + item.Name + " " + item.Email + " " + item.Phone);
}

Console.WriteLine("Orders:");
foreach (var item in orderService.GetOrders())
{
    System.Console.WriteLine($"{item.CustomerId} {item.ProductId} {item.OrderDate} {item.TotalAmount} {item.Status}");
}

// Поиск продукта
Console.WriteLine("Enter product name to search:");
string searchName = Console.ReadLine();
var searchResults = productService.SearchByName(searchName);
Console.WriteLine($"Search Results for '{searchName}':");
foreach (var product in searchResults)
{
    Console.WriteLine(product.DisplayInfo());
}

// Обновление продукта
Console.WriteLine("Updating product ID 1...");
productService.UpdateProduct(new Product { Id = 1, Name = "Gaming Laptop", Price = 1299.99m, Quantity = 5 });

// Отображение обновлённого списка продуктов
Console.WriteLine("Updated Products:");
foreach (var item in productService.GetProduct())
{
    System.Console.WriteLine(item.Id + item.Name + item.Price + item.Quantity);
}

// Обновление статуса заказа
Console.WriteLine("Updating status of order ID 1 to 'Completed'.");
orderService.UpdateOrderStatus(1, OrderStatus.Completed);

// Отображение обновлённого списка заказов
Console.WriteLine("Updated Orders:");
foreach (var item in orderService.GetOrders())
{
    System.Console.WriteLine($"{item.CustomerId} {item.ProductId} {item.OrderDate} {item.TotalAmount} {item.Status}");
}

// Удаление клиента
Console.WriteLine("Deleting customer ID 2...");
customerService.DeleteCustomer(2);

// Отображение клиентов после удаления
Console.WriteLine("Customers after deletion:");
foreach (var item in customerService.GetCustomers())
{
    System.Console.WriteLine(item.Id + " " + item.Name + " " + item.Email + " " + item.Phone);
}

// Удаление продукта
Console.WriteLine("Deleting product ID 2...");
productService.DeleteProduct(2);

// Отображение продуктов после удаления
Console.WriteLine("Products after deletion:");
foreach (var item in productService.GetProduct())
{
    System.Console.WriteLine(item.Id + item.Name + item.Price + item.Quantity);
}