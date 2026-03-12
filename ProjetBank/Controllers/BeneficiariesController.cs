using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetBank.Data;
using ProjetBank.Models.Entities;

namespace ProjetBank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BeneficiariesController : ControllerBase
    {
        private readonly BankDbContext _context;

        public BeneficiariesController(BankDbContext context)
        {
            _context = context;
        }

        // GET: api/Beneficiaries
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Beneficiary>>> GetBeneficiaries()
        {
            return await _context.Beneficiaries.ToListAsync();
        }

        // NOUVEAU : GET: api/Beneficiaries/ByUser/{userId}
        // Permet de ne lister que les contacts d'un utilisateur précis
        [HttpGet("ByUser/{userId}")]
        public async Task<ActionResult<IEnumerable<Beneficiary>>> GetBeneficiariesByUser(Guid userId)
        {
            var userBeneficiaries = await _context.Beneficiaries
                .Where(b => b.UserId == userId)
                .ToListAsync();

            if (userBeneficiaries == null || !userBeneficiaries.Any())
            {
                return NotFound("Aucun bénéficiaire trouvé pour cet utilisateur.");
            }

            return Ok(userBeneficiaries);
        }

        // GET: api/Beneficiaries/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Beneficiary>> GetBeneficiary(Guid id)
        {
            var beneficiary = await _context.Beneficiaries.FindAsync(id);
            if (beneficiary == null) return NotFound();
            return beneficiary;
        }

        // POST: api/Beneficiaries (VERSION SÉCURISÉE)
        [HttpPost]
        public async Task<ActionResult<Beneficiary>> PostBeneficiary(Beneficiary beneficiary)
        {
            // 1. Vérifier si l'IBAN du bénéficiaire existe bien dans notre banque
            var accountExists = await _context.Accounts.AnyAsync(a => a.Iban == beneficiary.Iban);
            if (!accountExists)
            {
                return BadRequest("Cet IBAN ne correspond à aucun compte de notre banque.");
            }

            // 2. Empêcher d'ajouter son propre IBAN comme bénéficiaire
            var isOwnAccount = await _context.Accounts
                .AnyAsync(a => a.UserId == beneficiary.UserId && a.Iban == beneficiary.Iban);
            if (isOwnAccount)
            {
                return BadRequest("Vous ne pouvez pas vous ajouter vous-même comme bénéficiaire.");
            }

            // 3. Empêcher les doublons
            var alreadyExists = await _context.Beneficiaries
                .AnyAsync(b => b.UserId == beneficiary.UserId && b.Iban == beneficiary.Iban);
            if (alreadyExists)
            {
                return BadRequest("Ce bénéficiaire est déjà dans votre liste.");
            }

            beneficiary.Id = Guid.NewGuid();
            _context.Beneficiaries.Add(beneficiary);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBeneficiary", new { id = beneficiary.Id }, beneficiary);
        }

        // DELETE: api/Beneficiaries/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBeneficiary(Guid id)
        {
            var beneficiary = await _context.Beneficiaries.FindAsync(id);
            if (beneficiary == null) return NotFound();

            _context.Beneficiaries.Remove(beneficiary);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool BeneficiaryExists(Guid id)
        {
            return _context.Beneficiaries.Any(e => e.Id == id);
        }
    }
}