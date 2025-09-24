using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control_Structure
{
    internal class SoNguyenTo
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            int n;
            Console.Write("Nhập số muốn kiểm tra: ");
            while(!int.TryParse(Console.ReadLine(), out n) && n <= 0)
            {
                Console.WriteLine("Vui lòng nhập số nguyên không âm");
                Console.Write("Nhập số lại: ");
            }

            if (IsPrime(n))
            {
                Console.WriteLine($"{n} là số nguyên tố");
            }
            else
            {
                Console.WriteLine($"{n} không phải là số nguyên tố");
            }
        }
        public static bool IsPrime(int n)
        {
            if(n < 2) return false;
            for(int i =2; i <= Math.Sqrt(n); i++)
            {
                if(n % i == 0) return false;
            }
            return true;
        }
    }
}
