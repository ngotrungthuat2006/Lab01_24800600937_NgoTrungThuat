using System;
using System.Collections.Generic;
using System.Text;

namespace Bai02_CTQuanLySv
{
    internal class Student
    {
        private string Maso { get; set; }
        private string Hoten { get; set; }
        private string Khoa { get; set; }
        private float DiemTB { get; set; }
        private string SDT { get; set; }

        public Student(string maso, string hoten, string khoa, float diemTB, string sDT)
        {
            Maso = maso;
            Hoten = hoten;
            Khoa = khoa;
            DiemTB = diemTB;
            SDT = sDT;
        }

        public override string ToString()
        {
            return $"Maso: {Maso}, Hoten: {Hoten}, Khoa: {Khoa}, DiemTB: {DiemTB}, SDT: {SDT}";
        }
    }
}
