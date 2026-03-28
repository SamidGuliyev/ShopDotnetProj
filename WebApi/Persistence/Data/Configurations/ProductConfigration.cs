
using WebApi.Domain.Models.Common;

namespace WebApi.Persistence.Data.Configurations;

public sealed class ProductConfigration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Title).HasColumnName("title");
        builder.Property(p => p.Description).HasColumnName("description");
        builder.Property(p => p.Price).HasColumnName("price");
        builder.Property(p => p.ImageUrl).HasColumnName("image_url");
        builder.Property(p => p.CreatedAt).HasColumnName("created_at");
        builder.Property(p => p.LastModified).HasColumnName("last_modified");
        builder.Property(p => p.IsDeleted).HasColumnName("is_deleted");
        builder.Property(p => p.DeletedAt).HasColumnName("deleted_at");
        builder.HasKey(p => p.Id);
    }
}
