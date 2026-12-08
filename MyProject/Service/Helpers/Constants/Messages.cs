using System;
using Service.Helpers.Constants;
namespace Service.Helpers.Constants
{
    public static class Messages
    {
        public const string CategoryCreated = "Category created successfully";
        public const string CategoryNameContainsDigit ="Category name cannot contain digits";
        public const string CategoryUpdated = "Category updated successfully";
        public const string CategoryDeleted = "Category deleted successfully";
        public const string CategoryNotFound = "Category not found";
        public const string CategoryNameEmpty = "Category name cannot be empty";
        public const string CategoryNameInvalid = "Category name must contain only letters";
        public const string CategoryHasProducts = "Category cannot be deleted because it contains products";
        public const string NoCategories = "No categories found";
        public const string InvalidCategoryId = "Category ID must be greater than zero";


        public const string ProductAlreadyExists = "Product already exists";
        public const string ProductNameInvalid = "Product name must contain only letters";
        public const string InvalidProductId = "Product ID must be greater than zero";

        public const string ProductCreated = "Product created successfully";
        public const string ProductUpdated = "Product updated successfully";
        public const string ProductDeleted = "Product deleted successfully";
        public const string ProductNotFound = "Product not found";
        public const string ProductNameEmpty = "Product name cannot be empty";
        public const string NegativeCount = "Product count cannot be negative";
        public const string NegativePrice = "Product price cannot be negative";
        public const string CategoryRequired = "Category is required";
        public const string NoProducts = "No products found";
         
        public const string EmptyInput = "Input cannot be empty";
        public const string InvalidNumber = "Invalid number. Try again.";
        public const string InvalidPrice = "Invalid price. Try again.";
        public const string InvalidChoice = "Invalid choice. Try again.";
        public const string SearchNameEmpty = "Search name cannot be empty";
    }
}