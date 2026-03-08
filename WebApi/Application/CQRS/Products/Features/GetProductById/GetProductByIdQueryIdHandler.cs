using MediatR;
using WebApi.Application.CQRS.Products.DTOs;

namespace WebApi.Application.CQRS.Products.Features.GetProductById;

public sealed record GetProductByIdQueryRequest(Guid Id) : IRequest<GetProductDto>;

public sealed class GetProductByIdQueryIdHandler(AppDbContext db) : IRequestHandler<GetProductByIdQueryRequest, GetProductDto>
{
    public async Task<GetProductDto> Handle(GetProductByIdQueryRequest request, CancellationToken cancellationToken)
    {
        var product = await db.Products.FindAsync([request.Id], cancellationToken);
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product));
        }

        return new GetProductDto(product.Id, product.Title, product.Description, product.Price, product.ImageUrl);
;    }
}
