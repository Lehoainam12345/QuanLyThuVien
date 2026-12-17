using System;
using System.Collections.Generic;
using System.Linq;
namespace QuanLyThuVien {
    public class Bang {
        public string Ten, Nhom, TieuDe;
        public string[] Cot, Nhan;
        public Bang(string ten, string nhom, string tieuDe, string[] cot, string[] nhan) { Ten=ten; Nhom=nhom; TieuDe=tieuDe; Cot=cot; Nhan=nhan; }
    }
    public static class DanhMuc {
        public static readonly Bang[] TatCa = {
            new Bang("TheLoai", "DSTL", "Thể loại", new string[] {"MaTL", "TenTL"}, new string[] {"Mã thể loại", "Tên thể loại"}),
            new Bang("Sach", "DSSach", "Sách", new string[] {"MaSach", "TenSach", "TacGia", "NhaXB", "NamXB", "MaTL", "SoLuong"}, new string[] {"Mã sách", "Tên sách", "Tác giả", "Nhà xuất bản", "Năm XB", "Mã thể loại", "Tổng số bản"}),
            new Bang("DocGia", "DSDocGia", "Độc giả", new string[] {"MaDG", "HoTen", "Lop", "SDT"}, new string[] {"Mã độc giả", "Họ và tên", "Lớp", "Điện thoại"}),
            new Bang("NhanVien", "DSNhanVien", "Nhân viên", new string[] {"MaNV", "HoTen", "SDT"}, new string[] {"Mã nhân viên", "Họ và tên", "Điện thoại"}),
            new Bang("TaiKhoan", "DSTaiKhoan", "Tài khoản", new string[] {"MaNV", "Salt", "MatKhauHash", "Quyen"}, new string[] {"Mã nhân viên", "Salt", "Mật khẩu băm", "Quyền"}),
            new Bang("TaiKhoanDocGia", "DSTaiKhoanDocGia", "Tài khoản độc giả", new string[] {"MaDG", "Salt", "MatKhauHash"}, new string[] {"Mã độc giả", "Salt", "Mật khẩu băm"}),
            new Bang("PhieuMuon", "DSPhieuMuon", "Phiếu mượn", new string[] {"MaPM", "MaDG", "MaNV", "NgayMuon", "HanTra", "NgayTra"}, new string[] {"Mã phiếu", "Mã độc giả", "Mã nhân viên", "Ngày mượn", "Hạn trả", "Ngày trả"}),
            new Bang("ChiTietPhieuMuon", "DSChiTiet", "Chi tiết phiếu", new string[] {"MaPM", "MaSach", "SoLuong"}, new string[] {"Mã phiếu", "Mã sách", "Số bản mượn"}),
        };
        public static Bang Lay(string ten) { return TatCa.Single(b => b.Ten == ten); }
    }
}
