using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace payyadevara.Models;

public class Orders
{
    [Key]
    public int OrderID { get; set; }

    [ForeignKey(nameof(User))]
    public int UserID { get; set; }

    public DateTime OrderDate { get; set; }

    [Required, StringLength(30)]
    public string PaymentMethod { get; set; } = string.Empty;

    public Users? User { get; set; }
    public ICollection<OrderDetails> OrderDetails { get; set; } = new List<OrderDetails>();
}