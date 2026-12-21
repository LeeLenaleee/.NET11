using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dotnet11.Entities;

public class Order
{
    [Key]
    public long Id { get; init; }
    
    public required decimal Amount { get; init; }

    [ForeignKey(nameof(User))]
    public long UserId { get; init; }
    
    public User? User { get; init; }
}
