using System.ComponentModel.DataAnnotations;

namespace payyadevara.DTO;

public class CheckoutDTO
{
    [Required]
    [RegularExpression("^(Credit Card|Cash on Delivery)$",
        ErrorMessage = "PaymentMethod must be Credit Card or Cash on Delivery.")]
    public string PaymentMethod { get; set; } = string.Empty;
}