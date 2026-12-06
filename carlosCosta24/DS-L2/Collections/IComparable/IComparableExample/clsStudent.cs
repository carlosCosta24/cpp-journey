using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IComparableExample
{
    public class clsStudent : IComparable<clsStudent>
    {
        public int ID { get; set; }
        public string Name { get; set; }    
        public int Age { get; set; }
        public double GPA { get; set; }

        public clsStudent(int id, string name, int age, double gpa) 
        {
            this.ID = id;
            this.Name = name;
            this.Age = age;
            this.GPA = gpa;
        }

        public int CompareTo(clsStudent Item) 
        {
            if (Item == null) 
            {
                return 1;
            }
            return this.Age.CompareTo(Item.Age);
        }

        public override string ToString()
        {
            return $"Name: {this.Name}, Age: {this.Age}.";
        }
    }
}
