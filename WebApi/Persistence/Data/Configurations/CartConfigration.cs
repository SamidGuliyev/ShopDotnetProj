
namespace WebApi.Persistence.Data.Configurations;

public sealed class CartConfigration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("carts");
        builder.HasKey(c => c.Id);
        builder.HasOne(c => c.User)
            .WithMany(u => u.Cart)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        
    }
}
