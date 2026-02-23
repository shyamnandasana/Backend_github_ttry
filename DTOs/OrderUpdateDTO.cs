namespace Demo.DTOs
{
    public class OrderUpdateDTO
    {
        public int Quantity { get; set; }

        public int UserId { get; set; }       // can reassign order to another user
        public int ProductId { get; set; }    // can change product
    }
}
