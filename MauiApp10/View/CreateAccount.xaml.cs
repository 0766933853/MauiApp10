using MauiApp10.ViewModel;

namespace MauiApp10.View;

public partial class CreateAccount : ContentPage
{
	public CreateAccount()
	{
		InitializeComponent();
        BindingContext = new SaveClientDetails();
    }
}