using System;

namespace Music
{
    //namespace là thư mục chứa src code, chứa class, hộ khẩu của cái class và cái tập tin src code 
    // Class here
    // int n = 10; (sai)

    public class Student
    {
        int a = 10;
        //method;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // câu lệnh để hiển thị có dấu
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Hello, Thiên Lý Ơi");
            //PrintThienLyOi();
            //PrintThienLyOiV2();
            //PrintThienLyOiV3();
            //PrintThienLyOiV4();
            //Console.ReadLine();
            
        }

        public static void PrintThienLyOi()
        {
            int releasedYear = 2024;
            Console.WriteLine("Ngày hôm nay trời trong xanh\r\nĐẹp như tranh\r\nMình cùng dạo vòng quanh cả thế giới\r\nĐừng vội nhanh " + releasedYear);// ghép chuỗi như Java - concatenation
        }

        public static void PrintThienLyOiV2()
        {
            int releasedYear = 2024;
            int views = 10000000;
            Console.WriteLine("Ngày hôm nay trời trong xanh\r\nĐẹp như tranh\r\nMình cùng dạo vòng quanh cả thế giới\r\nĐừng vội nhanh {0} {1}", releasedYear, views); // điền vào chỗ trống - place holder
            //{số thứ tự của biến đếm từ 0}, sau dấu phẩy chuỗi là các biến sẽ dùng để thay thế
        }

        public static void PrintThienLyOiV3()
        {
            int releasedYear = 2024;
            int views = 10000000;
            Console.WriteLine($"Ngày hôm nay trời trong xanh\r\nĐẹp như tranh\r\nMình cùng dạo vòng quanh cả thế giới\r\nĐừng vội nhanh {releasedYear} {views}");// điền vào chỗ trống - mức cao, biến điền trực tiếp vào trong chuỗi, đánh dấu $ 
            //INTERPOLATION - NỘI SUY BIẾN NẰM Ở ĐÂU TRONG CÁI CHUỖI VÀ THAY THẾ
            // XÀI CÔNG THỨC ĐC LUÔN, VÌ{TỚ CẦN VALUE ĐẾN TỪ BIẾN }
        }

        public static void PrintThienLyOiV4()
        {
            int releasedYear = 2024;
            int views = 100000000;

            Console.WriteLine(@"Ngày hôm nay trời trong xanh
Đẹp như tranh
Mình cùng dạo vòng quanh cả thế giới
Đừng vội nhanh ");
        }

        public static void StoreCollection()
        {
            // các bài mp3 download về lưu ở C:\new\music
            // hãy lưu và in ra đường dẫn mới nên mình cất tập tin nhạc 
            // string path = "C:\\new\\music"; String hoặc string đều okie nhưng hay dùng string hơn
            string path = @"C:\new\music";
            Console.WriteLine(path);
            //@ CHUỖI NGUYÊN BẢN, WYSIWYG CÓ SAO IN VẬY - VERBATIM STRING
        }
        // Class here
    }


}
