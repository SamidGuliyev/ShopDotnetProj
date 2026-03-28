namespace WebApi.Application.CQRS.Carts.Features.AddCartItem;

public sealed class AddCartItemEndpoint : ICarterModule
{
    public record AddCartItemRequest(List<AddCartItemDto> Data);

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("api/carts/{userId}", Handler);
    }

    private static async Task<IResult> Handler(Guid userId, AddCartItemRequest request, ISender sender)
    {
        var data = await sender.Send(new AddCartItemCommandRequest(userId, request.Data));
        return Results.Created();
    }
}