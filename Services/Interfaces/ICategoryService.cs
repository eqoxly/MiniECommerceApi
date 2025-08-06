using MiniECommerceApi.Models;
using MiniECommerceApi.Repositories.Interfaces;

namespace MiniECommerceApi.Services.Interfaces
{
    public interface ICategoryService
    {
        Task AddAsync(Category category);
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(Guid id);
        Task RemoveAsync(Category category);
        
        Task UpdateAsync(Category category);

    }
}
