using System.Collections.Generic;

namespace ComputerApp
{
    public static class Cart
    {
        public static List<Product> Items = new List<Product>();

        public static void AddProduct(Product product)
        {
            Items.Add(product);
        }
    }
}