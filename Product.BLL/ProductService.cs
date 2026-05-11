using Farmer.DAL;
using FarmerApplication;

namespace Product.BLL
{
    public class ProductService
    {
        private readonly FarmerRepository farmerRepository;
        public ProductService()
        {
            farmerRepository = new FarmerRepository();
        }
        public List<Products> GetProducts()
        {
            return farmerRepository.GetProducts();
        }

    }
}
