namespace Baor.Parameters.Ref
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int nOut, nRef = 8386;
            PowerByTwoOut(out nOut); // hoặc khai báo inline, khai báo ngay trong lời gọi hàm
            // vì sẽ có giá trị trả về trong hàm out nên biến đầu vào ko cần gán giá trị - nó là biến hứng value thì đúng hơn!!

            PowerByTwoRef(ref nRef); // hàm ref ko cam kết như hàm out 
            // nên để xài nó, ban đầu phải có 1 value cho biến hứng!! hên thì có value mới từ hàm, ko hên thì vẫn có value ban đầu, ko có khái niệm khai báo inline
            Console.WriteLine("nRef: " +nRef);
        }


        public static void PowerByTwoIn(in int x)
        {
            //x = 2204;
            // chỉ đc dùng x chứ ko đc thay đổi x
            //TODO: thí nghiệm với đầu vào thay vì int nhưng là biến object, vậy in mang ý nghĩa gì trong tình huống này.
        }
        // challange: viết hàm nhận vào tham số, trả về bình phương của số đó
        // ko dùng return truyền thống
        public static void PowerByTwoRef(ref int x)
        {
            // ref em ko hứa có giá trị trả về
            // ko cam kết, có thể có hoặc ko có trả về 
            Console.WriteLine("Before update " + x);
            x = 6969;
            // trong hàm có sửa, bên ngoài chắc chắn đổi theo
            // trong hàm ko sửa, bên ngoài giá trị cũ vẫn còn 
        }
        public static void PowerByTwoOut(out int x)
        {
            // cần có 1 value trong hàm, return qua out
            // out: em hứa chắc kèo, phải có 1 giá trị trả về

            x = 6969;
        }

        
    }
}
