using PizzaHut.Buteegdehuun;

namespace PizzaHut;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        List<Drink> drinks = new List<Drink>();
        List<Nemelt> nemelts = new List<Nemelt>();
        
        List<Product> products = new List<Product>();

        Drink pepsi = new() {
            Id=1, 
            Category = "Soda", 
            Name = "Pepsi", 
            Description = "Refreshing cola drink", 
            Price = 150, 
            ImageUrl = "https://example.com/pepsi.jpg" 
        };

        Nemelt nemelt = new()
        {
            Id = 2,
            Category = "Dessert",
            Name = "Chocolate Cake",
            Description = "Rich and moist chocolate cake",
            Price = 350,
            ImageUrl = "https://example.com/chocolate_cake.jpg"
        };
        products.Add(pepsi);
        products.Add(nemelt);
        nemelts.Add(nemelt);




        var sags = new Sags();
        sags.AddProduct(pepsi);
        sags.AddProduct(nemelt);
        sags.AddProduct(nemelt);


        Console.WriteLine($"Total Price: {sags.TotalPrice}");
        Console.WriteLine($"Discounted Price: {sags.DiscountedPrice(sags)}");
    }

}
