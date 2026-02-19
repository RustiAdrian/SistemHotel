using HotelApp.Mobile.Services;
using HotelApp.Mobile.Models;

namespace HotelApp.Mobile
{
    public partial class MainPage : ContentPage
    {
        ApiService _apiService;

        public MainPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;
        }

        private async void OnAdaugaCameraClicked(object sender, EventArgs e)
        {
            string numar = EntryNumar.Text;
            int etaj;
            int tipId;

            if (string.IsNullOrWhiteSpace(numar) ||
                !int.TryParse(EntryEtaj.Text, out etaj) ||
                !int.TryParse(EntryTipId.Text, out tipId))
            {
                await DisplayAlert("Atenție", "Te rog completează numărul, etajul și ID-ul Tipului (cu cifre)!", "OK");
                return;
            }

            bool succes = await _apiService.AdaugaCameraAsync(numar, etaj, tipId);

            if (succes)
            {
                await DisplayAlert("Succes", "Camera a fost salvată direct în baza de date!", "OK");

                EntryNumar.Text = "";
                EntryEtaj.Text = "";
                EntryTipId.Text = "";

                await Task.Delay(500);

                
            }
            else
            {
                await DisplayAlert("Eroare", "Serverul a refuzat salvarea. Ești sigur că ID-ul tipului de cameră există pe site?", "OK");
            }
        }
        private async void OnVeziListaClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ListaCamerePage());
        }
    }
}