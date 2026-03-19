using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetBank.Data;
using ProjetBank.Models.Entities;
using ProjetBank.Models.Enums;

namespace ProjetBank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly BankDbContext _context;

        public TransactionsController(BankDbContext context)
        {
            _context = context;
        }

        // GET: api/Transactions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions()
        {
            return await _context.Transactions
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        // GET: api/Transactions/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Transaction>> GetTransaction(Guid id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction == null)
            {
                return NotFound("Transaction introuvable.");
            }

            return transaction;
        }

        // POST: api/Transactions
        [HttpPost]
        public async Task<IActionResult> PostTransaction(Transaction transaction)
        {
            using var dbTransaction = await _context.Database.BeginTransactionAsync();

            try
            {
                if (transaction == null)
                {
                    return BadRequest("Transaction invalide.");
                }

                if (transaction.Amount <= 0)
                {
                    return BadRequest("Le montant doit être supérieur à 0.");
                }

                var fromAccount = await _context.Accounts
                    .Include(a => a.User)
                    .FirstOrDefaultAsync(a => a.Id == transaction.FromAccountId);

                var toAccount = await _context.Accounts
                    .Include(a => a.User)
                    .FirstOrDefaultAsync(a => a.Id == transaction.ToAccountId);

                if (fromAccount == null)
                {
                    return BadRequest("Le compte émetteur est introuvable.");
                }

                if (toAccount == null)
                {
                    return BadRequest("Le compte destinataire est introuvable.");
                }

                if (fromAccount.Id == toAccount.Id)
                {
                    return BadRequest("Impossible d'effectuer un virement vers le même compte.");
                }

                if (fromAccount.Balance < transaction.Amount)
                {
                    return BadRequest("Solde insuffisant pour effectuer ce virement.");
                }

                decimal amountToCredit = transaction.Amount;

                // Gestion du taux de change si devises différentes
                if (fromAccount.Currency != toAccount.Currency)
                {
                    var exchangeRate = await _context.ExchangeRates
                        .FirstOrDefaultAsync(r =>
                            r.FromCurrency == fromAccount.Currency &&
                            r.ToCurrency == toAccount.Currency);

                    if (exchangeRate == null)
                    {
                        return BadRequest($"Taux de change non défini pour convertir de {fromAccount.Currency} vers {toAccount.Currency}.");
                    }

                    amountToCredit = transaction.Amount * exchangeRate.Rate;
                }

                // Débit / crédit
                fromAccount.Balance -= transaction.Amount;
                toAccount.Balance += amountToCredit;

                // Compléter la transaction côté serveur
                transaction.Id = Guid.NewGuid();
                transaction.CreatedAt = DateTime.Now;
                transaction.Currency = fromAccount.Currency;
                transaction.Type = TransactionType.Transfer;
                transaction.Status = TransactionStatus.Completed;

                if (string.IsNullOrWhiteSpace(transaction.Label))
                {
                    transaction.Label = "Virement bancaire";
                }

                _context.Transactions.Add(transaction);

                // Notification au destinataire
                var notification = new Notification
                {
                    Id = Guid.NewGuid(),
                    UserId = toAccount.UserId,
                    Message = $"Virement reçu : {amountToCredit} {toAccount.Currency} (Motif : {transaction.Label})",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };

                _context.Notifications.Add(notification);

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return Ok(new
                {
                    message = "Virement effectué avec succès.",
                    transactionId = transaction.Id,
                    fromAccountId = fromAccount.Id,
                    toAccountId = toAccount.Id,
                    senderEmail = fromAccount.User?.Email,
                    receiverEmail = toAccount.User?.Email,
                    debitedAmount = transaction.Amount,
                    creditedAmount = amountToCredit,
                    newSenderBalance = fromAccount.Balance,
                    newReceiverBalance = toAccount.Balance
                });
            }
            catch (Exception ex)
            {
                await dbTransaction.RollbackAsync();
                return StatusCode(500, "Erreur interne lors du virement : " + ex.Message);
            }
        }

        // GET: api/Transactions/History/{accountId}
        [HttpGet("History/{accountId}")]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactionHistory(Guid accountId)
        {
            var history = await _context.Transactions
                .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            if (history == null || !history.Any())
            {
                return NotFound("Aucune transaction trouvée pour ce compte.");
            }

            return Ok(history);
        }

        // DELETE: api/Transactions/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(Guid id)
        {
            var transaction = await _context.Transactions.FindAsync(id);

            if (transaction == null)
            {
                return NotFound();
            }

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TransactionExists(Guid id)
        {
            return _context.Transactions.Any(e => e.Id == id);
        }
    }
}