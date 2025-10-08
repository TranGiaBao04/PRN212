using Baor.StudentManager.AutoProperty.Entities;

namespace Baor.StudentManager.AutoProperty
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Student an = new Student();
            an.Id = "SE1";
            an.Name = "An Nguyễn";

            Student binh = new Student() { Id = "SE2", Name = "Bình Lê", Yob = 2004, Gpa = 8.7 };
            Console.WriteLine(an.ToString());
            Console.WriteLine(binh);// gọi thầm tên em ToString

            Student cuong = new Student(gpa: 8.8, yob: 2004, id: "SE3", name: "Cường Võ"); // NAMED-ARGUMENT; TERMINOLOGY
            Console.WriteLine(cuong);
        }
    }
}
