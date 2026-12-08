using Domain.Models;
using Service.Services;
using ShopApplication.Helpers;
//using Service.HElper
using System.ComponentModel.DataAnnotations;
namespace ShopApplication.Menus
{
    public class Menu
    {
        private readonly CategoryService _categoryService;
        private readonly ProductService _productService;
        public Menu(CategoryService categoryService, ProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }
        public void Show()
        {
            string? answer;
            while (true)
            {
                Console.WriteLine("\nSHOP APPLICATION");

                Console.WriteLine("1. Create Category               9. Update Product");
                Console.WriteLine("2. Update Category               10. Delete Product");
                Console.WriteLine("3. Delete Category               11.Get Product By Id");
                Console.WriteLine("4. Get Category By Id            12. Search Products By Name");
                Console.WriteLine("5. Sort Categories By Name       13. Filter Products By Category Name");
                Console.WriteLine("6. Search Categories By Name     14. Sort Products By Price");
                Console.WriteLine("7. Get All Categories            15. Get All Products");
                Console.WriteLine("8. Create Product                15. Exit");

                Console.WriteLine("0. Exit");
                string? choice;

                while (true)
                {
                    Console.Write("Enter your choice: ");

                    if (int.TryParse(Console.ReadLine(), out int parsedChoice)
                        && parsedChoice >= 0 && parsedChoice <= 15)
                    {
                        choice = parsedChoice.ToString();
                        break;
                    }

                    Console.WriteLine("Invalid choice. Try again.");
                }
                if (choice == "0")
                {
                    Console.WriteLine("Thank you for using Shop Application");
                    break;
                }
                try
                {
                    switch (choice)
                    {
                        case "1":
                            while (true)
                            {
                                try
                                {
                                    string name = InputHelper.ReadString("Enter category name: ");

                                    Category category = new Category();
                                    category.Name = name;

                                    _categoryService.CreateCategory(category);

                                    Console.WriteLine("Category created successfully");
                                    break;
                                }
                                catch (OperationCanceledException)
                                {
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }
                            break;


                        case "2":

                            if (_categoryService.GetAllCategories().Count == 0)
                            {
                                Console.WriteLine("No categories");
                                break;
                            }
                            int categoryId = InputHelper.ReadInt("Enter the ID of the category you want to update:");

                            _categoryService.GetCategoryById(categoryId);

                            while (true)
                            {
                                string newName = InputHelper.ReadString("Enter new category name:");

                                Category updateCategory = new Category();

                                updateCategory.Id = categoryId;
                                updateCategory.Name = newName;

                                try
                                {
                                    _categoryService.UpdateCategory(updateCategory);

                                    Console.WriteLine("Category updated successfully");
                                    break;
                                }
                                catch (OperationCanceledException)
                                {
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }

                            break;

                        case "3":
                            if (_categoryService.GetAllCategories().Count == 0)
                            {
                                Console.WriteLine("No categories");
                                break;
                            }
                            while (true)
                            {

                                try
                                {
                                    int categoryDeletedId = InputHelper.ReadInt("Enter the ID of the category you want to delete:");
                                    _categoryService.DeleteCategoryById(categoryDeletedId);

                                    Console.WriteLine("Category deleted successfully");
                                    break;
                                }
                                catch (OperationCanceledException)
                                {
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }

                            break;
                        case "4":
                            if (_categoryService.GetAllCategories().Count == 0)
                            {
                                Console.WriteLine("No categories");
                                break;
                            }
                            while (true)
                            {
                                try
                                {
                                    int showData = InputHelper.ReadInt("Enter the ID for the category:");

                                    Category foundCategory = _categoryService.GetCategoryById(showData);

                                    Console.WriteLine($"Id: {foundCategory.Id}");
                                    Console.WriteLine($"Name: {foundCategory.Name}");
                                    Console.WriteLine($"CreatedDate: {foundCategory.CreatedDate}");

                                    break;
                                }
                                catch (OperationCanceledException)
                                {
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }

                            break;
                        case "5":
                            if (_categoryService.GetAllCategories().Count == 0)
                            {
                                Console.WriteLine("No categories");
                                break;
                            }
                            Console.WriteLine("Sort Categories By Name: ");
                            List<Category> sortedCategories = _categoryService.SortCategoryByName();
                            if (sortedCategories.Count == 0)
                            {
                                Console.WriteLine("No categories yet");
                            }
                            foreach (var item in sortedCategories)
                            {
                                Console.WriteLine($"ID: {item.Id}");
                                Console.WriteLine($"Name: {item.Name}");
                                Console.WriteLine($"CreatedDate: {item.CreatedDate}");
                            }
                            break;
                        case "6":
                            if (_categoryService.GetAllCategories().Count == 0)
                            {
                                Console.WriteLine("No categories");
                                break;
                            }
                            while (true)
                            {
                                try
                                {
                                    Console.WriteLine("Enter name for searching categories:");
                                    string enteredName = Console.ReadLine() ?? "";
                                    List<Category> categories = _categoryService.SearchCategoriesByName(enteredName);
                                    if (categories.Count == 0)
                                    {
                                        Console.WriteLine("No categories found");
                                        break;
                                    }
                                    foreach (var item in categories)
                                    {
                                        Console.WriteLine($"ID: {item.Id}");
                                        Console.WriteLine($"Name: {item.Name}");
                                        Console.WriteLine($"CreatedDate: {item.CreatedDate}");
                                    }
                                    break;
                                }
                                catch (OperationCanceledException)
                                {
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }
                            break;



                        case "7":
                            Console.WriteLine("All Categories are here");
                            List<Category> categoriesAll = _categoryService.GetAllCategories();
                            if (categoriesAll.Count == 0)
                            {
                                Console.WriteLine("No categories found");
                            }
                            foreach (var item in categoriesAll)
                            {
                                Console.WriteLine($"ID: {item.Id}");
                                Console.WriteLine($"Name: {item.Name}");
                                Console.WriteLine($"CreatedDate: {item.CreatedDate}");
                            }
                            break;
                        case "8":

                            if (_categoryService.GetAllCategories().Count == 0)
                            {
                                Console.WriteLine("Create a category first");
                                break;
                            }

                            try
                            {
                                string nameOfProduct;

                                while (true)
                                {
                                    nameOfProduct = InputHelper.ReadString("Enter product name:");

                                    nameOfProduct = nameOfProduct.Trim();

                                    while (nameOfProduct.Contains("  "))
                                    {
                                        nameOfProduct = nameOfProduct.Replace("  ", " ");
                                    }

                                    if (nameOfProduct.Any(c => !char.IsLetterOrDigit(c) && c != ' '))
                                    {
                                        Console.WriteLine("Product name must contain only letters and digits");
                                        continue;
                                    }

                                    if (_productService.GetAllProducts().Any(p =>
                                        p.Name.ToLower() == nameOfProduct.ToLower()))
                                    {
                                        Console.WriteLine("Product already exists");
                                        continue;
                                    }

                                    break;
                                }

                                int countOfProduct;

                                while (true)
                                {
                                    countOfProduct = InputHelper.ReadInt("Enter product count:");

                                    if (countOfProduct < 0)
                                    {
                                        Console.WriteLine("Invalid count");
                                        continue;
                                    }

                                    break;
                                }

                                decimal priceOfProduct;

                                while (true)
                                {
                                    string priceInput = InputHelper.ReadString("Enter product price:");

                                    if (priceInput.Any(c => !char.IsDigit(c) && c != '.'))
                                    {
                                        Console.WriteLine("Invalid price");
                                        continue;
                                    }

                                    if (!decimal.TryParse(priceInput, out priceOfProduct) || priceOfProduct < 0)
                                    {
                                        Console.WriteLine("Invalid price");
                                        continue;
                                    }

                                    break;
                                }

                                Category categoryOfProduct;

                                while (true)
                                {
                                    try
                                    {
                                        int categoryIdOfProduct = InputHelper.ReadInt("Enter product category ID:");
                                        if (categoryIdOfProduct <= 0)
                                        {
                                            Console.WriteLine("Invalid category ID");
                                            continue;
                                        }

                                        categoryOfProduct = _categoryService.GetCategoryById(categoryIdOfProduct);

                                        break;
                                    }
                                    catch (OperationCanceledException)
                                    {
                                        throw;
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                    }
                                }

                                Product product = new Product();

                                product.Name = nameOfProduct;
                                product.Count = countOfProduct;
                                product.Price = priceOfProduct;
                                product.Category = categoryOfProduct;

                                _productService.CreateProduct(product);

                                Console.WriteLine("Product added successfully");
                            }
                            catch (OperationCanceledException)
                            {
                                Console.WriteLine();
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }

                            break;

                        case "9":

                            if (_productService.GetAllProducts().Count == 0)
                            {
                                Console.WriteLine("No products");
                                break;
                            }

                            try
                            {
                                int productId;
                                Product existingProduct;

                                while (true)
                                {
                                    try
                                    {
                                        productId = InputHelper.ReadInt("Enter product ID:");

                                        if (productId <= 0)
                                        {
                                            Console.WriteLine("Invalid product ID");
                                            continue;
                                        }

                                        existingProduct = _productService.GetProductById(productId);

                                        break;
                                    }
                                    catch (OperationCanceledException)
                                    {
                                        throw;
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                    }
                                }

                                string newProduct;

                                while (true)
                                {
                                    newProduct = InputHelper.ReadString("Enter new product name:");

                                    newProduct = newProduct.Trim();

                                    while (newProduct.Contains("  "))
                                    {
                                        newProduct = newProduct.Replace("  ", " ");
                                    }

                                    if (newProduct.Any(c => !char.IsLetterOrDigit(c) && c != ' '))
                                    {
                                        Console.WriteLine("Product name must contain only letters and digits");
                                        continue;
                                    }

                                    if (_productService.GetAllProducts().Any(p =>p.Name.ToLower() == newProduct.ToLower()&& p.Id != productId))
                                    {
                                        Console.WriteLine("Product already exists");
                                        continue;
                                    }

                                    break;
                                }

                                int newCount;

                                while (true)
                                {
                                    newCount = InputHelper.ReadInt("Enter new product count:");

                                    if (newCount < 0)
                                    {
                                        Console.WriteLine("Invalid count");
                                        continue;
                                    }

                                    break;
                                }

                                decimal newPrice;

                                while (true)
                                {
                                    string priceInput = InputHelper.ReadString("Enter new product price:");

                                    if (priceInput.Any(c => !char.IsDigit(c) && c != '.'))
                                    {
                                        Console.WriteLine("Invalid price");
                                        continue;
                                    }

                                    if (!decimal.TryParse(priceInput, out newPrice)
                                        || newPrice < 0)
                                    {
                                        Console.WriteLine("Invalid price");
                                        continue;
                                    }

                                    break;
                                }

                                Category newCategory;
                                Product updateProduct = new Product();

                                updateProduct.Id = existingProduct.Id;
                                updateProduct.Name = newProduct;
                                updateProduct.Count = newCount;
                                updateProduct.Price = newPrice;
                                updateProduct.Category = existingProduct.Category;
                                updateProduct.CreatedDate = existingProduct.CreatedDate;

                                _productService.UpdateProduct(updateProduct);

                                Console.WriteLine("Product updated successfully");
                            }
                            catch (OperationCanceledException)
                            {
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }

                            break;

                        case "10":

                            if (_productService.GetAllProducts().Count == 0)
                            {
                                Console.WriteLine("No products");
                                break;
                            }

                            while (true)
                            {
                                try
                                {
                                    int deleteIdOfProduct = InputHelper.ReadInt("Enter the ID of the product you want to delete:");

                                    _productService.DeleteProductById(deleteIdOfProduct);

                                    Console.WriteLine("Product deleted successfully");
                                    break;
                                }
                                catch (OperationCanceledException)
                                {
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }

                            break;


                        case "11":

                            if (_productService.GetAllProducts().Count == 0)
                            {
                                Console.WriteLine("No products");
                                break;
                            }

                            while (true)
                            {
                                try
                                {
                                    string enteredProductId = InputHelper.ReadString("Enter the ID for the product:");

                                    int showProductData;

                                    bool isShowedProductData = int.TryParse(enteredProductId, out showProductData);

                                    if (isShowedProductData == false || showProductData <= 0)
                                    {
                                        Console.WriteLine("Invalid ID");
                                        continue;
                                    }

                                    Product foundProduct = _productService.GetProductById(showProductData);

                                    Console.WriteLine($"ID: {foundProduct.Id}");
                                    Console.WriteLine($"Name: {foundProduct.Name}");
                                    Console.WriteLine($"Count: {foundProduct.Count}");
                                    Console.WriteLine($"Price: {foundProduct.Price}");
                                    Console.WriteLine($"Category: {foundProduct.Category.Name}");
                                    Console.WriteLine($"CreatedDate: {foundProduct.CreatedDate}");

                                    break;
                                }
                                catch (OperationCanceledException)
                                {
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }

                            break;
                        case "12":

                            if (_productService.GetAllProducts().Count == 0)
                            {
                                Console.WriteLine("No products found");
                                break;
                            }

                            while (true)
                            {
                                try
                                {
                                    string enteredProductName = InputHelper.ReadString("Enter name for searching products:");

                                    List<Product> products = _productService.SearchProductsByName(enteredProductName);

                                    if (products.Count == 0)
                                    {
                                        Console.WriteLine("No products found");
                                        break;
                                    }

                                    foreach (var item in products)
                                    {
                                        Console.WriteLine($"ID: {item.Id}");
                                        Console.WriteLine($"Name: {item.Name}");
                                        Console.WriteLine($"Count: {item.Count}");
                                        Console.WriteLine($"Price: {item.Price}");
                                        Console.WriteLine($"Category: {item.Category.Name}");
                                        Console.WriteLine($"CreatedDate: {item.CreatedDate}");
                                        Console.WriteLine();
                                    }

                                    break;
                                }
                                catch (OperationCanceledException)
                                {
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }

                            break;

                        case "13":

                            if (_productService.GetAllProducts().Count == 0)
                            {
                                Console.WriteLine("No products found");
                                break;
                            }

                            while (true)
                            {
                                try
                                {
                                    string filterName = InputHelper.ReadString("Enter category name:");

                                    List<Product> filteredProducts =_productService.FilterProductsByCategoryName(filterName);

                                    if (filteredProducts.Count == 0)
                                    {
                                        Console.WriteLine("No products found");
                                        break;
                                    }

                                    foreach (var item in filteredProducts)
                                    {
                                        Console.WriteLine($"ID: {item.Id}");
                                        Console.WriteLine($"Name: {item.Name}");
                                        Console.WriteLine($"Count: {item.Count}");
                                        Console.WriteLine($"Price: {item.Price}");
                                        Console.WriteLine($"Category: {item.Category.Name}");
                                        Console.WriteLine($"CreatedDate: {item.CreatedDate}");
                                        Console.WriteLine();
                                    }

                                    break;
                                }
                                catch (OperationCanceledException)
                                {
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }

                            break;

                        case "14":
                            Console.WriteLine("Sort Products By Price: ");
                            List<Product> sortedProducts = _productService.SortProductsByPrice();
                            if (sortedProducts.Count == 0)
                            {
                                Console.WriteLine("No products here");
                                break;
                            }
                            foreach (var item in sortedProducts)
                            {
                                Console.WriteLine($"ID: {item.Id}");
                                Console.WriteLine($"Name: {item.Name}");
                                Console.WriteLine($"Price: {item.Price}");
                            }
                            break;

                        case "15":

                            List<Product> productsAll = _productService.GetAllProducts();

                            if (productsAll.Count == 0)
                            {
                                Console.WriteLine("No products found");
                                break;
                            }

                            Console.WriteLine("All Products:");

                            foreach (var item in productsAll)
                            {
                                Console.WriteLine($"ID: {item.Id}");
                                Console.WriteLine($"Name: {item.Name}");
                                Console.WriteLine($"Count: {item.Count}");
                                Console.WriteLine($"Price: {item.Price}");
                                Console.WriteLine($"Category: {item.Category.Name}");
                                Console.WriteLine($"CreatedDate: {item.CreatedDate}");
                                Console.WriteLine();
                            }

                            break;

                        default:
                            Console.WriteLine("Invalid choice");
                            break;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                while (true)
                {
                    Console.WriteLine("Davam etmek ucun y/n:");
                    answer = Console.ReadLine()?.Trim().ToLower();

                    if (answer == "y" || answer == "n")
                    {
                        break;
                    }

                    Console.WriteLine("Duzgun emeliyyat daxil edin");
                }

                
            }
        }
    }
}