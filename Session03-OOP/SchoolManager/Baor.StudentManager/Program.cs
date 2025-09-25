using Baor.StudentManager.Entities;

namespace Baor.StudentManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8; 
            CreateObject();
            CreateObjectV2();
            CreateObjectV3();
        }

        public static void CreateObjectV4()
        {
            var an = new Student(gpa: 9.5, yob: 2004, id: "SE1", name: "An Nguyễn");
            // cho phép truyền lộn xộn thứ tự tham số, miễn là ghi tên tham số kèm dấu : phía trc giá trị đưa vào
            // named-argument - tham số đưa vào đính kèm theo tên tham số
            Console.WriteLine(an);
            // type infference: tự suy luận kiểu!!
        }

        public static void CreateObjectV3()
        {
            var an = new Student("SE1", "An Nguyễn", 2004, 9.5);
            Console.WriteLine(an);
            // type infference: tự suy luận kiểu!!
        }
        public static void CreateObjectV2()
        {
            Student an = new ("SE1", "An Nguyễn", 2004, 9.5);
            Console.WriteLine(an);
        }
        public static void CreateObject()
        {
            Student an = new Student("SE1", "An Nguyễn", 2004, 9.5);
            Console.WriteLine(an);
        }
    }
}
