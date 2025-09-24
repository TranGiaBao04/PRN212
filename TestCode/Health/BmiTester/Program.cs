namespace BmiTester
{
    // class này chỉ  làm việc duy nhất nó giỏi xoay quanh BMI 
    public class BmiCalculator
    {
        public static double GetBmi(double weight, double height) => weight / Math.Pow(height, 2); // Math.Pow(a,b) a^b Java
    }
    internal class Program
    {
        static void Main(string[] args) // svm tab ~ psvm tab bên java
        {
            Console.WriteLine($"BMI vSOLID: {BmiCalculator.GetBmi(88, 1.75)}");

        }
        //static void Main(string[] args)
        //{
        //    double bmi = GetBmiV1(88, 1.75);
        //    Console.WriteLine("BMI V1: " + bmi);
        //    Console.WriteLine("BMI V2: {0}", GetBmiV2(88, 1.75));
        //    Console.WriteLine($"BMI V3: {GetBmiV3(88, 1.75)}");
        //}
        //  CHALLENGE: TÍNH CHỈ SỐ BMI - BODY MASS INDEX - CHỈ SỐ KHỐI CƠ THỂ 
        // BMI = CÂN NẶNG (KG) / CHIỀU CAO (M)^2
        // BMI < 18.5 --> ỔN, 18.5 ... 24.9 CHUẨN FORM, >= 25 DƯ KÍ, >30 BÉO PHÌ
        // TÊN HÀM : Pascal  Case Notation - CHỮ HOA TỪNG ĐẦU TỪ, KỂ CẢ TỪ ĐẦU TIÊN
        // VERB + OBJECT
        // JAVA : Camel Case Notation, CHỮ HOA TỪNG ĐẦU TỪ, từ đầu tiên chữ thường
        // Nếu 1 hàm chỉ có duy nhất 1 câu lệnh; C# cho phép ăn bớt cú pháp hàm, hayy gọi là rút gọn cú pháp viết hàm, bớt những thứ thừa thải 
        // cho phép loại bỏ {Return}, để hàm chỉ còn lại tên hàm và thân hàm (1 lệnh) cách nhau = dấu => nhìn rất giống biểu thức toán học
        // Kĩ thuật này gọi là Expression Bodied - thân hàm nhìn như biểu thức
        // TUYỆT ĐỐI KO ĐC NHẦM LẪN EXPRESSION BODIED VÀ BIỂU THƯC LAMBDA - LAMBDA EXPRESSION 
        // CÙNG XÀI KÍ HIỆU => NHƯNG LÀ 1 THỨ HOÀN TOÀN KHÁC

        public static double GetBmiV3(double weight, double height) => weight / Math.Pow(height, 2); // Math.Pow(a,b) a^b Java
        

        public static double GetBmiV2(double weight, double height)
        {
            return weight / Math.Pow(height, 2); // Math.Pow(a,b) a^b Java
        }

        public static double GetBmiV1(double weight, double height)
        {
            return weight / (height * height);
        }
    }
}
