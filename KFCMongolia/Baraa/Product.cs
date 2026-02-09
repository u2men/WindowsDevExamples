using System;
using System.Collections.Generic;
using System.Text;

namespace KFCMongolia.Baraa;

public abstract class Product
{
     public required ushort Id {get; set;}
    //public int Id {get; init;}
    public required string Name { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public int Price { get; set;
    }
}
