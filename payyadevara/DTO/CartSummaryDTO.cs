namespace payyadevara.DTO;

public class CartSummaryDTO
{
    public IReadOnlyCollection<CartItemDTO> Items { get; set; } = [];
    public int NumberOfItems { get; set; }
    public decimal TotalAmount { get; set; }
}
