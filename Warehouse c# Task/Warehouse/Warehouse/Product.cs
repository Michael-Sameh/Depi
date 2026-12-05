using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse
{
    internal class Product
    {
        public int id { get; set; }
        public string title { get; set; }
        public decimal price { get; set; }


        public Product(int id, string title, decimal price)
        {
            this.id = id;
            this.title = title;
            this.price = price;
        }
        public override string ToString()
        {
            return $"id: {id},title: {title}, price: {price}";
        }
    }
}
