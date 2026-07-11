using InventoryManagementSystem.Domain.Models;

var category = new Category("Electronics");

Console.WriteLine("Inventory Management System");
Console.WriteLine($"Created category '{category.Name}' (Id: {category.Id}) at {category.CreatedAt:O}");
