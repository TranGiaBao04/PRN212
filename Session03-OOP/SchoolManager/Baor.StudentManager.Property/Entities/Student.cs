using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baor.StudentManager.Property.Entities
{
    public class Student
    {
        private string _id;
        private string _name;
        private int _yob;
        private double _gpa;

        // class là cái khuôn, template, form, blue-print chờ đổ info vào để clone ra 1 sản phẩm, 1 object
        // constructor: có nhiều cái fill info vào form, có nhiều constructor
        // get() -> return ra giá trị đang có, set(đầu vào để đè vào cái cũ)
        // ToString() -> show ra cấu hình full, biography

        // ctor tab tab đc constructor rỗng: ko nhận info đi vào, ko làm gì cả - default ctor, empty ctor
        // khi đó object có thông tin ra sao khi điền form mà ko điền gì cả

        public Student()
        {
             // toàn bộ field mang default
             // số: 0
             // chữ: rỗng
             // bool(boolean): false
        }

        public Student(string id, string name, int yob, double gpa)
        {
            _id = id;
            _name = name;
            // 2 thg còn lại default 
            //_yob = yob;
            //_gpa = gpa;
        }

        // có bao nhiêu ctor, có bấy nhiêu cách new, bấy nhiêu cách điền form

        // Get() Set()
        // ko hỗ trợ generate, tự gõ, có lý do

        //public string GetId(string id)
        //{
        //    return _id;
        //}
        //public string GetName() => _name;

        //public int GetYob() => _yob;

        //public double GetGgpa() => _gpa;

        //public void SetId(string id)
        //{
        //    _id = id;
        //}
        //public void SetName(string name)
        //{
        //    _name = name;
        //}

        //public void Setyob(int yob)
        //{
        //    _yob = yob;
        //}

        //public void Setgpa(double gpa)
        //{
        //    _gpa = gpa;
        //}

        // hàm set là phải nhận đầu vào đè vào field tương ứng. Biến đầu vào đặt tên là gì cx oke, nếu có trùng tên field thì thêm this. khi nói về field

        // THAY THẾ BOILER-PLATE  GET SET BẰNG STYLE MỚI DÙNG TÊN BIẾN ĐAX BAO HÀM GET SET!!!

        public int Yob 
        { 
            get 
            {
                return _yob; 
            }
            set
            {
                _yob = value;
            }
        }

        public double Gpa 
        { 
            get 
            {
                return _gpa;
            }
            set
            {
                _gpa = value;
            }
        }

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public string Id
        {
            get => _id;
            set => _id = value; // SetId(string value){ _id = value; }
        }
    }
}
