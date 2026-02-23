namespace Demo.DTOs
{
    public class OrderDisplayDTO
    {

        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public int? Quantity { get; set; }

        public int? UserId { get; set; }       // nullable if FK can be null
        public string UserName { get; set; }   // from User table

        public int? ProductId { get; set; }    // nullable if FK can be null
        public string ProductName { get; set; } // from Product table
    }
}
