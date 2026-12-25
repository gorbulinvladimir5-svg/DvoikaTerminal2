using DvoikaTerminal2.Models;

namespace DvoikaTerminal2.Services
{
    public class CardWriter
    {
        public bool WriteAmount(TransportCard card, decimal amount)
        {
            if (card == null || amount <= 0)
                return false;

            card.TopUp(amount);
            return true;
        }
    }
}