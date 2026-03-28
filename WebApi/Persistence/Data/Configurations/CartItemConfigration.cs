
namespace WebApi.Persistence.Data.Configurations;

public sealed class CartItemConfigration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("cart_items");
        builder.HasKey(ci => ci.Id);
        builder.Property(ci => ci.CartId).HasColumnName("cart_id").IsRequired();
        builder.Property(ci => ci.ProductId).HasColumnName("product_id").IsRequired();
        builder.Property(ci => ci.Quantity).HasColumnName("quantity").IsRequired();
        builder.Property(ci => ci.CreatedAt).HasColumnName("created_at");
        builder.Property(ci => ci.LastModified).HasColumnName("last_modified");
        builder.HasOne(ci => ci.Cart)
            .WithMany(c => c.CartItems)
            .HasForeignKey(ci => ci.CartId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
