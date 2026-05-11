namespace FarmerApplication
{
    public class Farmer
    {
        public Farmer(int Id, string Name, int RatingId, int ContatId)
        {
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public int RatingId { get; set; }
        public int ContatId { get; set; }

    }
    public class Reatailers
    {
        public Reatailers(int Id, string Name, int RatingId, int ContatId)
        {
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public int RatingId { get; set; }
        public int ContatId { get; set; }
    }
    public class Products
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime PosteDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class Ratings
    {
        public Ratings(int Id, string Feedback, int Rate)
        {
        }
        public int Id { get; set; }
        public string Feedback { get; set; }
        public int Rate { get; set; }
    }
    public class Contct
    {
        public Contct(int Id, string Address, string Phone, string PinCode)
        {

        }
        public int Id { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string PinCode { get; set; }
    }

    public class ProductBid
    {
        public ProductBid(int Id, int ProductId, int FormerId, float BidPrice, bool IsBidAccepted, DateTime BidEndTime, int? AcceptedRetailerId)
        {

        }
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int FormerId { get; set; }
        public float BidPrice { get; set; }
        public bool IsBidAccepted { get; set; }
        public DateTime BidEndTime { get; set; }
        public int? AcceptedRetailerId { get; set; }
    }
    public class RetailerBid
    {
        public RetailerBid(int Id, int RetailerId, int ProductId, float BidPrice)
        {

        }
        public int Id { get; set; }
        public int RetailerId { get; set; }
        public int ProductId { get; set; }
        public float BidPrice { get; set; }
    }
}
