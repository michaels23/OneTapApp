using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OneTapApp.Services;

namespace OneTapApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();

        // Load configuration from appsettings.json so services can use configured values
        var configBuilder = new ConfigurationBuilder()
			.SetBasePath(FileSystem.AppDataDirectory)
			.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

		builder.Configuration.AddConfiguration(configBuilder.Build());
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();

     // Register ApiService as a typed HttpClient-backed service and MainPage for DI
		var apiBase = builder.Configuration["Api:BaseAddress"] ?? "https://example.com";

		// Bind Api options and register
		builder.Services.Configure<OneTapApp.Services.ApiOptions>(builder.Configuration.GetSection("Api"));

        // Register ApiService manually so we can construct HttpClient from configuration without AddHttpClient
		builder.Services.AddSingleton<IApiService>(sp =>
		{
			var opts = sp.GetRequiredService<IOptions<OneTapApp.Services.ApiOptions>>().Value;
			var client = new HttpClient { BaseAddress = new Uri(apiBase) };
			var logger = sp.GetRequiredService<ILogger<ApiService>>();
			var outbox = sp.GetRequiredService<OutboxStore>();
			return new ApiService(client, logger, sp.GetRequiredService<IOptions<OneTapApp.Services.ApiOptions>>(), outbox);
		});

		builder.Services.AddTransient<MainPage>();

		// Outbox persistence and background processor

		var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "onetapapp_outbox.db");
        builder.Services.AddDbContext<OutboxDbContext>(opts => opts.UseSqlite($"Data Source={dbPath}"));
		builder.Services.AddSingleton<OutboxStore>();
		builder.Services.AddHostedService<OutboxProcessor>();

		// Labels service for configurable labels (backed by OutboxDbContext)
		builder.Services.AddSingleton<ILabelsService, LabelsService>();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
