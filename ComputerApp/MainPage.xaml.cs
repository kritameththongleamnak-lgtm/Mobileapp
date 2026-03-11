using System.Collections.Generic;

namespace ComputerApp;

public partial class MainPage : ContentPage
{
    List<Product> products = new List<Product>()
    {
        new Product
        {
            Name = "Gaming PC",
            Price = 45000,
            Image = "gamingpc.png"
        },

        new Product
        {
            Name = "Office PC",
            Price = 18000,
            Image = "officepc.png"
        },

        new Product
        {
            Name = "Laptop",
            Price = 32000,
            Image = "laptop.png"
        },

        new Product
        {
            Name = "MacBook",
            Price = 52000,
            Image = "macbook.png"
        }
    };

    public MainPage()
    {
        InitializeComponent();
        ProductList.ItemsSource = products;
    }

    private async void OnViewDetailClicked(object sender, EventArgs e)
    {
        if (sender is not Button button)
            return;

        if (button.BindingContext is not Product product)
            return;

        if (Navigation is null)
            return;

        await Navigation.PushAsync(new ProductDetailPage(product));
    }
}