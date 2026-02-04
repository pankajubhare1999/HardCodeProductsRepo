using HardCodeProducts.Entity;

namespace HardCodeProducts.PoductRepositores
{
    public class ProductRepo : IProductRepo
    {
        List<Product> IProductRepo.GetAllProducts()
        {
            return new List<Product>()
            {
                new Product { Id = 1, Name = "Laptop", Price = 50000,Brand="HP" },
                new Product { Id = 2, Name = "Mobile", Price = 20000,Brand="LENEVO" },
                new Product { Id = 3, Name = "Headphone", Price = 3000,Brand="Boat" },
                new Product { Id = 4, Name = "watch", Price = 1500,Brand="realme" },
                new Product { Id = 5, Name = "Bike", Price = 150000,Brand="Royle Enfield"}
            };
        }
    }
}
