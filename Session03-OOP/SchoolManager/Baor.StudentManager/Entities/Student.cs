using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baor.StudentManager.Entities
{
    public class Student
    {
        // class xem như 1 cái khuôn, template, blue-print, bản phác thảo, dàn khung, biểu mẫu - form dùng để clone ra nhiều sản phẩm thông qua việc đổ info, đổ vật liệu, điền vào những chỗ trống trong khuôn, template, blue-print
        // nó chứa bên trong các field (attribute) và các hành động để mô tả chung cho các object thuộc class đó
        // mọi sv cụ thể - object đề có chung info: id, name, yob,gpa... và hành động: registerClass(), takeExam()...
        // field + method: gọi chung là members of a class

        private string _id;
        private string _name;
        private int _yob;
        private double _gpa;

        // Hàm đc gọi đại diện cho hành động lấy bút điền vào form (bản copy)
        // new Student()... các info bên ngoài đổ vào bên trong form
        public Student(string id, string name, int yob, double gpa)
        {
            _id = id; // ko cần thiết dùng this. nếu ko có sự nhầm lẫn về trùng lập tên biến
            _name = name;
            _yob = yob;
            _gpa = gpa;
        }

        // phễu để nhận vật liệu vào khuôn, lấy bút điền info vào template/ form
        // hành động này là hàm khởi tạo - CONSTRUCTOR - tạo dựng nên 1 object
        // class là form gốc, new chính là photo ra cái form riêng cho mỗi ng - object
        // có nhiều constructor tùy thuộc cách điền form, tùy thuộc vào requried - info bắt buộc phải điền
        // hàm truyền thống get/set tostring
        // Get trả ra thông tin mà object đã đc đổ vào
        // Set chỉnh sửa lại thông tin object đã đc đổ vào trc đó
        // ko có tool generate giúp như netbeans, intelij - có lý do học sau

        public string GetId()
        {
            return _id;
        }
        public string GetName()
        {
            return _name;
        }
        public int GetYob() => _yob; // expression bodied

        public double GetGpa() => _gpa;

        // tên hàm: verb + object và Pascal Case Notation

        public void SetId(String id)
        {
            _id = id;
        }

        public void SetName(String name)
        {
            _name = name;
        }

        public void SetYob(int yob)
        {
            _yob = yob;
        } 

        public void SetGpa(double gpa)
        {
            _gpa = gpa;
        }

        public override string? ToString()
        {
            //return base.ToString();
            string profile = $"|{_id}|{_name}|{_yob}|{_gpa}|";
            return profile;
            //return "id: " + _id + "|name: " + _name; 
        }

        // TOSTRING()
        
    }
}
