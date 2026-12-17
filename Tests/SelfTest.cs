using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public static class SelfTest
    {
        static void Check(bool b,string msg){if(!b)throw new Exception("FAIL: "+msg);}
        static void Reject(Action a, string msg)
        {
            bool failed=false;try{a();}catch(InvalidOperationException){failed=true;}
            Check(failed,msg);
        }
        public static void Run(string root)
        {
            string temp=Path.Combine(Path.GetTempPath(),"ThuVienTest-"+Guid.NewGuid().ToString("N"));
            try
            {
                var s=new FileXml(root,temp);
                Check(s.DangNhap("NV001","admin123")=="Admin","login");
                Check(s.DangNhap("NV002","thuthu123")=="ThuThu","role");
                Check(s.DangNhap("NV001","bad")==null,"wrong password");
                Check(s.DangNhap("DG001","docgia123",true)=="DocGia","reader login");
                Check(s.DangNhap("DG002","docgia456",true)=="DocGia","reader 2 login");
                Check(s.DangNhap("DG001","bad",true)==null,"wrong reader password");
                Check(s.DangNhap("DG001","docgia123")==null,"reader cannot login as staff");
                Check(s.DangNhap("NV001","admin123",true)==null,"staff cannot login as reader");
                var h=FileXml.BamMatKhau("newpass123");
                s.Them("TaiKhoanDocGia",new[]{"DG004",h[0],h[1]});
                Check(s.DangNhap("DG004","newpass123",true)=="DocGia","new reader account");
                Reject(()=>s.Them("TaiKhoanDocGia",new[]{"DG004",h[0],h[1]}),"reader duplicate");
                Reject(()=>s.Them("TaiKhoanDocGia",new[]{"DG999",h[0],h[1]}),"reader FK");
                Reject(()=>s.Xoa("DocGia","DG004"),"reader account FK");
                var h2=FileXml.BamMatKhau("newpass456");
                s.Sua("TaiKhoanDocGia","DG004",new[]{"DG004",h2[0],h2[1]});
                Check(s.DangNhap("DG004","newpass123",true)==null && s.DangNhap("DG004","newpass456",true)=="DocGia","reader password change");
                s.Xoa("TaiKhoanDocGia","DG004");
                Check(s.DangNhap("DG004","newpass456",true)==null,"reader account removal");
                s.Them("TheLoai",new[]{"TLTEST","Test"});
                s.Sua("TheLoai","TLTEST",new[]{"TLTEST","Test 2"});
                Check(FileXml.GiaTri(FileXml.Tim(s.BanSao,"TheLoai","TLTEST"),"TenTL")=="Test 2","edit");
                Reject(()=>s.Them("TheLoai",new[]{"TLTEST","Trùng"}),"duplicate");
                Reject(()=>s.Xoa("TheLoai","TL001"),"FK");
                s.Xoa("TheLoai","TLTEST");
                Reject(()=>s.Them("Sach",new[]{"S999","Test","TG","NXB","2024","TL001","-1"}),"negative");
                var d=s.BanSao;int before=FileXml.ConLai(d,FileXml.Tim(d,"Sach","S001"));
                Reject(()=>s.LapPhieu("PMTEST","DG001","NV001",DateTime.Today,DateTime.Today.AddDays(14),new Dictionary<string,int>{{"S001",before+1}}),"stock");
                s.LapPhieu("PMTEST","DG001","NV001",DateTime.Today,DateTime.Today.AddDays(14),new Dictionary<string,int>{{"S001",1},{"S002",1}});
                d=s.BanSao;Check(FileXml.ConLai(d,FileXml.Tim(d,"Sach","S001"))==before-1,"borrow");
                s.TraSach("PMTEST");d=s.BanSao;Check(FileXml.ConLai(d,FileXml.Tim(d,"Sach","S001"))==before,"return");
                Reject(()=>s.TraSach("PMTEST"),"double return");
                var reload=new FileXml(root,temp);Check(FileXml.GiaTri(FileXml.Tim(reload.BanSao,"PhieuMuon","PMTEST"),"NgayTra")!="","persistence");
                string html=BaoCaoXml.Xuat(s,Path.Combine(root,"ThuVien.xslt"),"Sach","S001",false);
                Check(File.Exists(html)&&File.ReadAllText(html).Contains("S001"),"XSLT");
                Ui.Info("PASS: đăng nhập nhân viên/độc giả, CRUD, XSD, khóa ngoại, tồn kho, mượn/trả, lưu XML, XSLT.");
            }
            finally{if(Directory.Exists(temp))Directory.Delete(temp,true);}
        }
    }
}
