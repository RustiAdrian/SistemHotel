using HotelApp.Mobile.Services;
using HotelApp.Mobile.Models;

namespace HotelApp.Mobile;

public partial class ListaRezervariPage : ContentPage
{
    private ApiService _apiService;
    private int _idCautat = 0; 

    public ListaRezervariPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_idCautat == 0)
        {
            string rezultat = await DisplayPromptAsync("Verificare Client", "Introdu ID-ul tău de Client pentru a vedea rezervările:", "OK", "Anulează", keyboard: Keyboard.Numeric);

            if (!string.IsNullOrWhiteSpace(rezultat) && int.TryParse(rezultat, out int id))
            {
                _idCautat = id;
                LoadRezervari(); 
            }
            else
            {
                await Navigation.PopAsync();
            }
        }
        else
        {
            LoadRezervari();
        }
    }

    private async void LoadRezervari()
    {
        var toateRezervarile = await _apiService.GetRezervariAsync();

        var rezervarileLui = toateRezervarile.Where(r => r.ClientID == _idCautat).ToList();

        if (rezervarileLui.Count == 0)
        {
            await DisplayAlert("Info", $"Nu s-a găsit nicio rezervare pentru Clientul cu ID-ul {_idCautat}.", "OK");
        }

        RezervariCollectionView.ItemsSource = rezervarileLui;
    }

    private async void OnAnuleazaClicked(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        var rez = (Rezervare)btn.CommandParameter;

        bool confirm = await DisplayAlert("Anulare", "Sigur vrei să anulezi rezervarea ta?", "Da", "Nu");
        if (confirm)
        {
            bool succes = await _apiService.StergeRezervareAsync(rez.ID);

            if (succes)
            {
                await DisplayAlert("Succes", "Rezervarea a fost anulată!", "OK");
                LoadRezervari(); 
            }
            else
            {
                await DisplayAlert("Eroare", "Nu am putut anula rezervarea.", "OK");
            }
        }
    }
    private async void OnEditeazaClicked(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        var rez = (Rezervare)btn.CommandParameter;
        await Navigation.PushAsync(new EditareRezervarePage(rez));
    }
}