using System;

namespace ComputerApp;

public partial class ProductDetailPage : ContentPage
{
    Product product;

    public ProductDetailPage(Product p)
    {
        InitializeComponent();
        product = p;
        BindingContext = product;
    }

    private async void OnAddToCartClicked(object sender, EventArgs e)
    {
        if (product is null)
        {
            await DisplayAlert("Error", "Product not available", "OK");
            return;
        }

        Cart.AddProduct(product);

        await DisplayAlert("Cart", "Product added to cart", "OK");
    }
}