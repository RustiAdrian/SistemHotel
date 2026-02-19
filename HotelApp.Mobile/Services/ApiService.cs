using System.Text.Json;
using HotelApp.Mobile.Models;

namespace HotelApp.Mobile.Services
{
    public class ApiService
    {
        HttpClient _client;
        JsonSerializerOptions _serializerOptions;

        public string BaseAddress = DeviceInfo.Platform == DevicePlatform.Android
            ? "https://10.0.2.2:7014"
            : "https://localhost:7014";

        public ApiService()
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

            _client = new HttpClient(handler);
            _serializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }


        public async Task<List<Camera>> GetCamereAsync()
        {
            string url = $"{BaseAddress}/api/ApiCamere";
            HttpResponseMessage response = await _client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Camera>>(content, _serializerOptions);
            }

            throw new Exception($"Serverul a refuzat conexiunea. Status: {response.StatusCode}");
        }

        public async Task<bool> AdaugaCameraAsync(string numar, int etaj, int tipId)
        {
            try
            {
                var cameraNoua = new Camera { NumarCamera = numar, Etaj = etaj, TipCameraId = tipId };
                string json = JsonSerializer.Serialize(cameraNoua, _serializerOptions);
                StringContent content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                string url = $"{BaseAddress}/api/ApiCamere";
                HttpResponseMessage response = await _client.PostAsync(url, content);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare la adăugare: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> StergeCameraAsync(int id)
        {
            try
            {
                string url = $"{BaseAddress}/api/ApiCamere/{id}";
                HttpResponseMessage response = await _client.DeleteAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare la ștergere: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ModificaCameraAsync(Camera camera)
        {
            try
            {
                string json = JsonSerializer.Serialize(camera, _serializerOptions);
                StringContent content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                string url = $"{BaseAddress}/api/ApiCamere/{camera.ID}";
                HttpResponseMessage response = await _client.PutAsync(url, content);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare la modificare: {ex.Message}");
                return false;
            }
        }


        public async Task<bool> TrimiteRezervareAsync(Rezervare rezervare)
        {
            try
            {
                string json = JsonSerializer.Serialize(rezervare, _serializerOptions);
                StringContent content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                string url = $"{BaseAddress}/api/ApiRezervari";
                HttpResponseMessage response = await _client.PostAsync(url, content);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare la trimitere rezervare: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Rezervare>> GetRezervariAsync()
        {
            try
            {
                string url = $"{BaseAddress}/api/ApiRezervari";
                HttpResponseMessage response = await _client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Rezervare>>(content, _serializerOptions);
                }
                return new List<Rezervare>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare la aducere rezervări: {ex.Message}");
                return new List<Rezervare>();
            }
        }

        public async Task<bool> StergeRezervareAsync(int id)
        {
            try
            {
                string url = $"{BaseAddress}/api/ApiRezervari/{id}";
                HttpResponseMessage response = await _client.DeleteAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare la ștergere rezervare: {ex.Message}");
                return false;
            }
        }
        public async Task<bool> ModificaRezervareAsync(Rezervare rezervare)
        {
            try
            {
                string json = JsonSerializer.Serialize(rezervare, _serializerOptions);
                StringContent content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                string url = $"{BaseAddress}/api/ApiRezervari/{rezervare.ID}";
                HttpResponseMessage response = await _client.PutAsync(url, content);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare la modificare rezervare: {ex.Message}");
                return false;
            }
        }
    }
}