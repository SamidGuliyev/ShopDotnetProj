namespace WebApi.Application.CQRS.Carts.Features.AddCartItem;

public sealed record AddCartItemCommandRequest(Guid UserId, List<AddCartItemDto> Data) : IRequest<AddCartItemCommandResponse>;
public sealed record AddCartItemCommandResponse(IEnumerable<CartItemDto> Items);

public sealed class AddCartItemCommandHandler(AppDbContext db)
    : IRequestHandler<AddCartItemCommandRequest, AddCartItemCommandResponse>
{
    public async Task<AddCartItemCommandResponse> Handle(AddCartItemCommandRequest request, CancellationToken cancellationToken)
    {
        var cart = await db.Carts
            .Include(c => c.CartItems)
            .Where(c => c.UserId == request.UserId)
            .FirstOrDefaultAsync(cancellationToken);

        try
        {
            if (cart is null)
            {
                cart = new Cart { Id = Guid.CreateVersion7(), UserId = request.UserId };

                foreach (var cartItem in request.Data)
                {
                    cart.CartItems.Add(new CartItem
                    {
                        Id = Guid.CreateVersion7(),
                        CartId = cart.Id,
                        ProductId = cartItem.ProductId,
                        Quantity = cartItem.Quantity,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
            else
            {
                var items = cart.CartItems.ToDictionary(ci => ci.ProductId);

                foreach (var requestItem in request.Data)
                {
                    if (items.TryGetValue(requestItem.ProductId, out var item))
                    {
                        item.Quantity += requestItem.Quantity;
                    }
                    else
                    {
                        cart.CartItems.Add(new CartItem
                        {
                            Id = Guid.CreateVersion7(),
                            CartId = cart.Id,
                            ProductId = requestItem.ProductId,
                            Quantity = requestItem.Quantity,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }
            }

            await db.SaveChangesAsync(cancellationToken);
            return new AddCartItemCommandResponse(cart.CartItems.Select(ci => new CartItemDto(
                ci.Id,
                ci.ProductId,
                ci.Quantity
            )));
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        
        //var dto = request.dto;

        //try
        //{
        //    db.Products.Add(new Product
        //    {
        //        Id = Guid.CreateVersion7(),
        //        Title = dto.title,
        //        Description = dto.description,
        //        Price = dto.price,
        //        ImageUrl = dto.imageUrl,
        //        IsDeleted = false,
        //        CreatedAt = DateTime.UtcNow,
        //    });

        //    await db.SaveChangesAsync(cancellationToken);
        //}
        //catch (Exception ex)
        //{
        //    throw new InvalidOperationException(ex.ToString());
        //}
    }
}