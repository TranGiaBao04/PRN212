using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control_Structure
{
    internal class Caculator
    {
        static void Main1(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8; 
            Console.OutputEncoding = Encoding.UTF8;
            int a, b;
            Console.Write("Nhập số a: ");
            while(!int.TryParse(Console.ReadLine(), out a))
            {
                Console.WriteLine("Vui lòng nhập số");
                Console.Write("Nhập số lại: ");
            }
            Console.Write("Nhập số b: ");
            while (!int.TryParse(Console.ReadLine(), out b))
            {
                Console.WriteLine("Vui lòng nhập số");
                Console.Write("Nhập số lại: ");
            }
            while (true)
            {
                Console.WriteLine("======= Menu chọn phép tính ======= ");
                Console.WriteLine("1.Chọn phép cộng");
                Console.WriteLine("2.Chọn phép trừ");
                Console.WriteLine("3.Chọn phép nhân");
                Console.WriteLine("4.Chọn phép chia");
                Console.WriteLine("0.Thoát");
                Console.WriteLine("Bạn chọn:");

                string choice = Console.ReadLine();
                if (choice == "0")
                {
                    break;
                }

                switch (choice)
                {
                    case "1":
                        Console.Write("Phép cộng: ");
                        int tong = a + b;
                        Console.WriteLine($"{tong}");
                        break;
                    case "2":
                        Console.Write("Phép trừ: ");
                        int hieu = a - b;
                        Console.WriteLine($"{hieu}");
                        break;
                    case "3":
                        Console.Write("Phép nhân: ");
                        int tich = a * b;
                        Console.WriteLine($"{tich}");
                        break;
                    case "4":
                        Console.Write("Phép chia: ");
                        int thuong = a + b;
                        Console.WriteLine($"{thuong}");
                        break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn lại");
                        break;
                }
            }
            
            Console.ReadKey();
        }
    }
}
