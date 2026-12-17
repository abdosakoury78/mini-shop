using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;
using Shop.Models;

namespace Shop.Controllers;

public class ProductsController : Controller
{
    private List<Product> products = new List<Product>
    {
        new Product { Id = 1, Name = "Keyboard", Price = 10.99m, Category = "Category A", Description = "Description Product 1" },
        new Product { Id = 2, Name = "Mouse", Price = 19.99m, Category = "Category B", Description = "Description Product 2" },
        new Product { Id = 3, Name = "SSD", Price = 5.99m, Category = "Category A", Description = "Description Product 3" },
        new Product { Id = 4, Name = "Laptop", Price = 15.49m, Category = "Category C", Description = "Description Product 4" },
        new Product { Id = 5, Name = "Wireless Mouse", Price = 15.49m, Category = "Category B", Description = "Description Product 5" }
    };

    public IActionResult Index(string? productName, List<string>? category)
    {
        if(productName == null && (category == null || category.Count == 0)) return View(products);

        if(productName == null)
        {
            var filteredProductsByCategories = products
            .Where(p => category.Contains(p.Category))
            .ToList();

            return View(filteredProductsByCategories);
        }

        if(category == null || category.Count == 0)
        {
            var filteredProductsByName = products.Where(p => p.Name.ToLower().Contains(productName.ToLower())).ToList();
            
            return View(filteredProductsByName);
        }

        var filteredProducts = products
            .Where(p => p.Name.ToLower().Contains(productName.ToLower()) &&
                    category.Contains(p.Category))
            .ToList();


        return View(filteredProducts);
    }

    public IActionResult Details(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }
}