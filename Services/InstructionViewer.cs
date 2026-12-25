namespace DvoikaTerminal2.Services
{
    public class InstructionViewer
    {
        private readonly RichTextBox _viewer;

        public InstructionViewer(RichTextBox viewer)
        {
            _viewer = viewer;
        }

        public void ShowTariffs()
        {
            _viewer.Text =
                "Тарифная сетка «Двойка»\n\n" +
                "100 ₽   — 1 поездка\n" +
                "300 ₽   — 5 поездок\n" +
                "500 ₽   — 10 поездок\n" +
                "1000 ₽  — 20 поездок\n" +
                "2000 ₽  — 40 поездок\n\n" +
                "Приложите карту и выберите нужный тариф.";

            _viewer.Visible = true;
            _viewer.BringToFront();
        }

        public void Hide()
        {
            _viewer.Visible = false;
        }
    }
}