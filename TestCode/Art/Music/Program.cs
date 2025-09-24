namespace Music
{
    //namespace là thư mục chứa source code, chứa class, hộ khẩu của cái class và cái tập tin source code

    //Classs here
    //int n = 10; // may ngu qua

    public class Student
    {
        int a = 10;
        //method 
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, Thien ly oiiii!");
            //PrintThiLyOiV2();
            //PrintThiLyOi();
            //PrintThiLyOiV3();
            //StoreCollection();
            PrintThiLyOiV4();
            Console.ReadLine();
        }
        public static void StoreCollection()
        {
            //các bài mp3 download về lưu ở C:\new\music
            //hãy lưu và in ra đường dẫn mới nơi mình cất tập tin nhạc
            //string path = "C:\\new\\music"; //String, hoặc string đều okie, nhưng vì giang hồ dùng string nhiều hơn
            string path = @"C:\new\music";
            Console.WriteLine(path);
            //@ CHUỖI NGUYÊN BẢN, WYSIWYG CÓ SAO IN VẬY
        }
        public static void PrintThiLyOiV4()
        {
            int releasedYear = 2024;
            int views = 100000000;

            Console.WriteLine(@"Ngày hôm nay trời trong xanh
Đẹp như tranh
Mình cùng dạo vòng quanh cả thế giới
Đừng vội nhanh "); 

        }
        public static void PrintThiLyOiV3()
        {
            int releasedYear = 2024;
            int views = 100000000;

            Console.WriteLine($"Ngày hôm nay trời trong xanh\r\nĐẹp như tranh\r\nMình cùng dạo vòng quanh cả thế giới\r\nĐừng vội nhanh {releasedYear} {views}"); // điền vào chỗ trống - mức cao, biến điền trực tiếp vào trong chuỗi, đánh dấu $
            //INTERPOLATION - NỘI SUY BIẾN NẰM Ở ĐÂU TRONG CÁI CHUỖI VÀ THÂY THẾ
            //XÀI CÔNG THỨC ĐC LUÔN, VÌ{TỚ CẦN VALUE ĐẾN TỪ BIẾN, }
            
        }
        public static void PrintThiLyOiV2()
        {
            int releasedYear = 2024;
            int views = 100000000;

            Console.WriteLine("Ngày hôm nay trời trong xanh\r\nĐẹp như tranh\r\nMình cùng dạo vòng quanh cả thế giới\r\nĐừng vội nhanh {0} {1}", releasedYear, views); // điền vào chỗ trống - place holder
            //{số thứ tự của biến đếm từ 0}, sau dấu phẩy chuỗi là các biến sẽ dùng để thay thế
        }

        public static void PrintThiLyOi()
        {
            int releasedYear = 2024;

            Console.WriteLine("Ngày hôm nay trời trong xanh\r\nĐẹp như tranh\r\nMình cùng dạo vòng quanh cả thế giới\r\nĐừng vội nhanh " + releasedYear); // ghép chuỗi như Java - concatenation
        }

    }

    //Classs here
}
