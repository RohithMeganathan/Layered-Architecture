using FarmerApplication;

namespace Farmer.DAL
{
    public class FarmerRepository
    {
        private static List<Products> products;
        private static List<Reatailers> reatailers;
        private static List<Ratings> ratings;
        private static List<Contct> contcts;
        private static List<ProductBid> productBids;
        private static List<RetailerBid> retailerBids;

        public List<Products> GetProducts()
        {
            return new List<Products> {
                new Products
                {
                    Id= 1,
                    Name= "s",
                    PosteDate= DateTime.Now,
                    IsActive= true
                }
            };
        }
    }
}
