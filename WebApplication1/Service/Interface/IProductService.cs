using WebApplication1.Models;
using WebApplication1.DTOs;
namespace WebApplication1.Service.Interface
{
    public interface IProductService
    {
        Task<List<Products>> GetAllProducts();
        Task<Products> GetProductById(Guid id);
        Task<Boolean> InsertProduct(ProductDTO product);
        Task<Boolean> UpdateProduct(Guid id, ProductDTO product);
        Task<Boolean> DeleteProduct(Guid id);
    }
}
