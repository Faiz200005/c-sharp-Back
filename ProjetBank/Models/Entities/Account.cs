using ProjetBank.Models.Enums;

namespace ProjetBank.Models.Entities
{
    public class Account
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; } // Clé étrangère vers User
        public AccountType Type { get; set; }
        public string Iban { get; set; } = string.Empty;
        public Currency Currency { get; set; }
        public decimal Balance { get; set; }
        public AccountStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public virtual User User { get; set; } = null!;
        public virtual ICollection<Card> Cards { get; set; } = new List<Card>();
    }
}