using System;
using System.Collections.Generic;
using System.Text;

namespace lab4
{
   interface IInventoryManager
    {
        void details();
    }

    class GroceryStock : IInventoryManager
    {
        public void details()
        {
            Console.WriteLine("Grocery stock details");
        }
    }

    class ElectronicStock : IInventoryManager
    {
        public void details()
        {
            Console.WriteLine("Electronic stock details");
        }
    }
}
