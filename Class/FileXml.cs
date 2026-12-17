using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.XPath;

namespace QuanLyThuVien
{
    // XML là nguồn dữ liệu làm việc chính. Mỗi thao tác thay đổi trên bản sao,
    // kiểm tra toàn bộ tài liệu và chỉ thay file sau khi dữ liệu hợp lệ.
    public class FileXml
    {
        public readonly string ThuMuc, DuongDan, LuocDo;
        private readonly XmlSchemaSet schemas = new XmlSchemaSet();
        private XDocument data;
        public XDocument BanSao { get { return new XDocument(data); } }
        public FileXml(string thuMucGoc, string thuMucLamViec)
        {
            ThuMuc = thuMucLamViec;
            Directory.CreateDirectory(ThuMuc);
            DuongDan = Path.Combine(ThuMuc, "ThuVien.xml");
            LuocDo = Path.Combine(thuMucGoc, "ThuVien.xsd");
            schemas.XmlResolver = null;
            schemas.Add(null, LuocDo);
            if (!File.Exists(DuongDan)) File.Copy(Path.Combine(thuMucGoc, "ThuVien.xml"), DuongDan);
            data = DocAnToan(DuongDan);
            // Nâng cấp XML 7 nhóm cũ, giữ dữ liệu và sao lưu file trước khi thêm nhóm mới.
            if (data.Root != null && data.Root.Name == "ThuVien" && data.Root.Element("DSTaiKhoanDocGia") == null && data.Root.Element("DSTaiKhoan") != null)
            {
                var upgraded = new XDocument(data);
                upgraded.Root.Element("DSTaiKhoan").AddAfterSelf(new XElement("DSTaiKhoanDocGia"));
                KiemTra(upgraded);
                File.Copy(DuongDan, DuongDan + ".truoc-nang-cap-" + Guid.NewGuid().ToString("N") + ".bak");
                Luu(upgraded);
            }
            else KiemTra(data);
        }
        public static XDocument DocAnToan(string path)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            using (var reader = XmlReader.Create(path, settings)) return XDocument.Load(reader);
        }
        public static IEnumerable<XElement> Dong(XDocument d, string ten)
        {
            Bang b = DanhMuc.Lay(ten);
            return d.Root.Element(b.Nhom).Elements(b.Ten);
        }
        public IEnumerable<XElement> Dong(string ten) { return Dong(BanSao, ten); }
        public static string GiaTri(XElement e, string cot) { return (string)e.Element(cot) ?? ""; }
        public static int So(XElement e, string cot) { return (int)e.Element(cot); }
        public static DateTime Ngay(XElement e, string cot)
        {
            return DateTime.ParseExact(GiaTri(e, cot), "yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
        public static string DinhDangNgay(DateTime d) { return d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
        public static XElement Tim(XDocument d, string ten, string ma)
        {
            Bang b = DanhMuc.Lay(ten);
            // XPathSelectElements lấy tập nút; so sánh LINQ thay vì nối dữ liệu nhập vào biểu thức XPath.
            return d.XPathSelectElements("/ThuVien/" + b.Nhom + "/" + b.Ten)
                .FirstOrDefault(e => GiaTri(e, b.Cot[0]) == ma);
        }
        public static int DangMuon(XDocument d, string maSach)
        {
            var active = new HashSet<string>(Dong(d, "PhieuMuon")
                .Where(p => GiaTri(p, "NgayTra") == "").Select(p => GiaTri(p, "MaPM")));
            return Dong(d, "ChiTietPhieuMuon")
                .Where(c => GiaTri(c, "MaSach") == maSach && active.Contains(GiaTri(c, "MaPM")))
                .Sum(c => So(c, "SoLuong"));
        }
        public static int ConLai(XDocument d, XElement s) { return So(s, "SoLuong") - DangMuon(d, GiaTri(s, "MaSach")); }
        public static string TrangThai(XElement p)
        {
            if (GiaTri(p, "NgayTra") != "") return "Đã trả";
            return Ngay(p, "HanTra") < DateTime.Today ? "Quá hạn" : "Đang mượn";
        }
        public void KiemTra(XDocument d)
        {
            var errors = new List<string>();
            d.Validate(schemas, (o, e) => errors.Add(e.Message));
            if (errors.Count > 0) throw new InvalidOperationException("XML không hợp lệ: " + errors[0]);
            if (!Dong(d, "TaiKhoan").Any(t => GiaTri(t,"Quyen") == "Admin"))
                throw new InvalidOperationException("Phải có ít nhất một tài khoản quản trị.");
            foreach (var t in Dong(d, "TaiKhoan").Concat(Dong(d, "TaiKhoanDocGia")))
            {
                if (Convert.FromBase64String(GiaTri(t,"Salt")).Length != 16 ||
                    Convert.FromBase64String(GiaTri(t,"MatKhauHash")).Length != 32)
                    throw new InvalidOperationException("Dữ liệu mật khẩu không hợp lệ.");
            }
            foreach (var p in Dong(d, "PhieuMuon"))
            {
                DateTime m = Ngay(p, "NgayMuon"), h = Ngay(p, "HanTra");
                if (h < m || (GiaTri(p,"NgayTra") != "" && Ngay(p,"NgayTra") < m))
                    throw new InvalidOperationException("Ngày mượn, hạn trả hoặc ngày trả không hợp lệ.");
                if (!Dong(d,"ChiTietPhieuMuon").Any(c => GiaTri(c,"MaPM") == GiaTri(p,"MaPM")))
                    throw new InvalidOperationException("Phiếu mượn phải có ít nhất một sách.");
            }
            foreach (var s in Dong(d, "Sach"))
                if (ConLai(d, s) < 0) throw new InvalidOperationException("Số lượng sách còn lại không đủ: " + GiaTri(s,"MaSach"));
        }
        public void Luu(XDocument d)
        {
            KiemTra(d);
            string temp = DuongDan + ".tmp";
            try
            {
                d.Save(temp);
                if (File.Exists(DuongDan)) File.Replace(temp, DuongDan, DuongDan + ".bak");
                else File.Move(temp, DuongDan);
                data = new XDocument(d);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
        public void ThayDoi(Action<XDocument> action)
        {
            var d = BanSao;
            action(d);
            Luu(d);
        }
        public static XElement TaoDong(string ten, string[] values)
        {
            Bang b = DanhMuc.Lay(ten);
            return new XElement(ten, b.Cot.Select((c,i) => new XElement(c, values[i].Trim())));
        }
        public void Them(string ten, string[] values)
        {
            ThayDoi(d => d.Root.Element(DanhMuc.Lay(ten).Nhom).Add(TaoDong(ten,values)));
        }
        public void Sua(string ten, string ma, string[] values)
        {
            if (ma != values[0].Trim()) throw new InvalidOperationException("Không được sửa mã khóa chính.");
            ThayDoi(d => {
                XElement old = Tim(d,ten,ma);
                if (old == null) throw new InvalidOperationException("Không tìm thấy mã cần sửa.");
                old.ReplaceWith(TaoDong(ten,values));
            });
        }
        public void Xoa(string ten, string ma)
        {
            ThayDoi(d => {
                XElement old = Tim(d,ten,ma);
                if (old == null) throw new InvalidOperationException("Không tìm thấy mã cần xóa.");
                old.Remove(); // XSD keyref chặn xóa đối tượng đang được tham chiếu.
            });
        }
        public void LapPhieu(string ma, string dg, string nv, DateTime muon, DateTime han, IDictionary<string,int> sach)
        {
            if (muon.Date > DateTime.Today) throw new InvalidOperationException("Ngày mượn không được ở tương lai.");
            if (sach.Count == 0 || sach.Any(k => k.Value <= 0)) throw new InvalidOperationException("Cần ít nhất một sách với số lượng dương.");
            ThayDoi(d => {
                d.Root.Element("DSPhieuMuon").Add(TaoDong("PhieuMuon",new[]{ma,dg,nv,DinhDangNgay(muon),DinhDangNgay(han),""}));
                foreach (var k in sach)
                    d.Root.Element("DSChiTiet").Add(TaoDong("ChiTietPhieuMuon",new[]{ma,k.Key,k.Value.ToString(CultureInfo.InvariantCulture)}));
            });
        }
        public void TraSach(string ma)
        {
            ThayDoi(d => {
                var p = Tim(d,"PhieuMuon",ma);
                if (p == null || GiaTri(p,"NgayTra") != "") throw new InvalidOperationException("Phiếu không tồn tại hoặc đã trả.");
                p.SetElementValue("NgayTra",DinhDangNgay(DateTime.Today));
            });
        }
        public static DataTable BangHienThi(string ten, IEnumerable<XElement> rows)
        {
            Bang b = DanhMuc.Lay(ten);
            var dt = new DataTable(ten);
            foreach (var c in b.Cot) dt.Columns.Add(c);
            foreach (var row in rows) dt.Rows.Add(b.Cot.Select(c => (object)GiaTri(row,c)).ToArray());
            return dt;
        }
        public static string[] BamMatKhau(string password)
        {
            if (password.Length < 6) throw new InvalidOperationException("Mật khẩu tối thiểu 6 ký tự.");
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            using (var kdf = new Rfc2898DeriveBytes(password,salt,100000))
                return new[]{Convert.ToBase64String(salt),Convert.ToBase64String(kdf.GetBytes(32))};
        }
        public string DangNhap(string ma, string password, bool docGia = false)
        {
            var t = Tim(data,docGia ? "TaiKhoanDocGia" : "TaiKhoan",ma);
            if (t == null) return null;
            using (var kdf = new Rfc2898DeriveBytes(password,Convert.FromBase64String(GiaTri(t,"Salt")),100000))
            {
                byte[] a = kdf.GetBytes(32), b = Convert.FromBase64String(GiaTri(t,"MatKhauHash"));
                int diff = 0;
                for (int i=0; i<a.Length; i++) diff |= a[i] ^ b[i];
                return diff == 0 ? (docGia ? "DocGia" : GiaTri(t,"Quyen")) : null;
            }
        }
    }
}
