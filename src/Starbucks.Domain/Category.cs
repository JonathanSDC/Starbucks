namespace Starbucks.Domain;

public class Category
{
    public decimal Id { get; set; }
    public required string Name { get; set; }

    public string? Description { get; set; }
}
