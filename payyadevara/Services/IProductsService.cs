using payyadevara.Models;

namespace payyadevara.Services;

public interface IProductsService
{
    IReadOnlyCollection<Products> GetAll();
    Products GetById(int productID);
    IReadOnlyCollection<Products> Search(string searchText);
}