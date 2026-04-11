using System;
using System.Threading.Tasks;
using OneTapApp.Services;

namespace OneTapApp;

public partial class MainPage : ContentPage
{
    readonly IApiService _apiService;
    readonly ILabelsService _labelsService;
    List<LabelEntity> _labels = new();

    // IApiService is provided by DI
    public MainPage(IApiService apiService, ILabelsService labelsService)
    {
        _apiService = apiService;
        _labelsService = labelsService;
        InitializeComponent();
        _labels = _labelsService.GetAllAsync().GetAwaiter().GetResult();
        RefreshButtons();
        LabelsCollection.ItemsSource = _labels;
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
            await DisplayAlertAsync("Sent", $"Posted '{label}'", "OK");
        }

        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    void RefreshButtons()
    {
        ButtonsContainer.Children.Clear();
        foreach (var label in _labels)
        {
            var btn = new Button { Text = label.Text, HorizontalOptions = LayoutOptions.Fill };
            btn.Clicked += async (_, _) => await OnButtonClicked(label.Text);
            ButtonsContainer.Add(btn);
        }
    }

    async void OnAddLabelClicked(object sender, EventArgs e)
    {
        var text = NewLabelEntry.Text?.Trim();
        if (string.IsNullOrEmpty(text)) return;
        var added = await _labelsService.AddLabelAsync(text);
        _labels.Add(added);
        LabelsCollection.ItemsSource = null;
        LabelsCollection.ItemsSource = _labels;
        RefreshButtons();
        NewLabelEntry.Text = string.Empty;
    }

    async void OnRemoveLabelClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is LabelEntity label)
        {
            await _labelsService.RemoveLabelAsync(label.Id);
            _labels.RemoveAll(l => l.Id == label.Id);
            LabelsCollection.ItemsSource = null;
            LabelsCollection.ItemsSource = _labels;
            RefreshButtons();
        }
    }

    async void OnSaveLabelClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is LabelEntity label)
        {
            // find entry in visual tree to get updated text
            if (btn.Parent is HorizontalStackLayout h && h.Children[0] is Entry entry)
            {
                var newText = entry.Text?.Trim() ?? string.Empty;
                await _labelsService.UpdateLabelAsync(label.Id, newText);
                var idx = _labels.FindIndex(l => l.Id == label.Id);
                if (idx >= 0) _labels[idx].Text = newText;
                LabelsCollection.ItemsSource = null;
                LabelsCollection.ItemsSource = _labels;
                RefreshButtons();
            }
        }
    }

    async void OnMoveUpClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is LabelEntity label)
        {
            var idx = _labels.FindIndex(l => l.Id == label.Id);
            if (idx > 0)
            {
                var tmp = _labels[idx - 1];
                _labels[idx - 1] = _labels[idx];
                _labels[idx] = tmp;
                await _labelsService.ReorderAsync(_labels.Select(l => l.Id).ToList());
                LabelsCollection.ItemsSource = null;
                LabelsCollection.ItemsSource = _labels;
                RefreshButtons();
            }
        }
    }

    async void OnMoveDownClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is LabelEntity label)
        {
            var idx = _labels.FindIndex(l => l.Id == label.Id);
            if (idx >= 0 && idx < _labels.Count - 1)
            {
                var tmp = _labels[idx + 1];
                _labels[idx + 1] = _labels[idx];
                _labels[idx] = tmp;
                await _labelsService.ReorderAsync(_labels.Select(l => l.Id).ToList());
                LabelsCollection.ItemsSource = null;
                LabelsCollection.ItemsSource = _labels;
                RefreshButtons();
            }
        }
    }
}
