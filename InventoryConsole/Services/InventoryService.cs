public class InventoryService : IInventoryService
{
    private readonly List<Product> _products = new();

    private bool IsValidProduct(Product product)
    {
        return product.Id > 0
            && !string.IsNullOrWhiteSpace(product.Name)
            && product.Price >= 0
            && product.Quantity >= 0;
    }

    public bool AddProduct(Product product)
    {
        if(IsValidProduct(product))
        {
            if (!_products.Any(predicate => predicate.Id == product.Id))
            {
                _products.Add(product); // Add new product to the list
                return true;    
            }
        }

        return false;
    }

    public List<Product> GetAllProducts()
    {
        return _products.ToList();
    }

    public Product? GetProductById(int id)
    {
        // Implementation to get a product by its ID
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public bool UpdateProduct(Product product)
    {
        if(IsValidProduct(product))
        {
            // Implementation to update an existing product in the inventory
            var existingProduct = GetProductById(product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Quantity = product.Quantity;
                existingProduct.Category = product.Category;
                return true; // Placeholder for actual implementation
            }
        }
        return false; // Product not found
    }

    public bool DeleteProduct(int id)
    {
        // Implementation to delete a product by its ID
        var existingProduct = GetProductById(id);
        if (existingProduct != null)
        {
            _products.Remove(existingProduct); // Placeholder for actual implementation
            return true; // Product deleted successfully
        }
        return false; // Product not found
    }

    public List<Product> SearchProducts(string name)
    {
        // Implementation to search products by name
        var filteredProducts = _products.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList(); // Placeholder for actual implementation
        // so keyboard searches for Keyboard as well
        return filteredProducts;
    }

    public List<Product> GetLowStockProducts()
    {
        return _products.Where(p => p.Quantity < 5)
                        .OrderBy(p => p.Quantity)
                        .ToList();
    }

    public decimal GetTotalInventoryValue()
    {
        return _products.Sum(p => p.Price * p.Quantity);
    }

    public List<Product> GetProductsByCategory(string category)
    {
        var filteredProducts = _products.Where(p => string.Equals(p.Category, 
                                                                    category, 
                                                                    StringComparison.OrdinalIgnoreCase))
                                                        .ToList(); // Placeholder for actual implementation
        return filteredProducts;
    }
}