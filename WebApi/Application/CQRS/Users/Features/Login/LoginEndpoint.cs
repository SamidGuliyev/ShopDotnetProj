namespace WebApi.Application.CQRS.Users.Features.Login;

public sealed class LoginEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("api/login", Handler);
    }

    private static async Task<IResult> Handler(LoginDto dto, ISender sender)
    {
        var response = await sender.Send(new LoginCommandRequest(dto));
        return Results.Ok(response);
    }
}