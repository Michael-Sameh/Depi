using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse
{
    internal class WarehHouseEnumeratorcs : IEnumerator<Product>
    {
        private Product[] products;
        private int position;
        private int count;

        public WarehHouseEnumeratorcs(Product[] products, int count)
        {
            this.products = products;
            this.position = -1;
            this.count = count;
        }

        public Product Current => products[position];

        object IEnumerator.Current => Current;

        public void Dispose()
        {
            
        }

        public bool MoveNext()
        {
            position++;
            if (position < count)
            {
                return true;
            }else
            {
                return false;
            }
        }

        public void Reset()
        {
           position = -1;
        }
    }
}
