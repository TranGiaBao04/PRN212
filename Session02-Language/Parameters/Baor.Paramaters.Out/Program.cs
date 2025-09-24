namespace Baor.Paramaters.Out
{
    internal class Program
    {
        // cách xài out kiểu 1 
        //static void Main(string[] args)
        //{
        //    int n = 10;
        //    Console.WriteLine($"Before calling method, x now is {n}");
        //    PowerByTwo(out n);
        //    Console.WriteLine($"After calling method, x now is {n}");
        //}
        // cách xài out kiểu 2
        //static void Main(string[] args)
        //{
        //    int n;
        //    PowerByTwo(out n);// biến đưa vào hàm out ko gán value vì đằng nào hàm cx out ra
        //    Console.WriteLine($"After calling method, x now is {n}");
        //}

        // cách xài out kiểu 3 - hay xài
        static void Main(string[] args)
        {
            PowerByTwo(out int n);// kĩ thuật khai báo inline
            // inline: khai báo biến ngay trong lời gọi hàm, ngay lúc đưa tham số hàm !!
            Console.WriteLine($"After calling method, x now is {n}");
        }

        public static void PowerByTwo(out int x)
        {
            //Console.WriteLine(x); // ăn đòn, phải có value cho x như đã hứa, rồi mới đc dùng
            x = 100;
            Console.WriteLine(x);// đc dùng vì có value
        }
        // TRUYỀN THAM TRỊ TRUYỀN THỐNG
        //public static void PowerByTwo(int x)
        //{
        //    Console.WriteLine($"In method, before power by two, x = {x}");
        //    x = x * x;
        //    Console.WriteLine($"In method, after power by two, x = {x}");
        //}
    }
}
