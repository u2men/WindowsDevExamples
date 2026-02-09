using System;
using System.Collections.Generic;
using System.Text;
using KingPizza.Baraa;
namespace KFCMongolia.Baraa;

public class Cart
{
        public Dictionary<Product, int> ProductQuantities { get; set; } = new Dictionary<Product, int>();

        public void AddProduct(Product product, int quantity)
        {
        //if (ProductQuantities.ContainsKey(product))
        //{
        //    ProductQuantities[product] += quantity;
        //}
        //else
        //{
        //    ProductQuantities[product] = quantity;
        //}

        //same code as above but more efficient
        if (!ProductQuantities.TryAdd(product, quantity))
                ProductQuantities[product] += quantity;
        
        }

        public void RemoveProduct(Product product)
        {
            ProductQuantities.Remove(product);
        }

        public int GetTotalItems()
        {
            int total = 0;
            foreach (var quantity in ProductQuantities.Values)
            {
                total += quantity;
            }
            return total;
        }   
        
    public uint GetTotalPrice()
    {
        uint totalPrice = 0;
        foreach (var item in ProductQuantities)
        {
            totalPrice += (uint)(item.Key.Price * item.Value);
        }
        return totalPrice;
    }
}
