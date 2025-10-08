using System.Collections;

namespace BasicCollection
{

    public class Student
    {
        public string Id { get; set; }

        public string Name { get; set; }
        public int Yob { get; set; }
        public double Gpa { get; set; }

        public override string ToString()
        {
            return $"| {Id} | {Name} | {Yob} | {Gpa} |";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // PlayWithArrayList();
            //PlayWithList();
            PlayWithListV2();
        }

        public static void PlayWithListV2()
        {
            List<Student> bag = new List<Student>();
            bag.Add(new Student() { Id = "SE1", Name = "An" });

            Student binh = new Student() { Id = "SE2", Name = "Bình" };
            bag.Add(binh);

            // lôi thằng an, 2 chàng trỏ 1 nàng
            Student anExt = bag.ElementAt(0); // 2 biến, 1 anExt, 1 inner bag cùng trỏ new
            anExt.Name = "Bảo";
            // in giỏ thấy an hay bảo
            // đáp án bảo
            Console.WriteLine("The list of student");
            for(int i = 0; i < bag.Count; i++)
            {
                Console.WriteLine(bag[i]);
            }
        }
        public static void PlayWithList()
        {
            // Bên Java là List<Student> bag = new ArrayList();
            //             ArrayList<Student> bag = new ArrayList();
            //             2 lệnh java tương đương 1 lệnh bên C#
            //             List<Student> bag = new List();
            // List bên C# đc quyền new (Java thì ko)

            List<Student> bag = new List<Student>();

            //bag.Add(1);  
            //bag.Add("HAHAHA");     Chỉ nhận Student
            //bag.Add(3.14);
            //bag.Add('Z');
            bag.Add(new Student() { Id = "SE1", Name = "An" }); 

            Student binh = new Student() { Id = "SE2", Name = "Bình" };
            bag.Add(binh);

            Console.WriteLine("Number of elements: " + bag.Count);

            for(int i = 0; i < bag.Count; i++)
            {
                //Console.WriteLine(bag[i])  // oke gọi thầm ToString()
                //Console.WriteLine(bag[i].Name);

                Console.WriteLine(bag.ElementAt(i).Name); // .get(i) bên java
            }

            bag.Remove(binh);
            Console.WriteLine("After removing");
            for (int i = 0; i < bag.Count; i++)
            {
                //Console.WriteLine(bag[i])  // oke gọi thầm ToString()
                //Console.WriteLine(bag[i].Name);

                Console.WriteLine(bag.ElementAt(i).Name); // .get(i) bên java
            }
            //TODO: Làm sao remove An
            Console.WriteLine("Bình vẫn còn, chỉ ko còn trong danh sách " + binh);

            // Xóa An trong bag, xóa danh sách nhưng vẫn còn
            Student an = bag.ElementAt(0);
            bag.Clear();// xóa danh sách, an ko chết
            Console.WriteLine("Bag count: " + bag.Count);
            Console.WriteLine("An immortal: " + an);
        }
        public static void PlayWithArrayList()
        {
            ArrayList bag = new ArrayList(); // ko có kí hiệu <> gọi là generic
            // <??> nghĩa là object này chỉ chấp nhận làm việc với ??
            // nếu ko có <> nghĩa là chơi đủ loại 
            bag.Add(1);  // wrapper thành object
            bag.Add("HAHAHA");  // wrapper thành object
            bag.Add(3.14);
            bag.Add('Z');
            bag.Add(new Student() { Id = "SE1", Name = "An" });

            Student binh = new Student() { Id = "SE2", Name = "Bình" };
            bag.Add(binh);

            Console.WriteLine("Number of elements: " + bag.Count);
            // trong vùng new ArrayList chứa 6 con trỏ, 6 biến object trỏ vào 6 vùng bên ngoài
            // in kq
            for (int i = 0; i < bag.Count; i++)
            {
                //Console.WriteLine(bag[i].Name);  toang vì ko chắc trong túi đều có là Student để chấm đúng
                Console.WriteLine(bag[i]);// gọi ToString() của mọi object lộn xộn
                // gọi đích danh 1 Get() nào đó thua vì ko chắc mọi thứ trong bag đều có Get() 
                // lấy phần tử thứ i và in ra
            }

            // lời khuyên: Ko xài ArrayList trong C#, mà xài List trong C# nó tương đương 100% với ArrayList
        }
    }
}
