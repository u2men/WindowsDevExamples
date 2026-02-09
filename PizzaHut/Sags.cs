using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaHut;

public class Sags:Cart, IDiscount
{
    public long ApplyDiscount(Cart cart) => throw new NotImplementedException();

    public long DiscountedPrice(Cart cart)
    {
        // Implement your discount logic here
        return cart.TotalPrice - (cart.TotalPrice * 10 / 100); // Example: 10% discount
    }


}
