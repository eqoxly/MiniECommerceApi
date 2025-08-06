using MiniECommerceApi.Models.Interfaces;

namespace MiniECommerceApi.Models
{
    public class Category : IBaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();


    }
}
