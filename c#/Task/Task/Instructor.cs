using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal abstract class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public Instructor(int id,string name,string email)
        {
            Id = id;
            Name = name;
            Email = email;
        }
    }
}
