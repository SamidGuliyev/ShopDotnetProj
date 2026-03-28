namespace WebApi.Domain.Models.Common;

public sealed class CartItem : Entity<Guid>, IAuditable
{
    public Guid CartId { get; init; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; init; }
    public DateTime? LastModified { get ; set; }
    public Cart Cart { get; set; } = default!;
}
