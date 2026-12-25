namespace DvoikaTerminal2.Models
{
    public class TransportCard
    {
        public string CardNumber { get; private set; }
        public decimal Balance { get; private set; }

        public TransportCard(string cardNumber, decimal balance = 0)
        {
            CardNumber = cardNumber;
            Balance = balance;
        }

        public void TopUp(decimal amount)
        {
            if (amount > 0)
                Balance += amount;
        }

        public string GetInfo()
        {
            return $"Карта: {CardNumber}  |  Баланс: {Balance:N0} ₽";
        }
    }
}