using AllianceMobileApp.ViewModel;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Http;
using ZXing.Net.Maui.Controls;
using CommunityToolkit.Mvvm;
using AllianceMobileApp.Utility;
using CommunityToolkit.Maui;
using AllianceMobileApp.Views;

namespace AllianceMobileApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseBarcodeReader()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddTransient<AuthHandler>();
            builder.Services.AddHttpClient<Utility.IInventoryService, Utility.InventoryService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7170");
            });

            builder.Services.AddHttpClient<Utility.IInventoryService, Utility.InventoryService>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7170");
            }).AddHttpMessageHandler<AuthHandler>();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddTransient<Login>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddTransient<BarcodeScanIn>();
            builder.Services.AddTransient<BarcodeScanInViewModel>();
            builder.Services.AddTransient<ItemDetails>();
            builder.Services.AddTransient<ItemDetailsViewModel>();
            return builder.Build();
        }
    }
}
