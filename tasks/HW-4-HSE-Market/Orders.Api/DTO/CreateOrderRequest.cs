namespace Orders.Api.DTO
{
    public class CreateOrderRequest
    {
        public long UserId { get; set; }
        public decimal Amount { get; set; }
    }
}
