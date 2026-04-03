using One_Tap_App.Models;
using One_Tap_App.PageModels;

namespace One_Tap_App.Pages;

public partial class MainPage : ContentPage
{
	public MainPage(MainPageModel model)
	{
		InitializeComponent();
		BindingContext = model;
	}
}