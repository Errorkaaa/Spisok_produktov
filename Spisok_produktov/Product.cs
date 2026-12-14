using System;
using System.Collections.Generic;
using System.Text;

namespace Spisok_produktov
{
    internal class Product
    {

        public string Name { get; private set; }
        public decimal Price { get; private set; }

        public int Quantity { get;  set; }

        public decimal Total => Price * Quantity;

        public Product(string name, decimal price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }


    }
}
