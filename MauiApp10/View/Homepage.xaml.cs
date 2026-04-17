using MauiApp10.ViewModel;

namespace MauiApp10;

public partial class Homepage : ContentPage
{
	public Homepage()
	{
		InitializeComponent();
        BindingContext = new SaveClientDetails();
    }
}