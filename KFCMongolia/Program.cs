using KFCMongolia.Baraa;

namespace KFCMongolia;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Drink coke = new()
        {
            Id = 12,
            Name = "Coca-cola",
            Price = 2500
        };
        
        Drink bonAqua = new()
            {
            Id = 13,
            Name = "BonAqua",
            Price = 2000
        };

        Chicken spicyChickenDrum=new()
        {
            Id = 14,
            Name = "Spicy Chicken Drum",
            Price = 5000,
            IsSpicy = true
        };
        Basket cart = new();
        cart.AddProduct(coke, 1);
        cart.AddProduct(bonAqua, 2);
        cart.AddProduct(spicyChickenDrum, 3);

        Console.WriteLine($"Total items in cart: {cart.GetTotalItems()}");
        Console.WriteLine($"Total price of cart: {cart.GetTotalPrice()}");
    }
}
