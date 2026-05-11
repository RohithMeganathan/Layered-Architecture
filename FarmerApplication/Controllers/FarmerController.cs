using Microsoft.AspNetCore.Mvc;
using Product.BLL;

namespace FarmerApplication.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FarmerController : ControllerBase
    {
        private readonly ProductService productService;
        public FarmerController()
        {
            productService = new ProductService();
        }


        [HttpGet(Name = "GetProduct")]
        public List<Products> GetFormer()
        {
            return productService.GetProducts();

        }

    }
}
