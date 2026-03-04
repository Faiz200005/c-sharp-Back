namespace ProjetBank.Models.Enums
{
    public enum AccountType { Current, Savings }
    public enum AccountStatus { Active, Frozen, Closed }
    public enum TransactionType { Deposit, Withdraw, Transfer }
    public enum TransactionStatus { Pending, Completed, Rejected }
    public enum Currency { EUR, USD, GBP }
    public enum NotificationType { LowBalance, TransferCompleted, TransferFailed, CardFrozen, CardUnfrozen, LimitChanged }
}
