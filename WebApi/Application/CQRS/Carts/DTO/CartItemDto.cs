namespace WebApi.Application.CQRS.Carts.DTO;

public record AddCartItemDto(Guid ProductId, int Quantity);
public record CartItemDto(Guid Id, Guid ProductId, int Quantity);