using payyadevara.Models;
using payyadevara.Repositories;

namespace payyadevara.Services;

public class ProductsService(
    IProductsRepository productsRepository,
    ILogger<ProductsService> logger) : IProductsService
{
    public IReadOnlyCollection<Products> GetAll()
    {
        try
        {
            return productsRepository.GetAll();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get all products.");
            throw;
        }
    }

    public Products GetById(int productID)
    {
        try
        {
            return productsRepository.GetById(productID)
                ?? throw new KeyNotFoundException(
                    $"Product with ID {productID} was not found.");
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to get product {ProductID}.",
                productID);

            throw;
        }
    }

    public IReadOnlyCollection<Products> Search(string searchText)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                throw new ArgumentException(
                    "Search text is required.");
            }

            return productsRepository.Search(searchText);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to search products.");
            throw;
        }
    }
}