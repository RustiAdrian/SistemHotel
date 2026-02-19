using HotelApp.Mobile.Services;
using HotelApp.Mobile.Models;

namespace HotelApp.Mobile;

public partial class ClientPage : ContentPage
{
    private ApiService _apiService;

    public ClientPage()
    {
        InitializeComponent();
        _apiService = new ApiService();

        PickerCheckOut.Date = DateTime.Now.AddDays(1);
    }

    private async void OnRezervaClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(EntryClientId.Text, out int clientId) ||
            !int.TryParse(EntryCameraId.Text, out int cameraId))
        {
            await DisplayAlert("Eroare", "ID-urile trebuie să fie numere!", "OK");
            return;
        }

        if (PickerCheckOut.Date <= PickerCheckIn.Date)
        {
            await DisplayAlert("Eroare", "Data de Check-out trebuie să fie după data de Check-in!", "OK");
            return;
        }

        var rezervare = new Rezervare
        {
            ClientID = clientId,
            CameraID = cameraId,
            DataCheckIn = PickerCheckIn.Date,
            DataCheckOut = PickerCheckOut.Date,
            CuMicDejun = SwitchMicDejun.IsToggled,
            CuCuratenie = SwitchCuratenie.IsToggled
        };

        bool succes = await _apiService.TrimiteRezervareAsync(rezervare);

        if (succes)
        {
            await DisplayAlert("Succes", "Rezervarea ta a fost înregistrată la hotel!", "OK");
            await Navigation.PushAsync(new ListaRezervariPage());
        }
        else
        {
            await DisplayAlert("Eroare", "Serverul a refuzat! Verifică dacă ID Client și ID Cameră CHIAR EXISTĂ pe site!", "OK");
        }
    }

    private async void OnVeziRezervariClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListaRezervariPage());
    }
}