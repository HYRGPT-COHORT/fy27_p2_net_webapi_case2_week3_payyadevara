using payyadevara.Models;

namespace payyadevara.Services;

public interface ICategoriesService
{
    IReadOnlyCollection<Categories> GetAll();
    Categories GetById(int categoryID);
}