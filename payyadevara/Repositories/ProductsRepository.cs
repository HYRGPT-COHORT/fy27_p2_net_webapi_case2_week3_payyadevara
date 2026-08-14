using Microsoft.EntityFrameworkCore;
using payyadevara.Data;
using payyadevara.Models;

namespace payyadevara.Repositories;

public class ProductsRepository(ProjectContext context) : IProductsRepository
{
    public IReadOnlyCollection<Products> GetAll() =>
        context.Products.AsNoTracking()
            .Include(product => product.Category)
            .OrderBy(product => product.ProductName)
            .ToList();

    public Products? GetById(int productID) =>
        context.Products.AsNoTracking()
            .Include(product => product.Category)
            .SingleOrDefault(product => product.ProductID == productID);

    public IReadOnlyCollection<Products> Search(string searchText)
    {
        var term = searchText.Trim();
        return context.Products.AsNoTracking()
            .Include(product => product.Category)
            .Where(product =>
                product.ProductName.Contains(term) ||
                (product.Category != null && product.Category.CategoryName.Contains(term)))
            .OrderBy(product => product.ProductName)
            .ToList();
    }
}
