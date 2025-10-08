namespace NullableTester
{
    public class Student
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Yob { get; set; }
        public double? Gpa { get; set; } // default ko còn là 0, mà là null

        public override string ToString()
        {
            return $"{Id} {Name} {Yob} {Gpa}";
        }

        // KO THÈM LÀM CTOR, TỰ LÚC BUILD VÀ RUN TIME SẼ SINH RA CHO MÌNH 1 CTOR RỖNG public Studnet(){}
        // NẾU CLASS ĐC MAP XUỐNG TABLE, BIẾN/PROP/BACKING FIELD ĐC MAP THÀNH CỘT TRONG TABLE
        // | ID | NAME | YOB | GPA | ......
        // XÉT DATA TABLE
        // | ID  | NAME  | YOB  | GPA  | ADDRESS | ...
        //   SE1  AN     2004    <null>  <null>
        // null trong DB nghĩa là: GIÁ TRỊ CỦA CELL - Ô CHƯA XÁC ĐỊNH ĐC, CHƯA BIẾT NÓ LÀ, NÓ SẼ LÀ GÌ ĐÓ TRONG TƯƠNG LAI
        // NULL: TRẠNG THÁI CHƯA XÁC ĐỊNH; KO LÀ VALUE ĐONG ĐO ĐẾM SO SÁNH ĐC
        // GIẢ SỬ DÒNG NÀY ĐỌC VÀO RAM, ĐỌC VÀO OBJECT STUDENT??
        // nếu cột trong database đc null, khi đọc vào biến tương ứng trong class, thì biến này cx phải mang ý nghĩa null
        // primitive truyền thống ko cho phép null; bắt buộc phải có giá trị gì đó
        // primitive truyền thống bổ sung thêm dấu > ngay sau data type để cho phép biến primitive mang null!!!
        // ta sẽ có int? long? double? float? char? byte? short?
        // ĐÁM NÀY ĐC GỌI LÀ NULLABLE - EM CÓ THỂ CHỨA THÊM NULL
        // ĐỂ TƯƠNG THÍCH VỚI THẾ GIỚI DB!!!


    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //PlayPrimitiveNullable();
            //PlayObjectNullable();
            PlayObjectNullableV2();
        }

        public static void PlayObjectNullableV2()
        {
            Student? an = new Student() { Id = "SE1", Name = "An Nguyễn" };
            Console.WriteLine(an.ToString());

            Student anClone = an; // 2 chàng trỏ 1 nàng
            Console.WriteLine("An Clone:" + anClone.ToString());
            anClone.Gpa = 8.8;
            Console.WriteLine("An origin:" + anClone.ToString());

            an = null;
            //Console.WriteLine(an.ToString());// null exception chắc luôn, vì đáy ram ko có object!!
            Console.WriteLine("An clone after null origin: " + an.ToString()); // 8.8
            // NẾU VÙNG RAM KO CÓ AI TRỎ, KO CÓ BIẾN GIỮ LẠI, VÙNG RAM MỒ CÔI, CON DIỀU ĐỨT DÂY, BỘ GOM RÁC - GARBAGE COLLECTOR ĐỊNH KÌ THEO PHẦN TRĂM GIÂY SẼ CLEAR VÙNG OBJECT ĐỂ DQANHF CHO LỆNH NEW KHÁC. NEW TỐN RAM, CON TRỎ NULL LÀ GIẢI PHÓNG VÙNG RAM NEW
            // NẾU MẶC ĐỊNH BIẾN OBJECT ĐC XÀI NULL MÀ KO CẦN ?. CÓ CX ĐC
            // 2 BIẾN OBJ = NHAU, NGHĨA LÀ TRỎ CHUNG VÙNG RAM
            // TRUYỀN BIẾN OBJ VÀO HÀM, MẶC NHIÊN LÀ THAM CHIẾU
            // BIẾN TRONG HÀM MÀ CHẤM GỌI HÀM, BÊN NGOÀI ĐỔI THEO DO CẢ 2 CÙNG TRỎ TỚI 
        }
        public static void PlayObjectNullable()
        {
            Student? an = new Student();
            Console.WriteLine(an.ToString());

            an = null;
            Console.WriteLine(an.ToString());

            // BIẾN PRIMITIVE - VALUE-TYPE KO ĐC MANG NULL, RÁNG GÕ LỖI CÚ PHÁP 
            // BIẾN PRIMITIVE, VALUE-TYPE MUỐN MANG NULL THÌ PHẢI LÀ NULLABLE?
            // VẪN XÀI BTH KHI IN; KO BỊ EXCEPTION
            // BIẾN OBJECT ĐC QUYỀN GÁN = NULL MÀ KO CẦN ?
            // SÃN CÓ NULL MÀ KO CẦN ?, CÓ ? VÀO CX ĐC, KO CX KO SAO!!
            // NHƯNG NẾU RÁNG XÀI HÀM CỦA BIẾN OBJECT ĐANG NULL -> EXCEPTION LIỀN NGAY VÀ LUÔN!!
            // NULL REFERENCE EXECPTION!!!!
            // if(bien != null) đc quyền dùng cho nullable và biến object
        }
        public static void PlayPrimitiveNullable()
        {
            // int long float double char bool/boolean short byte 
            int? yob; //= 2004; // những biến primitive nếu nó là backing field thì sẽ mang default nếu ko đc gán giá trị khi new object
            // default: số là 0, bool là false, chuỗi rỗng
            // biến local tức là khai báo trong hàm -> chưa gán giá trị, ko cho xài
            yob = null;
            Console.WriteLine(yob);
        }
    }
}
