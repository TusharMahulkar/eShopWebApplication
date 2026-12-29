using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQLDataLayer.DataModel
{
    public class Class1
    {
        public const int a = 3;
        public readonly int k = 3;


        public Class1()
        {
            k = 10;
          
        }

        public void TEST()
        {
            Console.WriteLine($"K value is {k}");
           
        }
    }
}
