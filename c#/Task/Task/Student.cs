using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal class Student: IPrintable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public decimal Grade { get; set; }

        public List<Courses> Courses { get; set; }

        public Student(int id,string name,string email,decimal grade,List<Courses> courses)
        {
            Id=id;
            Name=name;
            Email=email;
            Grade=grade;
            Courses = courses;
        }
        public void Print()
        {
            Console.WriteLine($"Id : {Id}, Name : {Name}, Email : {Email}, Grade : {Grade}");
            foreach (Courses item in Courses)
            {
                Console.Write($"Course : ");
                item.Print();
            }
        }
    }
}
