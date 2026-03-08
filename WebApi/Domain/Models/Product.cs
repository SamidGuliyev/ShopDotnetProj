namespace WebApi.Domain.Models;

public sealed class Product : Entity<Guid>, IAuditable, ISoftDeletable
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public DateTime CreatedAt { get; init; }
    public DateTime? LastModified { get; set; }
}
