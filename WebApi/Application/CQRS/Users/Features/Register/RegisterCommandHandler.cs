
namespace WebApi.Application.CQRS.Users.Features.Register;

public sealed record RegisterCommandRequest(RegisterDto dto) : IRequest;


public sealed class RegisterCommandHandler(AppDbContext db) : IRequestHandler<RegisterCommandRequest>
{
    public async Task Handle(RegisterCommandRequest request, CancellationToken cancellationToken)
    {
        RegisterDto dto = request.dto;
        var isUser = await db.Users.Where(u => u.Email == dto.Email).AnyAsync();
        if (isUser) throw new Exception("This email is already exist");

        if(dto.Password == dto.RePassword)
        {
            try
            {
                db.Users.Add(new User
                {
                    Id = Guid.CreateVersion7(),
                    Email = dto.Email,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false,
                    Role = dto.Role
                });

                await db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.ToString());
            }
        }
        throw new NotImplementedException();
    }
}
