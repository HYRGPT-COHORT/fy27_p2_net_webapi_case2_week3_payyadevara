using System.ComponentModel.DataAnnotations;

namespace payyadevara.DTO;

public class AddToCartDTO
{
    [Range(1, int.MaxValue)]
    public int ProductID { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
