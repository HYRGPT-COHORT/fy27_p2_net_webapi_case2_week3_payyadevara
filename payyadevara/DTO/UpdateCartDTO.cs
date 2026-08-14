using System.ComponentModel.DataAnnotations;

namespace payyadevara.DTO;

public class UpdateCartDTO
{
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
