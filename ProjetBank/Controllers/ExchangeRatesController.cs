using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetBank.Data;
using ProjetBank.Models.Entities;
using ProjetBank.Models.Enums;

namespace ProjetBank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExchangeRatesController : ControllerBase
    {
        private readonly BankDbContext _context;

        public ExchangeRatesController(BankDbContext context)
        {
            _context = context;
        }

        // --- NOUVEAU : Récupérer un taux spécifique entre deux devises ---
        [HttpGet("Convert/{from}/{to}")]
        public async Task<ActionResult<decimal>> GetRate(Currency from, Currency to)
        {
            if (from == to) return Ok(1m);

            var exchangeRate = await _context.ExchangeRates
                .FirstOrDefaultAsync(r => r.FromCurrency == from && r.ToCurrency == to);

            if (exchangeRate == null)
            {
                return NotFound($"Taux de change non défini pour {from} vers {to}.");
            }

            return Ok(exchangeRate.Rate);
        }

        // GET: api/ExchangeRates
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExchangeRate>>> GetExchangeRates()
        {
            return await _context.ExchangeRates.ToListAsync();
        }

        // GET: api/ExchangeRates/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ExchangeRate>> GetExchangeRate(Guid id)
        {
            var exchangeRate = await _context.ExchangeRates.FindAsync(id);
            if (exchangeRate == null) return NotFound();
            return exchangeRate;
        }

        // PUT: api/ExchangeRates/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutExchangeRate(Guid id, ExchangeRate exchangeRate)
        {
            if (id != exchangeRate.Id) return BadRequest();

            exchangeRate.UpdatedAt = DateTime.Now; // Mise à jour automatique de la date
            _context.Entry(exchangeRate).State = EntityState.Modified;

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!ExchangeRateExists(id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        // POST: api/ExchangeRates
        [HttpPost]
        public async Task<ActionResult<ExchangeRate>> PostExchangeRate(ExchangeRate exchangeRate)
        {
            exchangeRate.Id = Guid.NewGuid();
            exchangeRate.UpdatedAt = DateTime.Now;
            _context.ExchangeRates.Add(exchangeRate);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetExchangeRate", new { id = exchangeRate.Id }, exchangeRate);
        }

        // DELETE: api/ExchangeRates/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExchangeRate(Guid id)
        {
            var exchangeRate = await _context.ExchangeRates.FindAsync(id);
            if (exchangeRate == null) return NotFound();

            _context.ExchangeRates.Remove(exchangeRate);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool ExchangeRateExists(Guid id)
        {
            return _context.ExchangeRates.Any(e => e.Id == id);
        }
    }
}