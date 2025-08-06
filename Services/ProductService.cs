using MiniECommerceApi.Models;
using MiniECommerceApi.Repositories.Interfaces;
using MiniECommerceApi.Services.Interfaces;

namespace MiniECommerceApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _productRepository;
        public ProductService(IRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task AddAsync(Product product)
        {
            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();    
        }
        public async Task<List<Product>> GetAllAsync()
        {
            return await _productRepository.GetAllAsync();
        }

        public async Task<Product?> GetByIdAsync(Guid Id)
        {
            return await _productRepository.GetByIdAsync(Id);
        }
        public async Task<List<Product>> GetByCategoryIdAsync(Guid categoryId)
        {
            return await _productRepository.WhereAsync(p => p.CategoryId == categoryId);
        }

        public async Task RemoveAsync(Product product)
        {
            _productRepository.Remove(product);
            await _productRepository.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();
        }

        

     

       
    }
}
