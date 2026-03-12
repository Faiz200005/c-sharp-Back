namespace ProjetBank.Models.Entities
{
    public class Beneficiary
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; } // L'utilisateur à qui appartient ce bénéficiaire
        public string Name { get; set; } = string.Empty;
        public string Iban { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relation : Le bénéficiaire appartient à un utilisateur
        public virtual User? User { get; set; } = null!;
    }
}