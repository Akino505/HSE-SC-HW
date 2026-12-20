namespace Payments.Api.DTO
{
    public class DepositRequest
    {
        public long UserId { get; set; }
        public decimal Amount { get; set; }
    }
}
