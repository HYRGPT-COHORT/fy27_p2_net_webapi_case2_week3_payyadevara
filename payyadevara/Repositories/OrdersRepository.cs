using Microsoft.EntityFrameworkCore;
using payyadevara.Data;
using payyadevara.Models;

namespace payyadevara.Repositories;

public class OrdersRepository(ProjectContext context) : IOrdersRepository
{
    public IReadOnlyCollection<Orders> GetByUser(int userID) =>
        context.Orders.AsNoTracking()
            .Include(order => order.OrderDetails)
            .ThenInclude(detail => detail.Product)
            .Where(order => order.UserID == userID)
            .OrderByDescending(order => order.OrderDate)
            .ToList();

    public Orders Checkout(int userID, string paymentMethod)
    {
        using var transaction = context.Database.BeginTransaction();
        var cartItems = context.CartItems
            .Include(item => item.Product)
            .Where(item => item.UserID == userID)
            .ToList();

        if (cartItems.Count == 0)
        {
            throw new InvalidOperationException("The cart is empty.");
        }

        foreach (var item in cartItems)
        {
            if (item.Product is null || item.Product.AvailableQuantity < item.Quantity)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for product ID {item.ProductID}.");
            }
        }

        var order = new Orders
        {
            UserID = userID,
            OrderDate = DateTime.UtcNow,
            PaymentMethod = paymentMethod
        };

        foreach (var item in cartItems)
        {
            item.Product!.AvailableQuantity -= item.Quantity;
            order.OrderDetails.Add(new OrderDetails
            {
                ProductID = item.ProductID,
                Quantity = item.Quantity,
                Price = item.Product.Price
            });
        }

        context.Orders.Add(order);
        context.CartItems.RemoveRange(cartItems);
        context.SaveChanges();
        transaction.Commit();

        return context.Orders.AsNoTracking()
            .Include(x => x.OrderDetails)
            .ThenInclude(x => x.Product)
            .Single(x => x.OrderID == order.OrderID);
    }
}