namespace WebApi.Application.CQRS.Products.DTOs;

public sealed record class AddProductDto(string title, string? description, decimal? price, string? imageUrl);

public sealed record class GetProductDto(Guid id, string title, string? description, decimal? price, string? imageUrl);

