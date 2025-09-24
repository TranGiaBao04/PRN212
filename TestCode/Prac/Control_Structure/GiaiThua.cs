using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control_Structure
{
    internal class GiaiThua
    {
        static void Main1(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            int n ;
            while (true)
            {
                Console.WriteLine("Nhập số muốn tính giai thừa: ");
                if(int.TryParse(Console.ReadLine(), out n) && n>= 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Vui lòng nhập số nguyên không âm");
                }
            }
            long factorial = 1;
            for (int i = 1; i <= n; i++)
            {
                factorial *= i;
            }
            Console.Write($"Số giai thừa {n} là: {factorial} ");
        }
    }
}
