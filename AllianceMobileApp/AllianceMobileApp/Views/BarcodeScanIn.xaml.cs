using AllianceMobileApp.Model;
using AllianceMobileApp.Utility;
using AllianceMobileApp.ViewModel;
using Refit;
using System.Runtime.CompilerServices;
using ZXing.Net.Maui;

namespace AllianceMobileApp.Views;

public partial class BarcodeScanIn : ContentPage
{
    private readonly IInventoryService _inventoryAPI = RestService.ForGenerated<IInventoryService>("https://localhost:7170/", GetItemResponseCONTEXT.Default);

    private GetItemResponseModel response;
    private Item item;
    public Item Item
    {
        get => item;
        set
        {
            if(item != value)
            {
                item = value;
                OnPropertyChanged("Item");
                
            }
        }
    }

    public BarcodeScanIn(BarcodeScanInViewModel barcodeScanInViewModel)
    {
        InitializeComponent();
        barcodeView.Options = new BarcodeReaderOptions
        {
            Formats = BarcodeFormat.Aztec,
            AutoRotate = true,
            Multiple = false,
            DelayBetweenAnalyzingFrames = 300,
            DelayBetweenContinuousScans = 1000,
            CameraResolutionSelector = SelectCameraResolution
        };
        BindingContext = barcodeScanInViewModel;
    }

    static CameraResolution SelectCameraResolution(IReadOnlyList<CameraResolution> resolutions)
    {
        if (resolutions.Count == 0)
        {
            return new CameraResolution(640, 480);
        }
        return resolutions
            .OrderBy(resolution => Math.Abs((resolution.Width * resolution.Height) - (1280 * 720)))
            .ThenBy(resolution => Math.Abs(resolution.Width - 1280) + Math.Abs(resolution.Height - 720))
            .First();
    }
    protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        barcodeView.IsDetecting = true;
    }

    protected override void OnDisappearing()
    {
        barcodeView.IsDetecting = false;
        barcodeView.IsTorchOn = false;
        base.OnDisappearing();
    }

    private async void BarcodeDetected(object sender, BarcodeDetectionEventArgs e)
    {
        int serial;
        foreach (var barcode in e.Results)
        {

            var first = e.Results?.FirstOrDefault();
            if (first != null)
            {
                try
                {
                    serial = Convert.ToInt32(first.Value);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    return;
                }
                    response = await _inventoryAPI.GetItem(serial);
                if (response != null)
                {
                    item = response.Item;
                    //Some sort of Notif to User.
                }
            }
        }
    }
    private async Task GoToDetailsAsync(Item item, CancellationToken cancellationToken = default)
    {
        Dictionary<string, object> query = new()
            {
                {nameof(Item), item}
            };
        await Shell.Current.GoToAsync($"///ItemDetails", query);
    }

}

