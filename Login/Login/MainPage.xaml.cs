

using Api.Models;
using System.Text;
using System.Text.Json;

namespace Login
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private async void btnLogin_Clicked(object sender, EventArgs e)
        {
            var user = new User();
            user.Username = txtUsername.Text;
            user.Password = txtPassword.Text;

            try
            {
                HttpClient client = new HttpClient();
                string url = "http://10.0.2.2:5123/api/user/login";
                string json = JsonSerializer.Serialize(user);

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var res = await client.PostAsync(url, content);

                if (res.IsSuccessStatusCode)
                {
                    var responseBody = await res.Content.ReadAsStringAsync();
                    var userLogado = JsonSerializer.Deserialize<User>(responseBody,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                    await DisplayAlert("Sucesso","Seja Bem-Vindo", "Ok");
                    await Navigation.PushAsync(new Home(userLogado));
                }
                else
                {
                    await DisplayAlert("Erro", "Usuário ou senha inválidos", "Ok");
                    return;
                }
            }
            catch (Exception ex) {
                await DisplayAlert("Erro", ex.Message, "Ok");
                return;
            
            }


            
        }
    }
}
