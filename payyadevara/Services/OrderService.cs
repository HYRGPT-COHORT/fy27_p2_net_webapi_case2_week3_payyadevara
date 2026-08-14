using payyadevara.Models;
using payyadevara.Repositories;

namespace payyadevara.Services;

public class OrdersService(
    IOrdersRepository ordersRepository,
    ILogger<OrdersService> logger) : IOrdersService
{
    private static readonly HashSet<string> PaymentMethods =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "Credit Card",
            "Cash on Delivery"
        };

    public IReadOnlyCollection<Orders> GetHistory(int userID)
    {
        try
        {
            return ordersRepository.GetByUser(userID);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to get order history for user {UserID}.",
                userID);

            throw;
        }
    }

    public Orders Checkout(int userID, string paymentMethod)
    {
        try
        {
            if (!PaymentMethods.Contains(paymentMethod))
            {
                throw new ArgumentException(
                    "Payment method must be Credit Card " +
                    "or Cash on Delivery.");
            }

            return ordersRepository.Checkout(
                userID,
                paymentMethod);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Checkout failed for user {UserID}.",
                userID);

            throw;
        }
    }
}