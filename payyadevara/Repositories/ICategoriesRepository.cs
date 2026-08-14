using payyadevara.Models;

namespace payyadevara.Repositories;

public interface ICategoriesRepository
{
    IReadOnlyCollection<Categories> GetAll();
    Categories? GetById(int categoryID);
}