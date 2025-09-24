namespace BmiV2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"BMI :{BmiCalculator.GetBmi(88, 1.75)}");
        }
    }
}
