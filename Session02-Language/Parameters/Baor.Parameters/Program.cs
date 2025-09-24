namespace Baor.Parameters
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // gọi hàm truyền giá trị vào hàm
            int x = 10;
            PowerByTwo(x);
            Console.WriteLine($"After calling power method , x = {x}");
        }
        // CHALLENGE: VIẾT HÀM NHẬN 1 VÀO CON SỐ NGUYÊN; TĂNG NÓ LÊN MŨ 2 VÀ IN NÓ RA MÀN HÌNH
        // VỚI PRIMITIVE DATA TYPE, MẶC ĐỊNH GIÁ TRỊ TRUYỀN VÀO HÀM QUA THAM SỐ, LÀ TRUYỀN THAM TRỊ, PASS BY VALUE 
        // TRONG HÀM THAY ĐỔI, BÊN NGOÀI GIỮ NGUYÊN
        // HÀM CHỈ XIN VALUE CỦA BIẾN BÊN NGOÀI, COPY VALUE, TỰ CHƠI RIÊNG
        // C, JAVA, C# GIỐNG NHAU 100% VỚI PRIMITIVE TYPE, VALUE-TYPE

        public static void PowerByTwo(int x)
        {
            Console.WriteLine("Before raising by 2: " + x);
            x = x * x;
            Console.WriteLine("After raising by 2: {0}" , x);
        }
    }
}
