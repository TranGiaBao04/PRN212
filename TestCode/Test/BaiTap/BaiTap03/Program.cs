namespace BaiTap03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HinhHoc cn = new HinhHoc(15,10);
            Console.WriteLine("Dien tich: " + cn.TinhDienTich);
            Console.WriteLine("Chu vi: " + cn.TinhChuVi);
            cn.Ve();
        }

    }
}
