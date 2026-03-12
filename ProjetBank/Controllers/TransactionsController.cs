using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetBank.Data;
using ProjetBank.Models.Entities;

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
            return await _context.Transactions.ToListAsync();
        }

        // GET: api/Transactions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Transaction>> GetTransaction(Guid id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null) return NotFound();
            return transaction;
        }

        // POST: api/Transactions (LE VIREMENT AVEC NOTIFICATION ET TAUX DE CHANGE)
        [HttpPost]
        public async Task<ActionResult<Transaction>> PostTransaction(Transaction transaction)
        {
            using var dbTransaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var fromAccount = await _context.Accounts.FindAsync(transaction.FromAccountId);
                var toAccount = await _context.Accounts.FindAsync(transaction.ToAccountId);

                if (fromAccount == null || toAccount == null)
                {
                    return BadRequest("L'un des comptes est introuvable.");
                }

                if (fromAccount.Balance < transaction.Amount)
                {
                    return BadRequest("Solde insuffisant pour effectuer ce virement.");
                }

                // --- LOGIQUE DE TAUX DE CHANGE ---
                decimal amountToCredit = transaction.Amount;

                if (fromAccount.Currency != toAccount.Currency)
                {
                    var exchangeRate = await _context.ExchangeRates
                        .FirstOrDefaultAsync(r => r.FromCurrency == fromAccount.Currency && r.ToCurrency == toAccount.Currency);

                    if (exchangeRate == null)
                    {
                        return BadRequest($"Taux de change non défini pour convertir de {fromAccount.Currency} vers {toAccount.Currency}.");
                    }

                    amountToCredit = transaction.Amount * exchangeRate.Rate;
                }
                // ---------------------------------

                // Effectuer le mouvement d'argent
                fromAccount.Balance -= transaction.Amount;
                toAccount.Balance += amountToCredit;

                // Enregistrer la transaction
                transaction.Id = Guid.NewGuid();
                transaction.CreatedAt = DateTime.Now;
                _context.Transactions.Add(transaction);

                // --- LOGIQUE DE NOTIFICATION ---
                var notification = new Notification
                {
                    Id = Guid.NewGuid(),
                    UserId = toAccount.UserId,
                    Message = $"Virement reçu : {amountToCredit} {toAccount.Currency} (Motif : {transaction.Label})",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };
                _context.Notifications.Add(notification);
                // --------------------------------------------

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return CreatedAtAction("GetTransaction", new { id = transaction.Id }, transaction);
            }
            catch (Exception ex)
            {
                await dbTransaction.RollbackAsync();
                return StatusCode(500, "Erreur interne lors du virement : " + ex.Message);
            }
        }

        // GET: api/Transactions/History/5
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(Guid id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null) return NotFound();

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