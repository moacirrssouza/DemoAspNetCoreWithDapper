namespace DemoUXCOMEX.Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public int Customer_Id { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public decimal Total { get; set; }
    public string Status { get; set; } = "Novo";
    public IList<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public Customer? Customer { get; set; }
    public OrderItem? OrderItem { get; set; }
}