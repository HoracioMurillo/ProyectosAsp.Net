using Application.DTOs;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using MediatR;

namespace Application.Commands.Orders;

public record CreateOrderCommand(CreateOrderRequest Request) : IRequest<OrderDto>;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new Order(request.Request.CustomerName, request.Request.CustomerEmail);

        foreach (var item in request.Request.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId, cancellationToken)
                ?? throw new NotFoundException($"Product {item.ProductId} not found");

            if (!product.IsActive)
                throw new InvalidOperationException($"Product {product.Name} is not active");

            if (product.StockQuantity < item.Quantity)
                throw new InvalidOperationException($"Insufficient stock for {product.Name}");

            order.AddItem(product, item.Quantity, product.Price);
            product.UpdateStock(-item.Quantity);

            await _unitOfWork.Products.UpdateAsync(product, cancellationToken);
        }

        await _unitOfWork.Orders.AddAsync(order, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(order);
    }

    private static OrderDto MapToDto(Order order) => new(
        order.Id,
        order.CustomerName,
        order.CustomerEmail,
        order.OrderDate,
        order.TotalAmount,
        order.Status.ToString(),
        order.Items.Select(i => new OrderItemDto(
            i.ProductId,
            "Product Name", // Se puede optimizar con join
            i.Quantity,
            i.UnitPrice,
            i.TotalPrice
        ))
    );
}