using Core.Entities;

namespace Core.Interfaces
{
    public interface IProductRepository
    {
        //IReadOnlyList used just to convery the use of GetProd method
        Task<IReadOnlyList<Product>> GetProductsAsync(string? brand, string? type, string? sort);
        Task<Product?> GetProductByIdAsync(int id);
        Task<IReadOnlyList<string>> GetBrandsAsync();
        Task<IReadOnlyList<string>> GetTypesAsync();
        
        //Its sync as it only add/update/del from db not retrieve anything
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(Product product);
        bool ProductExists(int id);

        // Used to check the number of times changes saved to db
        Task<bool> SaveChangesAsync();

    }
}