using MiniECommerceApi.Models;

namespace MiniECommerceApi.Services.Interfaces
{
    public interface IProductService
    {


        Task AddAsync(Product product);
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(Guid id);
        Task<List<Product>> GetByCategoryIdAsync(Guid categoryId);
        Task RemoveAsync(Product product);
        Task UpdateAsync(Product product);
    }
}
