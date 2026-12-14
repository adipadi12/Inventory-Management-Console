using System.Net.Http.Headers;

IInventoryService inventoryService = new InventoryService();

while (true)
{
    Console.WriteLine("\nInventory Management System");
    Console.WriteLine("1. Add Product");
    Console.WriteLine("2. View All Products");
    Console.WriteLine("3. Find Product");
    Console.WriteLine("4. Update Product");
    Console.WriteLine("5. Delete Product");
    Console.WriteLine("6. Search Products");
    Console.WriteLine("7. Low Stock Products");
    Console.WriteLine("8. Total Inventory Value");
    Console.WriteLine("9. Filter By Category");
    Console.WriteLine("0. Exit");

    Console.Write("Enter choice: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            // Implement adding a product
        {
            Product product = ReadProduct();

            bool success = inventoryService.AddProduct(product);

            Console.WriteLine(success
                ? "Product added successfully."
                : "Invalid product or duplicate ID.");

            break;
        }

        case "2":
            // Implement displaying products
        {
            var products = inventoryService.GetAllProducts();
            DisplayProducts(products);
            break;            
        }

        case "3":
            {
                int id = ReadInt("Enter product ID: ");

                Product? product = inventoryService.GetProductById(id);

                if(product != null)
                {
                    DisplayProduct(product);
                }
                else
                {
                    Console.WriteLine("Product Not Found");
                }

                break;
            }

        case "4":
            {
                Product product = ReadProduct();
                bool success = inventoryService.UpdateProduct(product);
                Console.WriteLine(success ? "Product updated successfully." 
                                          : "Product not found or invalid product data.");
                break;    
            }

        case "5":
        {
            int id = ReadInt("Enter product ID: ");

            bool success = inventoryService.DeleteProduct(id);

            Console.WriteLine(success
                ? "Product deleted successfully."
                : "Product not found.");

            break;
        }

        case "6":
            {
                string name = ReadString("Search product name: ");

                var products = inventoryService.SearchProducts(name);

                DisplayProducts(products);

                break;
            }
        
        case "7":
            {
                var lowStockProducts = inventoryService.GetLowStockProducts();
                DisplayProducts(lowStockProducts);
                break;    
            }

        case "8":
            {
                decimal totalInventoryValue = inventoryService.GetTotalInventoryValue();
                Console.WriteLine($"Total Inventory Value: ${totalInventoryValue}");
                break; 
            }

        case "9":
            {
                string category = ReadString("Enter Category: ");
                var productsByCategory = inventoryService.GetProductsByCategory(category);
                DisplayProducts(productsByCategory);
                break;    
            }
            
        case "0":
            return;

        default:
            Console.WriteLine("Invalid choice.");
            break;
    }

    static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Input cannot be empty.");
        }
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out int value))
                return value;

            Console.WriteLine("Enter a valid integer.");
        }
    }

    static decimal ReadDecimal(string prompt)
    {
        // Your implementation
        while (true)
        {
            Console.Write(prompt);

            if (decimal.TryParse(Console.ReadLine(), out decimal value))
                return value;

            Console.WriteLine("Enter a valid decimal.");
        }
    }

    static Product ReadProduct()
    {
        return new Product
        {
            Id = ReadInt("Product ID: "),
            Name = ReadString("Product name: "),
            Price = ReadDecimal("Price: "),
            Quantity = ReadInt("Quantity: "),
            Category = ReadString("Category: ")
        };
    }

    static void DisplayProduct(Product product)
    {
        Console.WriteLine($"ID: {product.Id}");
        Console.WriteLine($"Name: {product.Name}");
        Console.WriteLine($"Price: {product.Price:F2}");
        Console.WriteLine($"Quantity: {product.Quantity}");
        Console.WriteLine($"Category: {product.Category}");
        Console.WriteLine("----------------------");
    }

    static void DisplayProducts(IEnumerable<Product> products)
    {
        // Check if there are any products using Any().
        // If not, print "No products found" and return.
        if(!products.Any())
        {   
            Console.WriteLine("No products found");
        }
        foreach(var product in products) 
        {
            DisplayProduct(product);
        }
        // Otherwise, iterate using foreach.
        // Call DisplayProduct() for each product.
    }
}