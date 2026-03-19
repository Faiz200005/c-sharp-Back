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
    public class UsersController : ControllerBase
    {
        private readonly BankDbContext _context;

        public UsersController(BankDbContext context)
        {
            _context = context;
        }

        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return await _context.Users
                .Include(u => u.Accounts)
                .ToListAsync();
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(Guid id)
        {
            var user = await _context.Users
                .Include(u => u.Accounts)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            return user;
        }

        // PUT: api/Users/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(Guid id, User user)
        {
            if (id != user.Id)
            {
                return BadRequest();
            }

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Users
        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            if (user == null)
            {
                return BadRequest();
            }

            // Génération de l'ID utilisateur si absent
            if (user.Id == Guid.Empty)
            {
                user.Id = Guid.NewGuid();
            }

            user.CreatedAt = DateTime.Now;

            // Ajout de l'utilisateur
            _context.Users.Add(user);

            // Création automatique du premier compte bancaire avec 100€
            var defaultAccount = new Account
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Type = AccountType.Current,
                Currency = Currency.EUR,
                Balance = 100, // ✅ Solde initial à 100€
                Status = AccountStatus.Active,
                CreatedAt = DateTime.Now,
                Iban = GenerateFakeIban()
            };

            _context.Accounts.Add(defaultAccount);

            // Sauvegarde globale
            await _context.SaveChangesAsync();

            // Recharger l'utilisateur avec ses comptes
            var createdUser = await _context.Users
                .Include(u => u.Accounts)
                .FirstOrDefaultAsync(u => u.Id == user.Id);

            return CreatedAtAction("GetUser", new { id = user.Id }, createdUser);
        }

        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserExists(Guid id)
        {
            return _context.Users.Any(e => e.Id == id);
        }

        private string GenerateFakeIban()
        {
            var random = new Random();
            return $"FR76{random.Next(1000, 9999)}{random.Next(1000, 9999)}{random.Next(1000, 9999)}0001";
        }
    }
}