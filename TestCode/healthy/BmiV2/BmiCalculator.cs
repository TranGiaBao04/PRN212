using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BmiV2
{
    internal class BmiCalculator
    {
        //hàm tính Bmi
        public static double GetBmi(double weight, double hetght) => weight / Math.Pow(2, hetght);
    }
}
