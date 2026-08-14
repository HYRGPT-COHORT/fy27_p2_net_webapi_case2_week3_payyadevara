
using payyadevara.Models;

namespace payyadevara.Repositories;

public interface IProductsRepository
{
    IReadOnlyCollection<Products> GetAll();
    Products? GetById(int productID);
    IReadOnlyCollection<Products> Search(string searchText);
}