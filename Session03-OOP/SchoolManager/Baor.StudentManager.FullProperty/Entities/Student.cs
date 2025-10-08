using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baor.StudentManager.FullProperty.Entities
{
    internal class Student
    {
        private string _id; // backing field
        private string _name; // nhà bếp lo nấu nướng cho bồi bàn
        private int _yob;
        private double _gpa;

        public Student()
        {
        }

        public Student(string id, string name, int yob, double gpa)
        {
            _id = id;
            _name = name;
            _yob = yob;
            _gpa = gpa;
        }
        // các property
        public string Id
        {
            get => _id;// có quyền viết hàm full  
            set => _id = value; // và if else để check data đầu vào
            // vào đc luôn, bản chất phía sau là hàm
        }

        public string Name
        {
            get => _name;
            set
            {
                // if(_name != value) thoải mái viết lệnh vì nó là hàm như bth
                _name = value;
            }
        }
        // nếu như quên cú pháp property, thì dùng phím nóng 
        //propfull tab tab

        public int Yob
        {
            get { return _yob; } // sửa thành expression bodied
            set { _yob = value; }
        }

    }
}
