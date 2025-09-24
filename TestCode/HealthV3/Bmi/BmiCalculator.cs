namespace Bmi
{
    /// <summary>
    /// this class offers method to evaluate your health based on BMI
    /// Class này cung cấp các hàm đo lường chỉ số sức khỏe dựa trên BMI
    /// </summary>
    public class BmiCalculator
    {
        /// <summary>
        /// this method calculates the bmi based on weight and height
        /// Hàm này tính chỉ số bmi dựa trên cân nặng và chiều cao 
        /// </summary>
        /// <param name="weight">Weight based on kg</param>
        /// <param name="height">Height based on m</param>
        /// <returns></returns>
        public static double GetBmi(double weight, double height) => weight / Math.Pow(height, 2);
    }
}
