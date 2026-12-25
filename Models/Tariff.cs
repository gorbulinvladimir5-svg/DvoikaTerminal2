namespace DvoikaTerminal2.Models
{
    public class Tariff
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Amount { get; set; }

        public override string ToString()
        {
            return $"{Name} — {Amount:N0} ₽";
        }
    }
}