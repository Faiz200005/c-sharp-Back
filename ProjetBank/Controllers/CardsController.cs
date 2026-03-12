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
    public class CardsController : ControllerBase
    {
        private readonly BankDbContext _context;

        public CardsController(BankDbContext context)
        {
            _context = context;
        }

        // --- NOUVEAU : Récupérer les cartes d'un compte précis ---
        [HttpGet("ByAccount/{accountId}")]
        public async Task<ActionResult<IEnumerable<Card>>> GetCardsByAccount(Guid accountId)
        {
            var cards = await _context.Cards
                .Where(c => c.AccountId == accountId)
                .ToListAsync();

            if (cards == null || !cards.Any())
            {
                return NotFound("Aucune carte trouvée pour ce compte.");
            }

            return Ok(cards);
        }

        // --- NOUVEAU : Geler ou Dégeler une carte ---
        [HttpPut("Freeze/{id}")]
        public async Task<IActionResult> ToggleFreeze(Guid id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null) return NotFound();

            // On inverse l'état actuel (si c'est gelé ça dégèle, et inversement)
            card.IsFrozen = !card.IsFrozen;

            await _context.SaveChangesAsync();
            return Ok(new { message = card.IsFrozen ? "Carte gelée" : "Carte dégelée", isFrozen = card.IsFrozen });
        }

        // GET: api/Cards
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Card>>> GetCards()
        {
            return await _context.Cards.ToListAsync();
        }

        // GET: api/Cards/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Card>> GetCard(Guid id)
        {
            var card = await _context.Cards.FindAsync(id);

            if (card == null)
            {
                return NotFound();
            }

            return card;
        }

        // PUT: api/Cards/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCard(Guid id, Card card)
        {
            if (id != card.Id) return BadRequest();

            _context.Entry(card).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CardExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // POST: api/Cards
        [HttpPost]
        public async Task<ActionResult<Card>> PostCard(Card card)
        {
            // Sécurité : on s'assure que Last4 ne contient bien que 4 chiffres
            if (card.Last4.Length != 4)
            {
                return BadRequest("Last4 doit contenir exactement 4 chiffres.");
            }

            card.Id = Guid.NewGuid();
            card.CreatedAt = DateTime.Now;
            _context.Cards.Add(card);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCard", new { id = card.Id }, card);
        }

        // DELETE: api/Cards/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCard(Guid id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null) return NotFound();

            _context.Cards.Remove(card);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CardExists(Guid id)
        {
            return _context.Cards.Any(e => e.Id == id);
        }
    }
}