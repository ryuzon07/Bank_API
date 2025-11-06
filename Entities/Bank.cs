namespace BankApi.Entities
{
    public class Bank
    {
        public int Id { get; set; }
        public string AccountHolderName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
    }
}
