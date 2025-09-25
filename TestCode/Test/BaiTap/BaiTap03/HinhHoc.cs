using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiTap03
{
    public class HinhHoc
    {
        private int _chieudai;
        private int _chieurong;

        public HinhHoc()
        {
        }

        public HinhHoc(int chieudai, int chieurong)
        {
            _chieudai = chieudai;
            _chieurong = chieurong;
        }

        public int ChieuDai
        {
            get {  return _chieudai; }
            set {  _chieudai = value; }
        }
        public int Chieurong
        {
            get { return _chieurong; }
            set { _chieurong = value; }
        }

        public override string? ToString()
        {
            return base.ToString();
        }

        public int TinhDienTich => ChieuDai * Chieurong;

        public int TinhChuVi => (ChieuDai + Chieurong) * 2;
        
        public void Ve()
        {
            for(int i = 0; i < Chieurong; i++)
            {
                for (int j = 0; j < ChieuDai; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
