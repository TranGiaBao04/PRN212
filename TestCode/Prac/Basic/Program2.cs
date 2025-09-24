using System;


namespace Basic
{
    internal class Program2
    {
        static void Main2(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int a;
            while (true)
            {
                Console.WriteLine("Nhập số a :");
                if (int.TryParse(Console.ReadLine(), out a))
                {
                    if(a % 2 == 0)
                    {
                        Console.WriteLine($"Số {a} là số chẵn!!");
                    }
                    else
                    {
                        Console.WriteLine($"Số {a} là số lẻ!!");
                    }
                    break;
                }
                else
                {
                    Console.WriteLine("Bạn hãy nhập số nguyên!! Vui lòng nhập lại.");
                }
            }
        }
    }
}
