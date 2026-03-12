namespace ProjetBank.Models.Entities
{
    public class Card
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid AccountId { get; set; }
        public string Last4 { get; set; } = string.Empty; // On ne stocke jamais le numéro complet !
        public bool IsFrozen { get; set; }
        public decimal MonthlyLimit { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual Account? Account { get; set; } = null!;
    }
}