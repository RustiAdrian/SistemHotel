using HotelApp.Mobile.Services;
using HotelApp.Mobile.Models;

namespace HotelApp.Mobile;

public partial class ListaCamerePage : ContentPage
{
    private ApiService _apiService;

    public ListaCamerePage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            var camere = await _apiService.GetCamereAsync();
            ListaCamereCollectionView.ItemsSource = camere;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", "Nu am putut aduce camerele: " + ex.Message, "OK");
        }
    }

    private async void OnStergeCameraClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var camera = (Camera)button.CommandParameter;

        bool raspuns = await DisplayAlert("Confirmare", $"Ești sigur că vrei să ștergi camera {camera.NumarCamera}?", "Da", "Nu");

        if (raspuns)
        {
            bool succes = await _apiService.StergeCameraAsync(camera.ID);

            if (succes)
            {
                await DisplayAlert("Succes", "Camera a fost ștearsă!", "OK");
                OnAppearing(); 
            }
            else
            {
                await DisplayAlert("Eroare", "Nu s-a putut șterge. Posibil ca această cameră să aibă deja rezervări făcute pe ea!", "OK");
            }
        }
    }

    private async void OnEditeazaCameraClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var camera = (Camera)button.CommandParameter;

        await Navigation.PushAsync(new EditareCameraPage(camera));
    }
}