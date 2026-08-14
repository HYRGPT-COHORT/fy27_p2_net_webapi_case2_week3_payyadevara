using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payyadevara.Models;

public class CartItems
{
    [Key]
    public int CartItemID { get; set; }

    [ForeignKey(nameof(User))]
    public int UserID { get; set; }

    [ForeignKey(nameof(Product))]
    public int ProductID { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    public Users? User { get; set; }
    public Products? Product { get; set; }
}
