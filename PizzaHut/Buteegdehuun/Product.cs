using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaHut.Buteegdehuun;

public abstract class Product
{
    public required virtual uint Id { get; set;}
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Category { get; set; }
    public required uint Price { get; set; }
    public required string ImageUrl { get; set; }

}

