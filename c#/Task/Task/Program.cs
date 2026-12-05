namespace Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Instructor Fullinstructor = new FullTimeInstructor(313, "Remon", "Remon@gmail.com", 3000, 50);
            Instructor Partinstructor = new PartTimeInstructor(156, "bishoy", "bishoy@gmail.com", 50, 5.5m);


            Console.WriteLine("===================================================All Info=================================");
            List<Courses> courses = new List<Courses> { new Courses(1, "Physics", "Classical Physics"),
            new Courses(2, "Physics", "Quantum Physics"),
            new Courses(3, "Mathematics", "Calculus"),
            new Courses(4, "Mathematics", "Linear Algebra"),
            new Courses(5, "Computer Science", "Data Structures"),
            new Courses(6, "Computer Science", "Algorithms"),
            new Courses(7, "Chemistry", "Organic Chemistry"),
            new Courses(8, "Biology", "Cell Biology"),
            new Courses(9, "Engineering", "Thermodynamics"),
            new Courses(10, "Engineering", "Electrical Circuits") };
           List<IPrintable> printables = new List<IPrintable> { 
           new Student(123,"Michael","mimial@gmail.com",3.45m,courses),
           new BranchManager(156,"justin","justin@gmail.com",new DateTime(2026,8,13),Fullinstructor),
           new FullTimeInstructor(172,"Mark","mark@gmail.com",3000,50),
           new PartTimeInstructor(135,"Jack","jack@gmail.com",30,33.3m)
           };
            foreach (IPrintable item in printables)
            {
                    item.Print();
            }
            Console.WriteLine("========================================Managers=========================================");
            
            List<Manager> managers = new List<Manager> { new DepartmentManager(153,"Fady","fady@gmail.com",new DateTime(2026,11,9), Fullinstructor),new BranchManager(4165,"Oncy","oncy@gmail.com",DateTime.Now, Partinstructor) };
            foreach (Manager manager in managers)
            {
                manager.EvaluateInstructor(90);
            }
            Console.WriteLine("=======================================Students Info===============================");
            List<Student> students = new List<Student> {
                new Student(124, "Ahmed", "ahmed@gmail.com", 3.20m, courses),
                new Student(125, "Omar", "omar@gmail.com", 3.75m, courses),
                new Student(126, "Youssef", "youssef@gmail.com", 2.95m, courses),
                new Student(127, "Karim", "karim@gmail.com", 3.60m, courses),
                new Student(128, "Ali", "ali@gmail.com", 3.10m, courses)
            };
            foreach (Student student in students)
            {
                student.Print();
            }
        }
    }
}
