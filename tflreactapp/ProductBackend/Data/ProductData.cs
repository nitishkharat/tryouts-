

using ProductBackend.Models;

namespace ProductBackend.Data;

public static class ProductData
{
    public static List<Product> Products = new List<Product>
    {
        new Product
        {
            Id = 1,
            Name = "Laptop",
            Price = 55000,
            Category = "Electronics"
        },

        new Product
        {
            Id = 2,
            Name = "Mobile",
            Price = 25000,
            Category = "Electronics"
        },

        new Product
        {
            Id = 3,
            Name = "Keyboard",
            Price = 1500,
            Category = "Accessories"
        },

        new Product
        {
            Id = 4,
            Name = "Mouse",
            Price = 800,
            Category = "Accessories"
        }
    };
}