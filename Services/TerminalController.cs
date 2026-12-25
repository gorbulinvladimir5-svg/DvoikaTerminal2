using DvoikaTerminal2.Models;

namespace DvoikaTerminal2.Services
{
    public class TerminalController
    {
        private TransportCard? _currentCard;
        private Tariff? _selectedTariff;
        private readonly Random _random = new();

        private readonly PaymentService _payment = new();
        private readonly CardWriter _cardWriter = new();
        private readonly AudioNotifier _audio;
        private readonly AnimationManager _animation;
        private readonly InstructionViewer _instruction;

        private readonly Label _lblCardInfo;
        private readonly Label _lblStatus;
        private readonly Label _lblTotal;
        private readonly ListBox _lbTariffs;

        public TerminalController(
            Label lblCardInfo,
            Label lblStatus,
            Label lblTotal,
            ListBox lbTariffs,
            AudioNotifier audio,
            AnimationManager animation,
            InstructionViewer instruction)
        {
            _lblCardInfo = lblCardInfo;
            _lblStatus = lblStatus;
            _lblTotal = lblTotal;
            _lbTariffs = lbTariffs;
            _audio = audio;
            _animation = animation;
            _instruction = instruction;

            LoadTariffs();
        }

        private void LoadTariffs()
        {
            var tariffs = new[]
            {
                new Tariff { Id = 1, Name = "1 поездка", Amount = 100 },
                new Tariff { Id = 2, Name = "5 поездок", Amount = 300 },
                new Tariff { Id = 3, Name = "10 поездок", Amount = 500 },
                new Tariff { Id = 4, Name = "20 поездок", Amount = 1000 },
                new Tariff { Id = 5, Name = "40 поездок", Amount = 2000 }
            };

            _lbTariffs.Items.Clear();
            foreach (var t in tariffs)
                _lbTariffs.Items.Add(t);
        }

        public void ReadCard()
        {
            _currentCard = new TransportCard("ACCT-000049", 150);
            _lblCardInfo.Text = _currentCard.GetInfo();
            _lblStatus.Text = "Карта успешно считана. Выберите тариф.";
            _audio.PlayBeep();
        }

        public void ReadRandomCard()
        {
            string number = $"{_random.Next(1000, 9999)} {_random.Next(1000, 9999)} {_random.Next(1000, 9999)} {_random.Next(1000, 9999)}";
            decimal balance = _random.Next(1, 2001);

            _currentCard = new TransportCard(number, balance);
            _lblCardInfo.Text = _currentCard.GetInfo();
            _lblStatus.Text = "Новая карта считана. Выберите тариф.";
            _selectedTariff = null;
            _lbTariffs.ClearSelected();
            _lblTotal.Text = "К оплате: 0 ₽";
            _audio.PlayBeep();
        }

        public void SelectTariff()
        {
            if (_currentCard == null)
            {
                _lblStatus.Text = "Сначала приложите карту!";
                _audio.PlayError();
                _lbTariffs.ClearSelected();
                return;
            }

            if (_lbTariffs.SelectedItem is Tariff tariff)
            {
                _selectedTariff = tariff;
                _lblTotal.Text = $"К оплате: {tariff.Amount:N0} ₽";
                _lblStatus.Text = $"Выбран тариф: {tariff.Name}";
            }
        }

        public void Pay()
        {
            if (_currentCard == null)
            {
                _lblStatus.Text = "Сначала приложите карту!";
                _audio.PlayError();
                return;
            }

            if (_selectedTariff == null)
            {
                _lblStatus.Text = "Выберите тариф!";
                _audio.PlayError();
                return;
            }

            _lblStatus.Text = "Идёт оплата и запись на карту...";
            _animation.StartProgress();

            var t = new System.Windows.Forms.Timer { Interval = 1800 };
            t.Tick += (s, e) =>
            {
                t.Stop();
                t.Dispose();

                bool success = _payment.PayCard(_selectedTariff.Amount);
                if (success)
                {
                    _cardWriter.WriteAmount(_currentCard, _selectedTariff.Amount);
                    _lblCardInfo.Text = _currentCard.GetInfo();
                    _lblStatus.Text = "Операция выполнена успешно!";
                    _lblTotal.Text = "К оплате: 0 ₽";
                    _audio.PlaySuccess();
                    _selectedTariff = null;
                    _lbTariffs.ClearSelected();
                }
                else
                {
                    _lblStatus.Text = "Ошибка оплаты";
                    _audio.PlayError();
                }

                _animation.StopProgress();
            };
            t.Start();
        }

        public void Cancel()
        {
            _selectedTariff = null;
            _lbTariffs.ClearSelected();
            _lblTotal.Text = "К оплате: 0 ₽";
            _lblStatus.Text = "Операция отменена";
            _animation.StopProgress();
            _instruction.Hide();
        }

        public void ShowHelp()
        {
            _instruction.ShowTariffs();
            _lblStatus.Text = "Показана тарифная сетка";
        }
    }
}