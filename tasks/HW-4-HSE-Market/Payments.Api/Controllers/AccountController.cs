using Microsoft.AspNetCore.Mvc;
using Payments.Api.DTO;
using Payments.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Payments.Api.Domain.Entities;

namespace Payments.Api.Controllers
{
    [ApiController]
    [Route("api/[accounts]")]
    public class AccountsController : ControllerBase
    {
        private readonly PaymentsDbContext _db;

        public AccountsController(PaymentsDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccount(
            [FromBody] CreateAccountRequest request)
        {
            var existingAccount = await _db.Accounts.FirstOrDefaultAsync(x => x.UserId == request.UserId);
            if (existingAccount != null)
            {
                return Conflict("Account already exists.");
            }
            var account = new Account
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                Balance = 0
            };
            _db.Accounts.Add(account);
            await _db.SaveChangesAsync();
            return CreatedAtAction(
                nameof(GetBalance),
                new { userId = account.UserId },
                new BalanceResponce
                {
                    UserId = account.UserId,
                    Balance = account.Balance
                });
        }

        // Пополнение счёта
        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit(
            [FromBody] DepositRequest request)
        {
            if (request.Amount <= 0)
            {
                return BadRequest("Amount must be greater than zero.");
            }
            var account = await _db.Accounts.FirstOrDefaultAsync(x => x.UserId == request.UserId);
            if (account == null)
            {
                return NotFound("Account not found.");
            }
            account.Balance += request.Amount;
            var transaction = new AccountTransaction
            {
                Id = Guid.NewGuid(),
                AccountId = account.Id,
                Amount = request.Amount,
                Type = TransactionType.Deposit
            };

            _db.AccountTransactions.Add(transaction);
            await _db.SaveChangesAsync();
            return Ok(new BalanceResponce
            {
                UserId = account.UserId,
                Balance = account.Balance
            });
        }

        // Получение баланса
        [HttpGet("{userId:long}/balance")]
        public async Task<IActionResult> GetBalance(long userId)
        {
            var account = await _db.Accounts.FirstOrDefaultAsync(x => x.UserId == userId);
            if (account == null)
            {
                return NotFound("Account not found.");
            }
            return Ok(new BalanceResponce
            {
                UserId = account.UserId,
                Balance = account.Balance
            });
        }
    }
}
