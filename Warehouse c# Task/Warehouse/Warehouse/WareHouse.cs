using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse
{
    internal class WareHouse: ICollection<Product>
    {
        public string Name { get; set; }
        public string  Location { get; set; }
        public string Branch { get; set; }
        Product[] Products;

        private int count;
        private int capacity;
        public int Capacity=> capacity;
        public int Count => count;

        public bool IsReadOnly => false;

        public WareHouse(string name, string location,string branch, int _capacity = 4)
        {
            this.Name = name;
            this.Location = location;
            this.Branch = branch;
            capacity = _capacity;
            count = 0;
            Products = new Product[capacity];
        }

        public void Add(Product item)
        {
            if (count < capacity)
            {
                Products[count] = item;
            }
            else
            {
                AddWithResize(item);
            }
            count++;
        }

        public void Clear()
        {
            Array.Clear(Products);
            count = 0;
        }

        public bool Contains(Product item)
        {
            if (count ==0) {  
                return false; 
            }
            for(int i= 0;i<count;i++)
            {
                if (Products[i].id == item.id)
                {
                    return true;
                }
            }
            return false;
        }

        public void CopyTo(Product[] array, int arrayIndex)
        {
            if((array.Length- arrayIndex) >= count)
            {
                Array.Copy(Products, 0, array, arrayIndex, count);
            }
            else
            {
                Console.WriteLine("Cant copy because of the size");
            }
        }

        public bool Remove(Product item)
        {
            if (count == 0)
            {
                return false;
            }
            for(int i=0;i<count;i++)
            {
                if (Products[i].id == item.id)
                {
                    if(i < count - 1)
                    {
                        Array.Copy(Products, i + 1, Products, i, count - i - 1);
                    }
                    count--;
                    Products[count] = null;
                    return true;
                }
            }
            return false;
        }

        private void AddWithResize(Product item)
        {
            capacity = capacity * 2;
            Product[] NewProducts =new Product[capacity];
            Array.Copy(Products,NewProducts,Products.Length);
            Products = NewProducts;
            Products[count] = item;
        }
        public IEnumerator<Product> GetEnumerator()
        {
            return new WarehHouseEnumeratorcs(Products,count);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
