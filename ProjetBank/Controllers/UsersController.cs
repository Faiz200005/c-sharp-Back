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
            // On utilise Include pour voir les comptes associés à l'utilisateur dans Swagger
            return await _context.Users.Include(u => u.Accounts).ToListAsync();
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(Guid id)
        {
            var user = await _context.Users.Include(u => u.Accounts).FirstOrDefaultAsync(u => u.Id == id);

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
        // Cette méthode crée l'utilisateur ET son premier compte bancaire
        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            // 1. On génère un ID si non fourni
            if (user.Id == Guid.Empty) user.Id = Guid.NewGuid();
            user.CreatedAt = DateTime.Now;

            // 2. Ajout de l'utilisateur
            _context.Users.Add(user);

            // 3. Logique Métier : Création automatique d'un compte courant associé
            var defaultAccount = new Account
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Type = AccountType.Current,
                Currency = Currency.EUR,
                Balance = 0, // Solde initial à zéro
                Status = AccountStatus.Active,
                CreatedAt = DateTime.Now,
                // Génération d'un faux IBAN pour le test
                Iban = "FR76" + new Random().Next(1000, 9999) + new Random().Next(1000, 9999) + "0001"
            };
             
            _context.Accounts.Add(defaultAccount);

            // 4. Sauvegarde globale en base de données
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUser", new { id = user.Id }, user);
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
    }
}