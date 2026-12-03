using System;
using System.Collections.Generic;
using System.Text;

namespace Bai02_CTQuanLySv
{
    internal class Student
    {
       public string Maso { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }
        public double DiemTB { get; set; }
        public  string SDT { get; set; }

        public Student(string maso, string hoten, string khoa, double diemTB, string sDT)
        {
            Maso = maso;
            HoTen = hoten;
            Khoa = khoa;
            DiemTB = diemTB;
            SDT = sDT;
        }

        public override string ToString()
        {
            return $"Maso: {Maso}, Hoten: {HoTen}, Khoa: {Khoa}, DiemTB: {DiemTB}, SDT: {SDT}";
        }
    }
}
