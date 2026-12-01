using AllianceMobileApp.ViewModel;

namespace AllianceMobileApp.Views;

public partial class BarcodeScanIn : ContentPage
{
	public BarcodeScanIn(BarcodeScanInViewModel barcodeScanInViewModel)
	{
		InitializeComponent();
		BindingContext = barcodeScanInViewModel;
	}
}