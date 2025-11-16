using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCauThu
{
    public static class PhanQuyen
    {
        public static string TenDangNhap { get; set; }
        public static string HoTen { get; set; }
        public static string Quyen { get; set; } 
        // Hàm kiểm tra quyền
        public static bool CoQuyen(string quyenCanKiem)
        { 
            if (string.IsNullOrEmpty(Quyen)) return false;
            return Quyen.Equals(quyenCanKiem, StringComparison.OrdinalIgnoreCase); 
        }
    }
}
