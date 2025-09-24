namespace BaiTap02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NhanSu ns1 = new NhanSu("NS1", "Nguyen Van A", "Quan Li", 2340000, 2.1);
            Console.WriteLine(ns1.ToString());
        }
    }
}
