namespace payyadevara.DTO;

public class OrderDTO
{
    public int OrderID { get; set; }
    public DateTime OrderDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public IReadOnlyCollection<OrderDetailDTO> OrderDetails { get; set; } = [];
    public decimal TotalAmount { get; set; }
}