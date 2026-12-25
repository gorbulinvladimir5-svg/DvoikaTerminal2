namespace DvoikaTerminal2.Services
{
    public class PaymentService
    {
        public bool PayCash(decimal amount) => amount > 0;
        public bool PayCard(decimal amount) => amount > 0;
    }
}