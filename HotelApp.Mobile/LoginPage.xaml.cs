using HotelApp.Mobile.Services;

namespace HotelApp.Mobile;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnAdminClicked(object sender, EventArgs e)
    {
        string parolaIntrodusa = await DisplayPromptAsync("Autentificare", "Te rog introdu parola de Administrator:", "Login", "Anulează");

        if (string.IsNullOrEmpty(parolaIntrodusa))
        {
            return; 
        }

        if (parolaIntrodusa == "admin123")
        {
            await Navigation.PushAsync(new MainPage(new ApiService()));
        }
        else
        {
            await DisplayAlert("Acces Respins", "Parola introdusă este incorectă!", "OK");
        }
    }

    private async void OnClientClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ClientPage());
    }
}