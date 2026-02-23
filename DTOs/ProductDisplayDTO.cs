namespace Demo.DTOs
{
    public class ProductDisplayDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }

        public decimal? Price { get; set; }  // ✅ Change from int → decimal

        public int? UserId { get; set; }    // ✅ Make nullable if FK can be NULL
        public string UserName { get; set; }
    }
}