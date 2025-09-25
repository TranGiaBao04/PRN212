using Baor.StudentManager.Property.Entities;

namespace Baor.StudentManager.Property
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CreateStudent();
            CreatStudentNewStyle();
        }

        public static void CreatStudentNewStyle()
        {
            //Student an = new Student();// mang default bên trong
            // muốn sửa info gọi hàm set 1 loạt: .Id =  .Name = ....
            Student an = new Student() { Id = "SE1", Name = "An Nguyễn", Gpa = 8.6, Yob = 2004};
            // OBJECT INITIALIZER - TẠO OBJECT VÀ KHỞI ĐỘNG LUÔN HÀM SET THEO Ý MUỐN!!
            // 1 CTOR RỖNG VÔ SỐ CÁCH ĐỔ VÀO!!!
            // IN KẾT QUẢ RA
            Console.WriteLine($"|{an.Id}|{an.Name}|{an.Yob}|{an.Gpa}|");
        }
        public static void CreateStudent()
        {
            Student an = new Student();
            // in thử tên và năm sinh
            Console.WriteLine("Yob:" + an.Yob);
            Console.WriteLine("Name:" + an.Name);

            // cập nhật hồ sơ, hàm set()\
            an.Id = "SE1";
            an.Yob = 2007;
            an.Name = "An Nguyễn";
            Console.WriteLine("Id:" + an.Id);
            Console.WriteLine("Yob:" + an.Yob);
            Console.WriteLine("Name:" + an.Name);
            // code tự nhiên như nhìn cccd

        }
    }
}
