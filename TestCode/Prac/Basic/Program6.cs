using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic
{
    internal class Program6
    {
        public class BmiCalculator
        {
            public static double GetBmi(double weight, double height) => weight / Math.Pow(height, 2);
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            double weight, height;
            Console.WriteLine("Nhập cân nặng(kg): ");
            while (!double.TryParse(Console.ReadLine(), out weight))
            {
                Console.WriteLine("Bạn hãy nhập số cân nặng!!! Vui lòng nhập lại.");
            }
            Console.WriteLine("Nhập chiều cao(m): ");
            while (!double.TryParse(Console.ReadLine(), out height))
            {
                Console.WriteLine("Bạn hãy nhập số chiều cao!!! Vui lòng nhập lại.");
            }

            double bmi = BmiCalculator.GetBmi(weight, height);
            Console.WriteLine($"Chỉ só BMI của bạn là: {bmi}");

            if (bmi <= 18.5)
            {
                Console.WriteLine("gầy");
            }
            else if (bmi >= 18.5 && bmi <= 24.9)
            {
                Console.WriteLine("bình thường");
            }
            else if (bmi >= 25 && bmi <= 29.9)
            {
                Console.WriteLine("thừa cân");
            }
            else
            {
                Console.WriteLine("béo phì");
            }

        }
    }
}
