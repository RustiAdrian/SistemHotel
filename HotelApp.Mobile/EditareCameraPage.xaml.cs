using HotelApp.Mobile.Models;
using HotelApp.Mobile.Services;

namespace HotelApp.Mobile;

public partial class EditareCameraPage : ContentPage
{
    private ApiService _apiService;
    private Camera _cameraDeEditat;

    public EditareCameraPage(Camera camera)
    {
        InitializeComponent();
        _apiService = new ApiService();
        _cameraDeEditat = camera;

        EntryNumar.Text = camera.NumarCamera;
        EntryEtaj.Text = camera.Etaj.ToString();
        EntryTipId.Text = camera.TipCameraId.ToString();
    }

    private async void OnSalveazaClicked(object sender, EventArgs e)
    {
        _cameraDeEditat.NumarCamera = EntryNumar.Text;
        _cameraDeEditat.Etaj = int.Parse(EntryEtaj.Text);
        _cameraDeEditat.TipCameraId = int.Parse(EntryTipId.Text);

        bool succes = await _apiService.ModificaCameraAsync(_cameraDeEditat);

        if (succes)
        {
            await DisplayAlert("Succes", "Camera a fost actualizată cu succes!", "OK");
            await Navigation.PopAsync(); 
        }
        else
        {
            await DisplayAlert("Eroare", "Nu s-a putut salva modificarea!", "OK");
        }
    }
}