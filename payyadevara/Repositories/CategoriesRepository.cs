using Microsoft.EntityFrameworkCore;
using payyadevara.Data;
using payyadevara.Models;

namespace payyadevara.Repositories;

public class CategoriesRepository(ProjectContext context) : ICategoriesRepository
{
    public IReadOnlyCollection<Categories> GetAll() =>
        context.Categories.AsNoTracking().OrderBy(x => x.CategoryName).ToList();

    public Categories? GetById(int categoryID) =>
        context.Categories.AsNoTracking()
            .SingleOrDefault(category => category.CategoryID == categoryID);
}