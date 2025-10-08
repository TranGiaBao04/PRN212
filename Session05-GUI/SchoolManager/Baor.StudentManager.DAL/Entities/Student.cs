using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baor.StudentManager.DAL.Entities
{
    // DAL: DATA ACCESS LAYER, NHỮNG CLASS ĐÓNG VAI CHOIIW TRỰC TIẾP VỚI TABLE
    public class Student
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Yob { get; set; }
        public double Gpa { get; set; }

        // ko thèm TOSTRING() VÌ DATA STUDENT SẼ ĐƯA VÀO CÁI GRID/ LƯỚI 
        // TỰ BIẾT TRÍCH TỪNG INFO RA ĐỔ VÀO CỘT GRID

    }
}
