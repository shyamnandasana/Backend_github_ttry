namespace Demo.DTOs
{
    public class OrderInsertDTO
    {
        public int Quantity { get; set; }

        public int UserId { get; set; }       // select which user is ordering
        public int ProductId { get; set; }
    }
}
