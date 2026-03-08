
using Microsoft.CodeAnalysis.Diagnostics;
using WebApi.Application.CQRS.Products.DTOs;

namespace WebApi.Application.CQRS.Products.Features.CreateProduct;

public sealed record CreateProductCommandRequest(AddProductDto dto) : IRequest;


public sealed class CreateProductCommandHandler(AppDbContext db) : IRequestHandler<CreateProductCommandRequest>
{
    public async Task Handle(CreateProductCommandRequest request, CancellationToken cancellationToken)
    {
        var dto = request.dto;

        try
        {
            db.Products.Add(new Product
            {
                Id = Guid.CreateVersion7(),
                Title = dto.title,
                Description = dto.description,
                Price = dto.price,
                ImageUrl = dto.imageUrl,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
            });

            await db.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.ToString());
        }
    }
}
