using HotelApp.Mobile.Models;
using HotelApp.Mobile.Services;

namespace HotelApp.Mobile;

public partial class EditareRezervarePage : ContentPage
{
    private ApiService _apiService;
    private Rezervare _rezervareDeEditat;

    public EditareRezervarePage(Rezervare rezervare)
    {
        InitializeComponent();
        _apiService = new ApiService();
        _rezervareDeEditat = rezervare;

        PickerCheckIn.Date = rezervare.DataCheckIn;
        PickerCheckOut.Date = rezervare.DataCheckOut;
        SwitchMicDejun.IsToggled = rezervare.CuMicDejun;
        SwitchCuratenie.IsToggled = rezervare.CuCuratenie;
    }

    private async void OnSalveazaClicked(object sender, EventArgs e)
    {
        if (PickerCheckOut.Date <= PickerCheckIn.Date)
        {
            await DisplayAlert("Eroare", "Data de Check-out trebuie să fie după data de Check-in!", "OK");
            return;
        }

        _rezervareDeEditat.DataCheckIn = PickerCheckIn.Date;
        _rezervareDeEditat.DataCheckOut = PickerCheckOut.Date;
        _rezervareDeEditat.CuMicDejun = SwitchMicDejun.IsToggled;
        _rezervareDeEditat.CuCuratenie = SwitchCuratenie.IsToggled;

        bool succes = await _apiService.ModificaRezervareAsync(_rezervareDeEditat);

        if (succes)
        {
            await DisplayAlert("Succes", "Rezervarea a fost actualizată!", "OK");
            await Navigation.PopAsync(); 
        }
        else
        {
            await DisplayAlert("Eroare", "Nu s-a putut salva!", "OK");
        }
    }
}