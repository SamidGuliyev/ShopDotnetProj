namespace WebApi.Domain.Models.Common;

public sealed class Cart : Entity<Guid>
{
        public Guid UserId { get; set; }
        public User User { get; set; } = default!;
        public List<CartItem> CartItems { get; set; } = [];
}
