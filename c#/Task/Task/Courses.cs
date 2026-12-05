using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Task
{
    internal class Courses:IPrintable
    {
        public int Id {  get; set; }
        public string Title { get; set; }
        public string Topic { get; set; }

        public Courses(int id,string title, string topic)
        {
            Id = id;
            Title = title;
            Topic = topic;
        }
        public void Print()
        {
            Console.WriteLine($"Id : {Id}, Title : {Title}, Topic : {Topic}");
        }
    }
}
