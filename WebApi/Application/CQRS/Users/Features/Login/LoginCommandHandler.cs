namespace WebApi.Application.CQRS.Users.Features.Login;

public sealed record LoginCommandRequest(LoginDto Dto) : IRequest<LoginCommandResponse>;
public sealed record LoginCommandResponse(string Token, string Expiration);

public sealed class LoginCommandHandler(AppDbContext context, ITokenProvider tokenProvider) :
    IRequestHandler<LoginCommandRequest, LoginCommandResponse>
{
    public async Task<LoginCommandResponse> Handle(LoginCommandRequest request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var user = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == dto.Email, cancellationToken);

        if (user is null || !BCrypt.Net.BCrypt.EnhancedVerify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");


        var (token, expiration) = tokenProvider.GenerateJwtToken(user);

        return new LoginCommandResponse(token, expiration.ToString("o"));
    }
}
