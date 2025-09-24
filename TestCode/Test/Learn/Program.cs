namespace Learn
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            //Console.WriteLine("Nhập tên:");
            //string username = Console.ReadLine();
            //Console.WriteLine("Tên:" + username);

            //Console.Write("Nhập tuổi:");
            //int age = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("tuổi: {0}", age);

            //Console.WriteLine(Math.Round(9.49));

            string name = "Gia bao";
            int charPos = name.IndexOf("a");
            string lastname = name.Substring(charPos);
            Console.WriteLine(lastname);

            //Console.WriteLine("Xin chào\b Việt Nam !!");

            //Console.WriteLine("Nhập số a:");
            //int a = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Nhập số b:");
            //int b = Convert.ToInt32(Console.ReadLine());
            //int tong = a + b;
            //int hieu = a - b;
            //int tich = a * b;
            //int thuong = a / b;
            //Console.WriteLine("Tổng của 2 số a và b :{0}", tong);
            //Console.WriteLine("Hiệu của 2 số a và b :{0}", hieu);
            //Console.WriteLine("Tích của 2 số a và b :{0}", tich);
            //Console.WriteLine("Thương của 2 số a và b :{0}", thuong);

            //const int rows = 4;
            //const int cols = 3;
            //int[,] r = new int[rows, cols];
            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < cols; j++)
            //    {
            //        r[i, j] = i + j;
            //        Console.Write(r[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine("============================================");

            //int[][] b = new int[rows][];
            //b[0] = new int[2];
            //b[1] = new int[3];
            //b[2] = new int[4];
            //b[3] = new int[5];

            //for (int i = 0;i < rows; i++)
            //{
            //    for(int j = 0;j < b[i].Length; j++)
            //    {
            //        b[i][j] = i + j;
            //        Console.Write(b[i][j] + " ");
            //    }
            //    Console.WriteLine();
            //}

            //int a = 5;
            //Console.WriteLine(a++);// lúc này sẽ in ra 5 trước rồi tăng giá trị của a lên là 6
            //Console.WriteLine(++a);// lúc này giá trị của a là 6 thì sẽ tăng lên là 7 và in ra 7
            //Console.WriteLine(a--);// lúc này giá trị của a là 7, in ra 7 trước rồi giảm a xuống 6
            //Console.WriteLine(a--);// lúc này giá trị của a là 6, in ra 6 trước rồi giảm a xuống 5
            //Console.WriteLine(--a);// lúc này giá trị của a là 5, giảm a xuống là 4 rồi in ra 
        }
    }
}
