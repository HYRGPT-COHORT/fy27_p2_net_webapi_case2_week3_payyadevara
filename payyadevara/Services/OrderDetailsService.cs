using payyadevara.Models;
using payyadevara.Repositories;

namespace payyadevara.Services;

public class OrderDetailsService(
    IOrderDetailsRepository orderDetailsRepository,
    ILogger<OrderDetailsService> logger)
    : IOrderDetailsService
{
    public OrderDetails GetById(int orderDetailID)
    {
        try
        {
            return orderDetailsRepository.GetById(orderDetailID)
                ?? throw new KeyNotFoundException(
                    $"Order detail with ID {orderDetailID} " +
                    "was not found.");
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to get order detail {OrderDetailID}.",
                orderDetailID);

            throw;
        }
    }

    public IReadOnlyCollection<OrderDetails> GetByOrder(int orderID)
    {
        try
        {
            return orderDetailsRepository.GetByOrder(orderID);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to get details for order {OrderID}.",
                orderID);

            throw;
        }
    }
}