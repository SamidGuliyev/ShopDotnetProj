namespace WebApi.Infrastructure.Providers.JWT;

public interface ITokenProvider
{
    Tuple<string, DateTime> GenerateJwtToken(User user, int expirationMinutes = 1440);
}

public sealed class TokenProvider(IConfiguration configuration) : ITokenProvider
{
    public Tuple<string, DateTime> GenerateJwtToken(User user, int expirationMinutes = 1440)
    {
        var expiration = DateTime.UtcNow.AddMinutes(expirationMinutes);
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Audience = configuration.GetValue<string>("Jwt:Audience"),
            Issuer = configuration.GetValue<string>("Jwt:Issuer"),
            Expires = expiration,
            Subject = new ClaimsIdentity([
                new Claim(JwtRegisteredClaimNames.Jti, Guid.CreateVersion7().ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, user.Fullname),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("role", user.Role.ToString()),
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("Jwt:SecurityKey")!)),
                SecurityAlgorithms.HmacSha256
            )
        });

        return new Tuple<string, DateTime>(token, expiration);
    }
}