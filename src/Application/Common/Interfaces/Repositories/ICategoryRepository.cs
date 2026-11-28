using Domain.Categories;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<Option<Category>> GetByName(string name, CancellationToken cancellationToken);
    Task<Category> Add(Category category, CancellationToken cancellationToken);
}