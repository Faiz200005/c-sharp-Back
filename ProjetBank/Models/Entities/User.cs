using ProjetBank.Models.Enums;

namespace ProjetBank.Models.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Guid correspond au "Guid" de ton UML
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relations UML : Un utilisateur possède plusieurs comptes, bénéficiaires et notifications
        public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
        public virtual ICollection<Beneficiary> Beneficiaries { get; set; } = new List<Beneficiary>();
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}