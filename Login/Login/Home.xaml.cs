using Api.Models;
using System.Text.Json;

namespace Login;

public partial class Home : ContentPage
{
	User usuarioLogado;
	public Home(User user)
	{
		InitializeComponent();
		this.usuarioLogado = user;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarUsuario(usuarioLogado.Id);
    }
    private async Task CarregarUsuario(long id)
    {
		try
		{
			HttpClient client = new HttpClient();
			var res = await client.GetAsync($"http://10.0.2.2:5123/api/user/lista/{id}");
			if (res.IsSuccessStatusCode)
			{
				var json = await res.Content.ReadAsStringAsync();
                var dados = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                listaItens.ItemsSource = dados;
			}
		}
		catch (Exception ex) {
			await DisplayAlert("Erro", ex.Message, "Ok");
		}
    }
}