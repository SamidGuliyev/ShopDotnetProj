
namespace WebApi.Application.CQRS.Users.Features.Register;

public sealed class RegisterEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("api/register", Handler);
    }

    public static async Task<IResult> Handler(RegisterDto dto, ISender sender)
    {
        await sender.Send(new RegisterCommandRequest(dto));
        return Results.Created();
    }
}
