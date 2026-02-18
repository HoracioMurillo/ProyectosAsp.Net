namespace Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public string CustomerEmail { get; private set; } = string.Empty;
    public DateTime OrderDate { get; private set; }
    public decimal TotalAmount { get; private set; }
    public OrderStatus Status { get; private set; }
    public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();

    private Order() { }

    public Order(string customerName, string customerEmail)
    {
        Id = Guid.NewGuid();
        CustomerName = customerName ?? throw new ArgumentNullException(nameof(customerName));
        CustomerEmail = customerEmail ?? throw new ArgumentNullException(nameof(customerEmail));
        OrderDate = DateTime.UtcNow;
        Status = OrderStatus.Pending;
    }

    public void AddItem(Product product, int quantity, decimal unitPrice)
    {
        if (quantity <= 0) throw new ArgumentException("Quantity must be greater than 0");

        var item = new OrderItem(Id, product.Id, quantity, unitPrice);
        Items.Add(item);
        CalculateTotal();
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be confirmed");

        Status = OrderStatus.Confirmed;
    }

    private void CalculateTotal()
    {
        TotalAmount = Items.Sum(i => i.TotalPrice);
    }
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}