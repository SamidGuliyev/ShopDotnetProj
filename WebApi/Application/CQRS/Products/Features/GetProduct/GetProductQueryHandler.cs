using WebApi.Application.CQRS.Products.DTOs;

namespace WebApi.Application.CQRS.Products.Features.GetProduct;

public sealed record GetProductQueryRequest() : IRequest<IEnumerable<GetProductDto>>;



public sealed class GetProductQueryHandler(AppDbContext db) : IRequestHandler<GetProductQueryRequest, IEnumerable<GetProductDto>>
{
    public async Task<IEnumerable<GetProductDto>> Handle(GetProductQueryRequest request, CancellationToken cancellationToken)
    {
        var productList = db.Products.Where(p => p.IsDeleted == false).Select(p => new GetProductDto(
            p.Id,
            p.Title,
            p.Description,
            p.Price,
            p.ImageUrl
            )).AsEnumerable();

        return productList;
    }
}
