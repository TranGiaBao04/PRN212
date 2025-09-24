namespace Control_Structure
{
    internal class Year
    {
        static void Main1(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;  
            int year;
            Console.WriteLine("Nhập năm muốn kiểm tra: ");
            while(!int.TryParse(Console.ReadLine(), out year))
            {
                Console.WriteLine("Bạn hãy nhập số năm hợp lệ!! Vui lòng nhập lại");
            }
            if(year % 4 == 0 || year !% 100 == 0 && year % 400 == 0)
            {
                Console.WriteLine($"{year} là năm nhuận");
            }
            else
            {
                Console.WriteLine($"{year} là năm không nhuận");
            }
        }
    }
}
