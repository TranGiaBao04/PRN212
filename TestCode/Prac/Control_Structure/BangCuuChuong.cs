using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control_Structure
{
    internal class BangCuuChuong
    {
        static void Main1(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            while (true)
            {
                Console.WriteLine("=========== Bảng Cửu Chương ===========");
                Console.WriteLine("=======================================");
                Console.WriteLine("1.Nhập số để in bảng cửu chương số đó");
                Console.WriteLine("2.Bảng cửu chương từ 1 đến 10");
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
                        int n;
                        Console.WriteLine("Nhập số: ");
                        while (!int.TryParse(Console.ReadLine(), out n))
                        {
                            Console.WriteLine("Bạn hãy nhập số!! Vui lòng nhập lại.");
                            Console.WriteLine("Nhập số: ");
                        }
                        Console.WriteLine($"Bảng cửu chương của {n}:");
                        for (int i = 0; i <= 10; i++)
                        {
                            Console.WriteLine($"{n} * {i} = {n * i}");
                        }
                        break;
                    case "2":
                        Console.WriteLine("Bảng cửu chương từ 1-10");
                        for (int i = 1;i <= 10; i++)
                        {
                            Console.WriteLine($"Bảng cửu chương của {i}:");
                            for (int j = 1; j <= 10; j++)
                            {
                                Console.WriteLine($"{i} * {j} =  {i * j}");
                            }
                            Console.WriteLine("===================================");
                        }
                        break;
                        default:
                        Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng chọn lại");
                        break;
                }
            }
            Console.WriteLine("Chương trình kết thúc. Nhấn phím bất kỳ để đóng.");
            Console.ReadKey();

        }
    }
}
