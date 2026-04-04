using System;
using System.Threading.Tasks;
using OneTapApp.Services;

namespace OneTapApp;

public partial class MainPage : ContentPage
{
    readonly IApiService _apiService;
    readonly string[] _labels = new[] { "Alpha", "Bravo", "Charlie", "Delta", "Echo" };

    // IApiService is provided by DI
    public MainPage(IApiService apiService)
    {
        _apiService = apiService;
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
