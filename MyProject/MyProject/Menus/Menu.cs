using Domain.Models;
using Service.Services;
using ShopApplication.Helpers;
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

            while (true)
            {
                Console.WriteLine("\nSHOP APPLICATION");

                Console.WriteLine("1. Create Category");
                Console.WriteLine("2. Update Category");
                Console.WriteLine("3. Delete Category");
                Console.WriteLine("4. Get Category By Id");
                Console.WriteLine("5. Sort Categories By Name");
                Console.WriteLine("6. Search Categories By Name");
                Console.WriteLine("7. Get All Categories");
                Console.WriteLine("8. Create Product");
                Console.WriteLine("9. Update Product");
                Console.WriteLine("10. Delete Product");
                Console.WriteLine("11. Get Product By Id");
                Console.WriteLine("12. Search Products By Name");
                Console.WriteLine("13. Filter Products By Category Name");
                Console.WriteLine("14. Sort Products By Price");
                Console.WriteLine("15. Get All Products");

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
                    Console.WriteLine("Goodbye!");
                    break;
                }
                try
                {
                    switch (choice)
                    {
                        case "1":
                           string name = InputHelper.ReadString("Enter category name: ");

                            Category category = new Category();
                            category.Name = name;
                            _categoryService.CreateCategory(category);

                            Console.WriteLine("Category created successfully");
                            break;
                             

                        case "2":

                            int categoryId = InputHelper.ReadInt("Enter the ID of the category you want to update:");

                            string newName = InputHelper.ReadString("Enter new category name:");

                            Category updateCategory = new Category();

                            updateCategory.Id = categoryId;
                            updateCategory.Name = newName;

                            _categoryService.UpdateCategory(updateCategory);

                            Console.WriteLine("Category updated successfully");
                            break;

                        case "3":
                            Console.WriteLine("Enter the ID of the category you want to delete: ");
                            string id = Console.ReadLine() ?? "";
                            int deleteId;
                            bool isDeleteValid = int.TryParse(id, out deleteId);
                            if (isDeleteValid == false)
                            {
                                Console.WriteLine("Invalid id");
                                break;
                            }
                            _categoryService.DeleteCategoryById(deleteId);
                            Console.WriteLine("Category deleted successfully");
                            break;
                        case "4":
                            Console.WriteLine("Enter the ID for the category: ");
                            string enteredId = Console.ReadLine() ?? "";
                            int showData;
                            bool isShowedData = int.TryParse(enteredId, out showData);
                            if (isShowedData == false)
                            {
                                Console.WriteLine("invalid id");
                                    break;
                            }

                            Category foundCategory = _categoryService.GetCategoryById(showData);
                                Console.WriteLine($"{foundCategory.Id}\n{foundCategory.Name}\n{foundCategory.CreatedDate}");
                            break;
                        case "5":
                            Console.WriteLine("Sort Categories By Name: ");
                            List<Category> sortedCategories = _categoryService.SortCategoryByName();
                            if(sortedCategories.Count == 0)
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
                            Console.WriteLine("Enter name for searching categories:");
                            string enteredName = Console.ReadLine() ?? "";
                            List<Category> categories = _categoryService.SearchCategoriesByName(enteredName);
                            if (categories.Count == 0)
                            {
                                Console.WriteLine("Count is zero");
                            }
                            foreach (var item in categories)
                            {
                                Console.WriteLine($"ID: {item.Id}");
                                Console.WriteLine($"Name: {item.Name}");
                                Console.WriteLine($"CreatedDate: {item.CreatedDate}");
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
                            Console.WriteLine("Enter product name: ");
                            string nameOfProduct = Console.ReadLine() ?? "";

                            Console.WriteLine("Enter product count: ");
                            int countOfProduct;
                            bool isValidCount = int.TryParse(Console.ReadLine(), out countOfProduct);

                            if (isValidCount == false || countOfProduct < 0)
                            {
                                Console.WriteLine("Invalid count");
                                break;
                            }

                            Console.WriteLine("Enter product price: ");
                            decimal priceOfProduct;
                            bool isValidPrice = decimal.TryParse(Console.ReadLine(), out priceOfProduct);

                            if (isValidPrice == false || priceOfProduct < 0)
                            {
                                Console.WriteLine("Invalid price");
                                break;
                            }

                            Console.WriteLine("Enter product category ID: ");
                            int categoryIdOfProduct;
                            bool isValidCategory = int.TryParse(Console.ReadLine(), out categoryIdOfProduct);

                            if (isValidCategory == false)
                            {
                                Console.WriteLine("Invalid category ID");
                                break;
                            }

                            Category categoryOfProduct = _categoryService.GetCategoryById(categoryIdOfProduct);

                            Product product = new Product();
                            product.Name = nameOfProduct;
                            product.Count = countOfProduct;
                            product.Price = priceOfProduct;
                            product.Category = categoryOfProduct;

                            _productService.CreateProduct(product);

                            Console.WriteLine("Product added successfully");
                            break;

                        case "9":
                            Console.WriteLine("Enter product ID: ");
                            int ProductId;
                            bool isValidProduct = int.TryParse(Console.ReadLine(), out ProductId);

                            if (isValidProduct == false)
                            {
                                Console.WriteLine("Invalid ID");
                                break;
                            }

                            Console.WriteLine("Enter new product name: ");
                            string newProduct = Console.ReadLine() ?? "";

                            Console.WriteLine("Enter new product count: ");
                            int newCount;
                            bool isValidNewCount = int.TryParse(Console.ReadLine(), out newCount);

                            if (isValidNewCount == false || newCount < 0)
                            {
                                Console.WriteLine("Invalid count");
                                break;
                            }

                            Console.WriteLine("Enter new product price: ");
                            decimal newPrice;
                            bool isValidNewPrice = decimal.TryParse(Console.ReadLine(), out newPrice);

                            if (isValidNewPrice == false || newPrice < 0)
                            {
                                Console.WriteLine("Invalid price");
                                break;
                            }

                            Console.WriteLine("Enter new category ID: ");
                            int newCategoryId;
                            bool isValidNewCategory = int.TryParse(Console.ReadLine(), out newCategoryId);

                            if (isValidNewCategory == false)
                            {
                                Console.WriteLine("Invalid category ID");
                                break;
                            }

                            Category newCategory = _categoryService.GetCategoryById(newCategoryId);

                            Product updateProduct = new Product();

                            updateProduct.Id = ProductId;
                            updateProduct.Name = newProduct;
                            updateProduct.Count = newCount;
                            updateProduct.Price = newPrice;
                            updateProduct.Category = newCategory;

                            _productService.UpdateProduct(updateProduct);

                            Console.WriteLine("Product updated successfully");
                            break;

                        case "10":
                            Console.WriteLine("Enter the ID of the product you want to delete: ");
                            string idProduct = Console.ReadLine() ?? "";
                            int deleteIdOfProduct;
                            bool isDeleteValidProduct = int.TryParse(idProduct, out deleteIdOfProduct);
                            if (isDeleteValidProduct == false)
                            {
                                Console.WriteLine("Invalid id");
                                break;
                            }
                            _productService.DeleteProductById(deleteIdOfProduct);
                            Console.WriteLine("Product deleted successfully");
                            break;


                        case "11":
                            Console.WriteLine("Enter the ID for the product: ");
                            string enteredProductId = Console.ReadLine() ?? "";
                            int showProductData;
                            bool isShowedProductData = int.TryParse(enteredProductId, out showProductData);
                            if (isShowedProductData == false)
                            {
                                Console.WriteLine("invalid id");
                                break;
                            }

                            Product foundProduct = _productService.GetProductById(showProductData);
                            Console.WriteLine($"ID: {foundProduct.Id}");
                            Console.WriteLine($"Name: {foundProduct.Name}");
                            Console.WriteLine($"Count: {foundProduct.Count}");
                            Console.WriteLine($"Price: {foundProduct.Price}");
                            Console.WriteLine($"Category: {foundProduct.Category.Name}");
                            Console.WriteLine($"CreatedDate: {foundProduct.CreatedDate}");
                            break;
                        case "12":
                            Console.WriteLine("Enter name for searching products:");
                            string enteredProductName = Console.ReadLine() ?? "";
                            List<Product> products = _productService.SearchProductsByName(enteredProductName);
                            if (products.Count == 0)
                            {
                                Console.WriteLine("Count is zero");
                            }
                            foreach (var item in products)
                            {
                                Console.WriteLine($"ID: {item.Id}");
                                Console.WriteLine($"Name: {item.Name}");
                                Console.WriteLine($"CreatedDate: {item.CreatedDate}");
                            }
                            break;

                        case "13":
                            Console.WriteLine("Enter category name: ");
                            string filterName = Console.ReadLine() ?? "";

                            List<Product> filteredProducts = _productService.FilterProductsByCategoryName(filterName);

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
                            }

                            break;

                        case "14":
                            Console.WriteLine("Sort Products By Price: ");
                            List<Product> sortedProducts = _productService.SortProductsByPrice();
                            if (sortedProducts.Count == 0)
                            {
                                Console.WriteLine("No products here");
                            }
                            foreach (var item in sortedProducts)
                            {
                                Console.WriteLine($"ID: {item.Id}");
                                Console.WriteLine($"Name: {item.Name}");
                                Console.WriteLine($"Price: {item.Price}");
                            }
                            break;

                        case "15":
                            Console.WriteLine("All Products are here");
                            List<Product> productsAll = _productService.GetAllProducts();
                            if (productsAll.Count == 0)
                            {
                                Console.WriteLine("No products found");
                            }
                            foreach (var item in productsAll)
                            {
                                Console.WriteLine($"Count: {item.Count}");
                                Console.WriteLine($"Price: {item.Price}");
                                Console.WriteLine($"Category: {item.Category}");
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
            }
        }
    }
}