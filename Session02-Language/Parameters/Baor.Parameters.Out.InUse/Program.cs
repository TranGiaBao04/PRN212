namespace Baor.Parameters.Out.InUse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sumA;
            sumA = CalculateIntList(out int eC, out int oC, out int eS, out int oS);
            // 1 2 3 4 5 6 7 8 9 10
            Console.WriteLine($"Sum all: {sumA}");
            Console.WriteLine($"Sum odd: {oS}");
            Console.WriteLine($"Sum evens: {eS}");
            Console.WriteLine($"Count odds: {oC}");
            Console.WriteLine($"Count evens: {eC}");
        }

        // CHALLENGE: VIẾT 1 HÀM MÀ TRẢ VỀ ĐC CÁC KẾT QUẢ SAU: 
        // HÀM XỬ LÍ TRÊN DÃY SỐ TỪ 1.. 100; TRẢ VỀ TỔNG 1.. 100, CÓ BAO NHIÊU CON SỐ LÀ CHẲN, LẺ, TỔNG CÁC CON SỐ CHẲN, LẺ, HÀM TRUYỀN THỐNG, BÓ TAY, VÌ CHỈ TRẢ ĐC 1 HÀM OUT, BẠN MUỐN TRẢ VỀ BAO NHIÊU MÓN?

        public static int CalculateIntList(out int evenCount, out int oddCount, out int evenSum, out int oddSum)
        {
            // hàm trả về tổng từ 1...100 qua ngả int ở tên hàm
            int sumAll = 0;
            evenCount = 0;
            oddCount = 0;
            evenSum = 0;
            oddSum = 0;
            for (int i = 1; i <= 100; i++)
            {
                sumAll += i;
                if (i % 2 == 0)
                {
                    evenCount++;// chẳn thì đếm chẳn lên 1
                    evenSum += i;
                }
                else
                {
                    oddCount++;// lẻ thì đếm lẻ lên 1
                    oddSum += i;
                }
            }
            return sumAll;
        }
    }
}
