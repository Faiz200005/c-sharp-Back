using ProjetBank.Models.Enums;

namespace ProjetBank.Models.Entities
{
    public class ExchangeRate
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Currency FromCurrency { get; set; }
        public Currency ToCurrency { get; set; }
        public decimal Rate { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}