namespace WebApi.Persistence.Data.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.ToTable("users");
        entity.Property(u => u.FirstName).HasColumnName("first_name");
        entity.Property(u => u.LastName).HasColumnName("last_name");
        entity.Property(u => u.Email).HasColumnName("email");
        entity.Property(u => u.PasswordHash).HasColumnName("password_hash");
        entity.Property(u => u.Role).HasColumnName("role");
        entity.Property(u => u.CreatedAt).HasColumnName("created_at");
        entity.Property(u => u.LastModified).HasColumnName("last_modified");
        entity.Property(u => u.IsDeleted).HasColumnName("is_deleted");
        entity.Property(u => u.DeletedAt).HasColumnName("deleted_at");

        //entity.HasData(new User
        //{
        //    Id = Guid.Parse("B18634DD-A376-445F-BE7D-248220BA4D89"),
        //    FirstName = "Admin",
        //    LastName = "Admin",
        //    Email = "admin@gmail.com",
        //    PasswordHash = "$2a$12$sBD4Len5sihd3pRBAJyjRufJ7HUPdKF85l.HBSaM5mDpGAwXphYLG",
        //    Role = UserRole.SuperAdmin,
        //    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        //    LastModified = null,
        //    IsDeleted = false,
        //    DeletedAt = null
        //});
    }
}