using ProjetBank.Models.Enums;

namespace ProjetBank.Models.Entities
{
    public class Transaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? FromAccountId { get; set; } // Optionnel (ex: un dépôt cash n'a pas de compte source)
        public Guid? ToAccountId { get; set; }   // Optionnel (ex: un retrait n'a pas de compte cible)
        public decimal Amount { get; set; }
        public Currency Currency { get; set; }
        public TransactionType Type { get; set; }
        public TransactionStatus Status { get; set; }
        public string Label { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public virtual Account? FromAccount { get; set; }
        public virtual Account? ToAccount { get; set; }
    }
}