
using WebApi.Application.CQRS.Products.DTOs;

namespace WebApi.Application.CQRS.Products.Features.CreateProduct;

public sealed class CreateProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("api/product", Handler);
    }

    public static async Task<IResult> Handler(AddProductDto dto, ISender sender)
    {
        await sender.Send(new CreateProductCommandRequest(dto));
        return Results.Created();
    }
}
