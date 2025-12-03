using HorjElisabettaLab7;
using HorjElisabettaLab7.Models;
using Plugin.LocalNotification;

namespace HorjElisabettaLab7;

public partial class ShopPage : ContentPage
{
	public ShopPage()
	{
		InitializeComponent();
	}
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }
    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Adress;
        var locations = await Geocoding.GetLocationsAsync(address);

        var options = new MapLaunchOptions { Name = "Magazinul meu preferat" };

        var shoplocation = locations?.FirstOrDefault();

        var myLocation = await Geolocation.GetLocationAsync();

        // Alternativ pentru Windows Machine:
        // var shoplocation = new Location(46.7492379, 23.5745597);

        var distance = myLocation.CalculateDistance(shoplocation, DistanceUnits.Kilometers);

        if (distance < 5)
        {
            var request = new NotificationRequest
            {
                Title = "Ai de fãcut cumpãrãturi în apropiere!",
                Description = address,
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = DateTime.Now.AddSeconds(1)
                }
            };
            LocalNotificationCenter.Current.Show(request);
        }

        await Map.OpenAsync(shoplocation, options);
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        if (shop.ID == 0)
        {
            await DisplayAlert("Error", "You cannot delete a shop that was not saved yet.", "OK");
            return;
        }

        bool answer = await DisplayAlert("Confirm",
                                         "Are you sure you want to delete this shop?",
                                         "Yes", "No");

        if (answer)
        {
            await App.Database.DeleteShopAsync(shop);
            await Navigation.PopAsync();
        }
    }

}