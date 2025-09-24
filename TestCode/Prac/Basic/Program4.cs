using System;


namespace Basic
{
    internal class Program4
    {
        public static void Main4(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            double a;
            while (true)
            {
                Console.WriteLine("Nhập nhiệt độ(°C) cần đổi sang nhiệt độ(°F):");
                if (double.TryParse(Console.ReadLine(), out a))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Bạn hãy nhập số !! Vui lòng nhập lại.");
                }
            }
            double nhietdo = (a * 9 / 5) + 32;
            Console.WriteLine($"Nhiệt độ(°F) là {nhietdo}");
        }
    }
}
