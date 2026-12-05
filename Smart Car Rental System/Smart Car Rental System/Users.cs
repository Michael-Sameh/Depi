using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ValidationHelper;

namespace Smart_Car_Rental_System
{
    internal abstract class Users
    {
        public string Id { get; set; }
        public  string Name { get; set; }
        public string phone;
        public string Phone {
            get => phone;
            set
            {
                if (Validate.Phone(value))
                    phone = value;
                else
                    throw new Exception("Phone must contain at least one digit");
            }
        }
        public string email;
        public string Email
        {
            get => email; set
            {
                if (value.Length == 0)
                    email = "N/A";
                else if (Validate.email(value))
                    email = value;
                else
                    throw new Exception("Invalid Email Format Must contain '@' and '.'.");
            }
        }

        public Users(string name ,string phone ,string email)
        {
            Name=name;
            Phone=phone;
            Email=email;
        }


        public static void AllUsers(List<Customer>customers)
        {
            if (customers.Count > 0)
            {
                foreach (var item in customers)
                {

                    Console.WriteLine(item);

                }
            }
            else
            {
                Console.WriteLine("There Is No Customers");
            }
        }
    }
}
