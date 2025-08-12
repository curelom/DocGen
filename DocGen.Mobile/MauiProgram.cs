using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;
using CommunityToolkit.Maui;

namespace DocGen.Mobile;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		// Register Syncfusion license (replace with your actual key)
		Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Mgo+DSMBMAY9C3t3VVhhQlJDfV5AQmBIYVp/TGpJfl96cVxMZVVBJAtUQF1hTH5bd0RjWH9bc3NXRWhfWkd2;Mzk4NjYzMUAzMzMwMmUzMDJlMzAzYjMzMzAzYlZvZlNBTVgzaFA0TkpKbzBoUmc2Z3hPbEVzemI5d09aODJIWFJpazc5Wms9;Mzk4NjYzMkAzMzMwMmUzMDJlMzAzYjMzMzAzYlp3MkN5dWlIZ2UvcndXNHBVQklsQmJDdHZYRFpxdk84eVhQRWw4RU9SNFk9");

		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			})
			.ConfigureSyncfusionCore()
			.UseMauiCommunityToolkit();

		builder.Services.AddMauiBlazorWebView();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
