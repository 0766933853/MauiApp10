using MauiApp10.ViewModel;
using MauiApp10.Model;
using Microsoft.Maui.Controls;

namespace MauiApp10;

public partial class forgetpasssword : ContentPage
{
	public forgetpasssword()
	{
		InitializeComponent();
        BindingContext = new SaveClientDetails();
    }

	private void DissplayInformation_ItemTapped(object sender, ItemTappedEventArgs e)
	{
		if (e == null || e.Item == null)
			return;

		if (e.Item is ClientDetails client)
		{
			NameEntryField.Text = client.Name;
			EmailEntryField.Text = client.Email;
			PasswordEntryField.Text = client.Password;
		}

		if (sender is ListView list)
			list.SelectedItem = null;
	}
}