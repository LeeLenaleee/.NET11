using System.ComponentModel.DataAnnotations;

namespace Dotnet11.Entities;

public class Car
{
    [Key]
    public long Id { get; init; }

    [MaxLength(100)]
    public required string Make { get; init; }

    [MaxLength(100)]
    public required string Model { get; init; }

    public decimal Price { get; init; }
}
