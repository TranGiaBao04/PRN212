namespace Basic
{
    internal class Program
    {
        static void Main1(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            //Console.WriteLine("Nhập số a: ");
            //int a = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Nhập số b: ");
            //int b = Convert.ToInt32(Console.ReadLine());
            int a,b;
            while (true)
            {
                Console.WriteLine("Nhập số a:");
                if (int.TryParse(Console.ReadLine(), out a))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Bạn phải nhập số nguyên !! Vui lòng nhập lại.");
                }
            }

            while (true)
            {
                Console.WriteLine("Nhập số b:");
                if (int.TryParse(Console.ReadLine(), out b))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Bạn phải nhập số nguyên!! Vui lòng nhập lại.");
                }
            }

            int tong = a + b;
            int hieu = a - b;
            int tich = a * b;
            double thuong = (double)a/ (double)b;
            Console.WriteLine($"Tổng 2 số a và b :{ tong}");
            Console.WriteLine($"Hiệu 2 số a và b :{hieu}");
            Console.WriteLine($"Tích 2 số a và b :{tich}");
            Console.WriteLine($"Thương 2 số a và b :{thuong}");

        }
    }
}
