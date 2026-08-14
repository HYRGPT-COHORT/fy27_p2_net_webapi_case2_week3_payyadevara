using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payyadevara.Models;

public class OrderDetails
{
    [Key]
    public int OrderDetailID { get; set; }

    [ForeignKey(nameof(Order))]
    public int OrderID { get; set; }

    [ForeignKey(nameof(Product))]
    public int ProductID { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public Orders? Order { get; set; }
    public Products? Product { get; set; }
}