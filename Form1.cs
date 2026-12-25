using DvoikaTerminal2.Services;

namespace DvoikaTerminal2
{
    public partial class Form1 : Form
    {
        private TerminalController _controller = null!;
        private AudioNotifier _audio = null!;
        private AnimationManager _animation = null!;
        private InstructionViewer _instruction = null!;

        private Label lblTitle = null!;
        private Label lblCardInfo = null!;
        private Label lblStatus = null!;
        private Label lblTotal = null!;
        private ListBox lbTariffs = null!;
        private Button btnReadCard = null!;
        private Button btnRandomCard = null!;
        private Button btnPay = null!;
        private Button btnCancel = null!;
        private Button btnHelp = null!;
        private ProgressBar progressBar = null!;
        private RichTextBox rtfDoc = null!;
        private System.Windows.Forms.Timer tmrAnimation = null!;

        public Form1()
        {
            InitializeComponent();
            CreateUI();
            InitServices();
            KeyPreview = true;
            KeyDown += Form1_KeyDown;
        }

        private void CreateUI()
        {
            Text = "Инфомат «Двойка» — Пополнение транспортной карты";
            Size = new Size(950, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(30, 30, 40);
            Font = new Font("Segoe UI", 11);

            // Заголовок
            lblTitle = new Label
            {
                Text = "Инфомат пополнения карты «Двойка»",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(30, 20)
            };

            // Информация о карте
            lblCardInfo = new Label
            {
                Text = "Карта не приложена",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.LightGreen,
                AutoSize = true,
                Location = new Point(30, 70)
            };

            // Подпись тарифов
            var lblTariffs = new Label
            {
                Text = "Выберите тариф:",
                ForeColor = Color.White,
                Location = new Point(30, 120),
                AutoSize = true
            };

            // Список тарифов
            lbTariffs = new ListBox
            {
                Location = new Point(30, 150),
                Size = new Size(340, 220),
                Font = new Font("Segoe UI", 12),
                BackColor = Color.FromArgb(45, 45, 55),
                ForeColor = Color.White
            };
            lbTariffs.SelectedIndexChanged += (s, e) => _controller.SelectTariff();

            // Сумма к оплате
            lblTotal = new Label
            {
                Text = "К оплате: 0 ₽",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Orange,
                AutoSize = true,
                Location = new Point(30, 390)
            };

            // Статус
            lblStatus = new Label
            {
                Text = "Приложите карту для начала работы",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.LightGray,
                AutoSize = true,
                Location = new Point(30, 440)
            };

            // Кнопки
            btnReadCard = CreateButton("Приложить карту", new Point(420, 150), Color.SteelBlue);
            btnRandomCard = CreateButton("Приложить другую карту", new Point(420, 215), Color.Teal);
            btnPay = CreateButton("Оплатить", new Point(420, 280), Color.ForestGreen);
            btnCancel = CreateButton("Отмена", new Point(420, 345), Color.IndianRed);
            btnHelp = CreateButton("Тарифы / Справка", new Point(420, 410), Color.DarkSlateBlue);

            btnReadCard.Click += (s, e) => _controller.ReadCard();
            btnRandomCard.Click += (s, e) => _controller.ReadRandomCard();
            btnPay.Click += (s, e) => _controller.Pay();
            btnCancel.Click += (s, e) => _controller.Cancel();
            btnHelp.Click += (s, e) => _controller.ShowHelp();

            // Прогресс-бар
            progressBar = new ProgressBar
            {
                Location = new Point(420, 480),
                Size = new Size(280, 28),
                Visible = false
            };

            // Окно справки
            rtfDoc = new RichTextBox
            {
                Location = new Point(30, 490),
                Size = new Size(670, 130),
                BackColor = Color.FromArgb(40, 40, 50),
                ForeColor = Color.White,
                Font = new Font("Consolas", 11),
                Visible = false,
                ReadOnly = true
            };

            tmrAnimation = new System.Windows.Forms.Timer();

            // Добавляем всё на форму
            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblCardInfo,
                lblTariffs,
                lbTariffs,
                lblTotal,
                lblStatus,
                btnReadCard,
                btnRandomCard,
                btnPay,
                btnCancel,
                btnHelp,
                progressBar,
                rtfDoc
            });
        }

        private Button CreateButton(string text, Point location, Color color)
        {
            return new Button
            {
                Text = text,
                Location = location,
                Size = new Size(280, 50),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
        }

        private void InitServices()
        {
            _audio = new AudioNotifier();
            _animation = new AnimationManager(progressBar, tmrAnimation);
            _instruction = new InstructionViewer(rtfDoc);

            _controller = new TerminalController(
                lblCardInfo,
                lblStatus,
                lblTotal,
                lbTariffs,
                _audio,
                _animation,
                _instruction);
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    _controller.Pay();
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    _controller.Cancel();
                    e.Handled = true;
                    break;
                case Keys.F1:
                    _controller.ShowHelp();
                    e.Handled = true;
                    break;
                case Keys.Delete:
                    _controller.Cancel();
                    e.Handled = true;
                    break;
            }
        }
    }
}