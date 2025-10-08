using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baor.StudentManager.AutoProperty.Entities
{
    internal class Student
    {

        public string Id { get; set; }
        public string Name { get; set; }
        public int  Yob { get; set; }
        public double Gpa { get; set; }
        // NGẦM PHÍA SAU SẼ CÓ TƯƠNG ỨNG _id, _name, _yob, _gpa ĐC SINH RA KHI BUILD VÀ RUN
        // KĨ THUẬT VIẾT PROP KIỂU NGẮN GỌN, TỰ SINH NGẦM - ĐC GỌI LÀ AUTO IMPLEMENTED PROPERTY

        public Student()
        {
        }
        public Student(string id, string name, int yob, double gpa)
        {
            Id = id;
            Name = name;
            Yob = yob;
            Gpa = gpa;
        }

        public override string? ToString()
        {
            string profile = $"| {Id} | {Name} | {Yob} | {Gpa} |";
            return profile;
        }



    }
}
