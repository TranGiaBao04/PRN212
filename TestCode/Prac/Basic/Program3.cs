using System;


namespace Basic
{
    internal class Program3
    {
        static void Main1(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int a, b;
            while (true)
            {
                Console.WriteLine("Nhập chiều dài hình chữ nhật: ");
                if (int.TryParse(Console.ReadLine(), out a))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Bạn hãy nhập số nguyên !! Vui lòng nhập lại.");
                }
            }
            while (true)
            {
                Console.WriteLine("Nhập chiều rộng hình chữ nhật: ");
                if (int.TryParse(Console.ReadLine(), out b))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Bạn hãy nhập số nguyên !! Vui lòng nhập lại.");
                }
            }
            int dienTich = a * b;
            int chuVi = (a + b) * 2;
            Console.WriteLine($"Diện tích hình chữ nhật là : {dienTich}");
            Console.WriteLine($"Chu vi hình chữ nhật là: {chuVi}");
        }
    }
}