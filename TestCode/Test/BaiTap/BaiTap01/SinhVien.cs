using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap01
{
    public class SinhVien
    {
        //Fields
        private string maSV;
        private string hoTen;
        private int namSinh;
        private double diemToan, diemLy, diemHoa;
        
        //Constructor
        public SinhVien(string maSV, string hoTen, int namSinh, double diemToan, double diemLy, double diemHoa)
        {
            this.maSV = maSV;
            this.hoTen = hoTen;
            this.namSinh = namSinh;
            this.diemToan = diemToan;
            this.diemLy = diemLy;
            this.diemHoa = diemHoa;
        }

        //Properties
        public string MSV
        {
            get { return maSV; }
            set
            {
                if(value.Length == 10)
                {
                    this.maSV = value;
                }
            }
        }
        public string HoTen
        {
            get { return hoTen; }
            set
            {
                if (value.Length >= 3 && value.Length <= 200)
                {
                    this.hoTen = value;
                }
            }
        }

        public int NamSinh
        {
            get { return namSinh; }
            set
            {
                if (value >= 2000 && value <= 2025)
                {
                    this.NamSinh = value;
                }
            }
        }

        public double DiemToan
        {
            get { return diemToan; }
            set
            {
                if(value >= 0 && value <= 10)
                {
                    this.diemToan = value;
                }
            }
        }

        public double DiemLy
        {
            get { return diemLy; }
            set
            {
                if (value >= 0 && value <= 10)
                {
                    this.diemLy = value;
                }
            }
        }

        public double DiemHoa
        {
            get { return diemHoa; }
            set
            {
                if (value >= 0 && value <= 10)
                {
                    this.diemHoa = value;
                }
            }
        }

        public override string ToString()
        {
            return $"Ma SV: {MSV}\n" +
                $"Ho ten: {HoTen}\n" +
                $"Nam Sinh: {NamSinh} \n" +
                $"Diem toan: {DiemToan} \n" +
                $"Diem ly: {DiemLy} \n" +
                $"Diem hoa: {DiemHoa} \n" +
                $"Xep loai: {XepLoai()} \n";
        }

        public double TinhDiemTrungbinh()
        {
            return (DiemToan + DiemLy + DiemHoa) / 3;
        }

        public void HienThiThongTin()
        {
            Console.WriteLine(ToString());
        }

        public string XepLoai()
        {
            double DiemTB = TinhDiemTrungbinh();
            if (DiemTB >= 8) return "Gioi";
            else if (DiemTB <= 7.9 && DiemTB >= 6.5) return "Kha";
            else if (DiemTB <= 6.4 && DiemTB >= 5) return "Trung Binh";
            else return "Yeu";
        }

    }
}
