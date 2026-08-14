using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payyadevara.Models;

public class Products
{
    [Key]
    public int ProductID { get; set; }

    [Required, StringLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [ForeignKey(nameof(Category))]
    public int CategoryID { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int AvailableQuantity { get; set; }

    [Url, StringLength(500)]
    public string? ProductUrl { get; set; }

    public Categories? Category { get; set; }
    public ICollection<CartItems> CartItems { get; set; } = new List<CartItems>();
    public ICollection<OrderDetails> OrderDetails { get; set; } = new List<OrderDetails>();
}