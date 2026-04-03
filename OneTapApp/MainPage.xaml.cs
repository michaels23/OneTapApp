using System.Net.Http.Json;

namespace OneTapApp;

public partial class MainPage : ContentPage
{
	readonly ApiService _apiService = new();
	readonly string[] _labels = new[] { "Alpha", "Bravo", "Charlie", "Delta", "Echo" };

	public MainPage()
	{
		InitializeComponent();

		foreach (var label in _labels)
		{
			var btn = new Button { Text = label, HorizontalOptions = LayoutOptions.Fill };
			btn.Clicked += async (_, _) => await OnButtonClicked(label);
			ButtonsContainer.Add(btn);
		}
	}

	async Task OnButtonClicked(string label)
	{
		var payload = new
		{
			Label = label,
			Timestamp = DateTime.UtcNow.ToString("o")
		};

		try
		{
			await _apiService.PostAsync("/events", payload);
			await DisplayAlert("Sent", $"Posted '{label}'", "OK");
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", ex.Message, "OK");
		}
	}
}

internal class ApiService
{
	readonly HttpClient _http = new() { BaseAddress = new Uri("https://example.com") };

	public async Task PostAsync<T>(string relativeUrl, T payload)
	{
		var res = await _http.PostAsJsonAsync(relativeUrl, payload);
		res.EnsureSuccessStatusCode();
	}
}
