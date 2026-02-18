namespace Application.DTOs;

public record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    DateTime CreatedAt,
    bool IsActive
);

public record CreateProductRequest(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity
);

public record UpdateProductRequest(
    string Name,
    string Description,
    decimal Price
);

public record UpdateStockRequest(int Quantity);