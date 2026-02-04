using HardCodeProducts.Entity;

namespace HardCodeProducts.PoductRepositores
{
    public interface IProductRepo
    {
        List<Product> GetAllProducts();
    }
}
