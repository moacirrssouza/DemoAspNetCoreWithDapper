using DemoUXCOMEX.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace DemoUXCOMEX.WebUX.Models;

public class OrderCreateViewModel : Order
{
    [Required]
    public int CustomerId { get; set; }
    public  Customer? Customer { get; set; }
    public List<Customer> Customers { get; set; } = new();
    public List<Product> Products { get; set; } = new();
    public List<OrderItemInputModel> Items { get; set; } = new();
}