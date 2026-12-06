using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IComparableExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<clsStudent> ClassA = new List<clsStudent>
            {
                new clsStudent(1, "Carlos", 28, 3.99),
                new clsStudent(2, "Cost", 38, 2.99),
                new clsStudent(3, "Cassio", 40, 0.99),
                new clsStudent(4, "Amanda", 20, 2.99),
                new clsStudent(5, "Aloha", 21, 2.50),
                new clsStudent(6, "john", 20, 1.58),
                new clsStudent(7, "Max", 25, 2.98),
            };

            ClassA.Sort();

            foreach (var Item in ClassA) 
            {
                Console.WriteLine(Item.ToString());
            }
            Console.ReadKey();
           
        }
    }
}
