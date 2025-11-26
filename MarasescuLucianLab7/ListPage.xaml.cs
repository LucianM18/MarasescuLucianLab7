using MarasescuLucianLab7.Models;


namespace MarasescuLucianLab7;

public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
       this.BindingContext)
        {
            BindingContext = new Product()
        });

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var shopl = (ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

    async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        var selected = listView.SelectedItem as Product;

        if (selected == null)
        {
            await DisplayAlert("Warning", "Please select an item to delete.", "OK");
            return;
        }

        // ?tergem din tabela ListProduct (leg?tura dintre list? ?i produs)
        var shopl = (ShopList)BindingContext;

        var lp = new ListProduct
        {
            ShopListID = shopl.ID,
            ProductID = selected.ID
        };

        await App.Database.DeleteListProductAsync(lp);

        // Reînc?rc?m lista curent?
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

}