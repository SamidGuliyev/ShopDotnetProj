
namespace WebApi.Application.CQRS.Users.Features.Register;

public sealed record RegisterCommandRequest(RegisterDto dto) : IRequest;


public sealed class RegisterCommandHandler(AppDbContext db) : IRequestHandler<RegisterCommandRequest>
{
    public async Task Handle(RegisterCommandRequest request, CancellationToken cancellationToken)
    {
        var dto = request.dto;
        var isUser = await db.Users.Where(u => u.Email == dto.Email).AnyAsync(cancellationToken);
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
                    PasswordHash = BCrypt.Net.BCrypt.EnhancedHashPassword(dto.Password),
                    CreatedAt = DateTime.UtcNow,
                    IsDeleted = false,
                    Role = UserRole.SuperAdmin
                });

                await db.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.ToString());
            }
        }
        else
        {
            throw new NotImplementedException();
        }
    }
}
