using System.ComponentModel.DataAnnotations;

namespace DemoUXCOMEX.WebUX.Models;

public class OrderItemInputModel
{
    [Required]
    public int ProductId { get; set; }
    [Range(1, 10000)]
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; } 
}