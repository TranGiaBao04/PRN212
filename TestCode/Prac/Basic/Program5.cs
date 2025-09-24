using System;


namespace Basic
{
    internal class Program5
    {
        public static void Main1(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            int n;
            while (true)
            {
                Console.WriteLine("Nhập số n :");
                if(int.TryParse(Console.ReadLine(), out n))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Bạn hãy nhập số!!! Vui lòng nhập lại.");
                }
            }
            int tong = 0;
            for(int i = 1; i <= n; i++)
            {
                tong += i;
            }
            Console.WriteLine($"Tổng các số từ 1 đến n là : {tong}");
        }
    }
}
