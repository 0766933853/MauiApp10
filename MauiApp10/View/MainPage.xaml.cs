using MauiApp10.ViewModel;

namespace MauiApp10
{
    public partial class MainPage : ContentPage
    {
      

        public MainPage()
        {
            InitializeComponent();

            //Connecting our page to view model
            BindingContext = new SaveClientDetails();
           
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//forgetpassword");
        }

        private async void Button_Clicked_1(object sender, EventArgs e)
        {
            string email = EmailEntryField.Text;
            string password = PasswordEntryField.Text;

            //Validate
            if ( string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) 
            {
                await DisplayAlert("error", "Please enter both field", "OK");
            }
            else if (email == "ldil" && password == "2026")
            {
                await DisplayAlert("success", "Login successful", "Ok");

                //Clear the fields
                EmailEntryField.Text = "";
                PasswordEntryField.Text= "";

                //Navigate to the Home Page
                await Shell.Current.GoToAsync("//Homepage");
            }
            else
            {
                await DisplayAlert("error", "Invalid email or password", "Ok");
            }
        }

        private async void Button_Clicked_2(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//signup");
        }
        bool isPasswordHidden =true;
        private  async void ShowHidePassword_Clicked(object sender, EventArgs e)
        {
            //Flips the values
            isPasswordHidden = !isPasswordHidden;

            //Change the password visibility
            PasswordEntryField.IsPassword = isPasswordHidden;

            //Change the icons
            ShowHidePassword.Source = isPasswordHidden ? "closedpasswod.png" : "openpassword.png";
        }
    }
}
