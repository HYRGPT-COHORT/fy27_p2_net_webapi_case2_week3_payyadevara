using payyadevara.Models;
using payyadevara.Repositories;

namespace payyadevara.Services;

public class CategoriesService(
    ICategoriesRepository categoriesRepository,
    ILogger<CategoriesService> logger) : ICategoriesService
{
    public IReadOnlyCollection<Categories> GetAll()
    {
        try
        {
            return categoriesRepository.GetAll();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get all categories.");
            throw;
        }
    }

    public Categories GetById(int categoryID)
    {
        try
        {
            return categoriesRepository.GetById(categoryID)
                ?? throw new KeyNotFoundException(
                    $"Category with ID {categoryID} was not found.");
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to get category {CategoryID}.",
                categoryID);

            throw;
        }
    }
}