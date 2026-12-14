public interface IInventoryService
{
    bool AddProduct(Product product);
    List<Product> GetAllProducts();
    Product? GetProductById(int id);
    bool UpdateProduct(Product product);
    bool DeleteProduct(int id);
    List<Product> SearchProducts(string name);
    List<Product> GetLowStockProducts();
    decimal GetTotalInventoryValue();
    List<Product> GetProductsByCategory(string category);
}