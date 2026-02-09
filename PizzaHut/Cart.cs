using System;
using System.Collections.Generic;
using System.Text;
using PizzaHut.Buteegdehuun;

namespace PizzaHut;

public abstract class Cart
{
    //List<Product> products = new List<Product>();
    Dictionary<Product, int> productQuantities = new Dictionary<Product, int>();    
    public void AddProduct(Product product)
    {

        //if (productQuantities.ContainsKey(product))
        //{
        //    productQuantities[product]++;
        //}
        //else
        //{
        //    productQuantities.Add(product, 1);
        //}

        //same logic as above but more efficient
        if (!productQuantities.TryAdd(product, 1))
            productQuantities[product]++;
    }

    public void RemoveProduct(Product product)
    {
        productQuantities.Remove(product);
    }
    public long TotalPrice
    {
        get
        {
            long total = 0;
            foreach (var item in productQuantities)
            {
                total += item.Key.Price * item.Value;
            }
            return total;
        }
    }
    public List<Product> GetProducts()
    {
        return productQuantities.Keys.ToList();
    }
}
