namespace InventoryManagementSystem.ConsoleApp.Models;

public class Category
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public Category( string name )
    {
        if ( string.IsNullOrWhiteSpace( name ) )
        {
            throw new ArgumentException( $"{nameof( name )} cannot be null or whitespace.", nameof( name ) );
        }

        Name = name;
    }
}