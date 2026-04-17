using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using MauiApp10.DataBase;
using MauiApp10.Model;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;


namespace MauiApp10.ViewModel
{
    public class SaveClientDetails : INotifyPropertyChanged
    {
        //Access to the DB
        private readonly DBServices dBServices= new DBServices();

        //ObservableCollection
        
        public ObservableCollection<ClientDetails> ClientsDetails { get; set; } = new ObservableCollection<ClientDetails>();

        //Infor to save to the DB
        private string name;
        private string email;
        private string password;

        //Define them
        public string Name 
        {
            get => name;
            set 
            {
                name = value; OnPropertyChanged();
            }
        }
         public string Email 
        {
            get => email;
            set 
            {
                email = value; OnPropertyChanged();
            }
        }
        public string Password 
        { 
            get=> password;
            set 
            { 
                password = value; OnPropertyChanged();
            }
        }
        //the end of the db

        //Buttons
        public ICommand SaveCommand { get; }
        public ICommand SaveEditedCommand { get; }
        public ICommand SignInCommand { get; }
        public ICommand SignUpCommand { get; }
        public object MessagingCentre { get; private set; }

        //constructor
        public SaveClientDetails()
        {
            SaveCommand = new Command( async () => await saveMethod());
            SaveEditedCommand= new Command(async () => await saveEditedMethod());
            SignInCommand = new Command(async () => await SignInMethod());
            SignUpCommand = new Command(async () => await SignUpMethod());

            //To refresh
            //Load Client details
            LoadClientDetails();
        }

        private async Task SignUpMethod()
        {
            var clientDetails = await dBServices.GetClientDetails();
            ClientsDetails.Clear();

            foreach (var client in clientDetails)
            {
                ClientsDetails.Add(client);
            }
        }

        private async void LoadClientDetails()
        {
            var clientDetails = await dBServices.GetClientDetails();
            ClientsDetails.Clear();
            foreach (var client in clientDetails)
                ClientsDetails.Add(client);
        }

        private async Task SignInMethod()
        {
            throw new NotImplementedException();
        }

        private async Task saveEditedMethod()
        {
            throw new NotImplementedException();
        }

        private async Task saveMethod()
        {
            //Validate the fields(Create account)
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(Email))
            {
                if (Application.Current?.MainPage != null)
                    await Application.Current.MainPage.DisplayAlert("Validation", "Please fill in all fields", "OK");
                return;
            }

            else 
            { 
                //get client/info from the DB to check if it does exist
                var existingClient = await dBServices.GetClientDetails();

                //Check if the email exists in DB
                bool emailExists = existingClient.Any(x=> x.Email == Email);

                if (emailExists)
                {
                    if (Application.Current?.MainPage != null)
                        await Application.Current.MainPage.DisplayAlert("Validation", "Email already exists", "OK");
                    return;
                }

                //Create a new client record
                var newClient= new ClientDetails
                {
                    Name = Name,
                    Email = Email,
                    Password = Password
                };

                await dBServices.Create(newClient);
                ClientsDetails.Add(newClient);

                    if (Application.Current?.MainPage != null)
                        await Application.Current.MainPage.DisplayAlert("Success", "Client details saved successfully", "OK");
                return;
    
                    
            }
            // Clear the input fields
            //Name = string.Empty;
            //Email = string.Empty;
           // Password = string.Empty;
           OnPropertyChanged(nameof(Name));
           OnPropertyChanged(nameof(Password));
           OnPropertyChanged(nameof(Email));
        }

        protected void OnPropertyChanged([CallerMemberNameAttribute] string propertyName = null) 
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }




        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
