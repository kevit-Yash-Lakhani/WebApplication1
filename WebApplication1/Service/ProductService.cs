using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Service.Interface;
namespace WebApplication1.Service
{
    public class ProductService : IProductService
    {
        private AppDbContext _Context;
        public ProductService(AppDbContext context)
        {
            _Context = context;   
        }

        public async Task<Products> GetProductById(Guid id)
        {
            var product = await _Context.Products.FirstOrDefaultAsync(p=>p.ProductId==id);
            return product;
        }

        async Task<List<Products>> IProductService.GetAllProducts()
        {
            var products = await _Context.Products.ToListAsync();
            return products;
        }

        public async Task<bool> InsertProduct(ProductDTO product)
        {
            if (product == null ||
                string.IsNullOrWhiteSpace(product.ProductName) ||
                string.IsNullOrWhiteSpace(product.Description) ||
                string.IsNullOrWhiteSpace(product.ImageUrl) ||
                product.Price <= 0 ||
                product.Stock < 0)
            {
                return false;
            }

            Products p = new Products();

            p.ProductId = Guid.NewGuid();
            p.ProductName = product.ProductName;
            p.Description = product.Description;
            p.ImageUrl = product.ImageUrl;
            p.Stock = product.Stock;
            p.Price = product.Price;

            await _Context.Products.AddAsync(p);
            await _Context.SaveChangesAsync();

            return true;
        }

        async Task<bool> IProductService.UpdateProduct(Guid id,ProductDTO product)
        {
            if (product == null ||
                string.IsNullOrWhiteSpace(product.ProductName) ||
                string.IsNullOrWhiteSpace(product.Description) ||
                string.IsNullOrWhiteSpace(product.ImageUrl) ||
                product.Price <= 0 ||
                product.Stock < 0)
            {
                return false;
            }
            var p = await _Context.Products.FirstOrDefaultAsync(pr => pr.ProductId == id);
            if (p == null) return false;
            p.ProductName = product.ProductName;
            p.Description = product.Description;
            p.ImageUrl = product.ImageUrl;
            p.Stock = product.Stock;
            p.Price = product.Price;

            await _Context.SaveChangesAsync();
            return true;
        }
       

        async Task<bool> IProductService.DeleteProduct(Guid id)
        {
            var product = await _Context.Products.FirstOrDefaultAsync(product => product.ProductId == id);
            if (product == null) return false;
            _Context.Products.Remove(product);
            await _Context.SaveChangesAsync();
            return true;
        }
    }
}
