namespace WebApi.Domain.Models;

public sealed class User : Entity<Guid>, IAuditable, ISoftDeletable
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Fullname => $"{FirstName} {LastName}";
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; init; }
    public DateTime? LastModified { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public List<Cart> Cart { get; set; } = [];
}

public enum UserRole : byte
{
    None = 0,
    Seller = 1,
    Admin = 10,
    SuperAdmin = 100
}