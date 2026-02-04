using HardCodeProducts.PoductRepositores;
using Microsoft.AspNetCore.Mvc;

namespace HardCodeProducts.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductController :ControllerBase
    {

        private readonly IProductRepo _prodRepo;

      public ProductController(IProductRepo prodRepo) {
            _prodRepo= prodRepo;
        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var data = _prodRepo.GetAllProducts();
            if (data == null || !data.Any())
            {
                return NotFound("No product found");
            }
          return Ok(data);
        }
    }
}
