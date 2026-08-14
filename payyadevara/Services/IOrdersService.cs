using payyadevara.Models;

namespace payyadevara.Services;

public interface IOrdersService
{
    IReadOnlyCollection<Orders> GetHistory(int userID);
    Orders Checkout(int userID, string paymentMethod);
}