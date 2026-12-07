using Repository.Data;
using Repository.Repositories;
using Service.Services;
using ShopApplication.Menus;

AppDbContext context = new AppDbContext(); 

CategoryRepo categoryRepo = new CategoryRepo(context);
ProductRepo productRepo = new ProductRepo(context);

CategoryService categoryService = new CategoryService(categoryRepo,productRepo);
ProductService productService = new ProductService(productRepo, categoryRepo);

Console.WriteLine("Shop Aplication basladi");

Menu menu = new Menu(categoryService,productService);
menu.Show();