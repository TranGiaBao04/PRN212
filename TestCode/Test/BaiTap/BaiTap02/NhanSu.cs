using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap02
{
    public class NhanSu
    {
        private string maNV;
        private string hoTen;
        private string chucVu;
        private double luongCoBan;
        private double heSoLuong;

        public NhanSu(string maNV, string hoTen, string chucVu, double luongCoBan, double heSoLuong)
        {
            this.maNV = maNV;
            this.hoTen = hoTen;
            this.chucVu = chucVu;
            this.luongCoBan = luongCoBan;
            this.heSoLuong = heSoLuong;
        }

        public string MNV
        {
            get { return maNV; }
            set
            {
                if (value.Length == 10)
                {
                    maNV = value;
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
                    hoTen = value;
                }
            }
        }

        public string ChucVu
        {
            get { return chucVu; }
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Length <= 20)
                {
                    chucVu = value;
                }
            }
        }

        public double LuongCoBan
        {
            get { return luongCoBan; }
            set
            {
                if(value > 0)
                {
                    luongCoBan = value;
                }
            }
        }

        public double HeSoLuong
        {
            get { return heSoLuong; }
            set
            {
                if (value >= 1.35 && value <= 8)
                {
                    heSoLuong = value;
                }
            }
        }

        public double TinhLuong()
        {
            return LuongCoBan * HeSoLuong;
        }

        public override string ToString()
        {

            return $"Ma nha vien: {MNV}\n" +
                $"Ho va ten: {HoTen}\n" +
                $"Chuc vuj: {ChucVu}\n" +
                $"Luong co ban: {LuongCoBan} \n" +
                $"He so luong: {HeSoLuong} \n" +
                $"Luong: {TinhLuong()}\n";

        }
    }
}
