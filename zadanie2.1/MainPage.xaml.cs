namespace zadanie2._1
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            dpDate.MinimumDate = DateTime.Today;
            dpDate1.MinimumDate = DateTime.Today.AddDays(1);
        }

        private void OnSearchButton(object? sender, EventArgs e)
        {
            string from = Entry1.Text;
            string to = Entry2.Text;
            string passanger = passenger.Text;

            DateTime depart = DateTime.Parse(Entry3.Text);
            DateTime ret = DateTime.Parse(Entry4.Text);

            resultat.Text = $" lot z {from} do {to}\n" +
                $"Wylot: {depart:dd.MM.yyyy}\n" +
                $"Powrót: {ret: dd.MM.yyyy}\n" +
                $" Liczba pasażerów: {passanger}";
            resultat.IsVisible = true;
        }

    }
}
