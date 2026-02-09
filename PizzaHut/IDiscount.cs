using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaHut;

public interface IDiscount
{
    long DiscountedPrice(Cart cart);
    long ApplyDiscount(Cart cart);
}
