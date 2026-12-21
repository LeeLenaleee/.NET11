using System.ComponentModel.DataAnnotations;

namespace Dotnet11.Entities;

public record User
{
    [Key]
    public long Id { get; init; }

    [MaxLength(200)]
    public required string UserName { get; init; }
}
