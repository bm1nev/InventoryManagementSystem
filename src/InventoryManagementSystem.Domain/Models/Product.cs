namespace InventoryManagementSystem.Domain.Models;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public int Quantity { get; private set; }
    public Category Category { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    public Product(string name, decimal price, int quantity, Category category )
    {
        if (string.IsNullOrWhiteSpace(name) )
            throw new ArgumentException($"{nameof(name)} cannot be null or whitespace.", nameof(name) );
        if ( price <= 0 )
            throw new ArgumentException($"{nameof(price)} cannot be zero or negative.", nameof(price) );
        if ( quantity < 0 )
            throw new ArgumentException($"{nameof(quantity)} cannot be zero or negative.", nameof(quantity) );
        if ( category == null )
            throw new ArgumentException($"{nameof(category)} cannot be null.", nameof(category) );
        
        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        Quantity = quantity;
        Category = category;
        CreatedAt = DateTime.UtcNow;
    }
    
    public void IncreaseStock( int amount)
    {
      if ( amount <= 0 )
          throw new ArgumentException($"{nameof(amount)} cannot be zero or negative.", nameof(amount));

      Quantity += amount;
            
    }
    
    public void DecreaseStock( int amount)
    {
      if ( amount <= 0 )
          throw new ArgumentException($"{nameof(amount)} cannot be zero or negative.", nameof(amount));
      if ( amount > Quantity )
          throw new ArgumentException($"{nameof(amount)}  insufficient stock available", nameof(amount));
      
      Quantity -= amount;
    }
}