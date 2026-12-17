using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public class frmMain : Form
    {
        readonly FileXml store;readonly string actor,role,baseData;
        readonly TabControl tabs=new TabControl{Dock=DockStyle.Fill,Padding=new Point(16,7)};
        readonly List<frmDanhMuc> catalogs=new List<frmDanhMuc>();
        readonly frmMuonTra loans;
        readonly Label stats=new Label{Dock=DockStyle.Top,Height=80,Font=new Font("Segoe UI",14,FontStyle.Bold),ForeColor=Ui.Navy,Padding=new Padding(12),BackColor=Ui.Pale};
        public frmMain(FileXml store,string actor,string role,string baseData)
        {
            this.store=store;this.actor=actor;this.role=role;this.baseData=baseData;
            Ui.FormStyle(this,"Hệ thống quản lý thư viện – Công nghệ XML",1180,680);MinimumSize=new Size(1000,600);
            var head=new Label{Dock=DockStyle.Top,Height=68,BackColor=Ui.Teal,ForeColor=Color.White,Padding=new Padding(18,12,12,8),
                Text="HỆ THỐNG QUẢN LÝ THƯ VIỆN   |   "+actor+" – "+(role=="Admin"?"Quản trị":"Thủ thư"),
                Font=new Font("Segoe UI",18,FontStyle.Bold)};
            var status=new Label{Dock=DockStyle.Bottom,Height=26,Text="  XML là dữ liệu làm việc chính • "+store.DuongDan,ForeColor=Ui.Teal};
            var home=new TabPage("Tổng quan");home.BackColor=Color.White;home.Controls.Add(new Label{Dock=DockStyle.Fill,Padding=new Padding(20),Text=
                "HƯỚNG DẪN\n\n1. Chọn thẻ Sách, Thể loại hoặc Độc giả để thêm, sửa, xóa và tìm kiếm.\n\n2. Chọn Mượn – trả để lập phiếu nhiều sách hoặc trả toàn bộ phiếu.\n\n3. Chọn Báo cáo / XML để kiểm tra XSD, xuất báo cáo HTML.\n\n4. Quản trị được phép quản lý nhân viên, tài khoản nhân viên/độc giả và đồng bộ SQL Server.",Font=new Font("Segoe UI",12),ForeColor=Ui.Navy});
            home.Controls.Add(stats);tabs.TabPages.Add(home);
            AddCatalog("Sach","Sách");AddCatalog("TheLoai","Thể loại");AddCatalog("DocGia","Độc giả");
            loans=new frmMuonTra(store,actor);loans.Changed+=RefreshAll;AddTab("Mượn – trả",loans);
            if(role=="Admin"){AddCatalog("NhanVien","Nhân viên");AddCatalog("TaiKhoan","Tài khoản NV");AddCatalog("TaiKhoanDocGia","Tài khoản độc giả");}
            AddTab("Báo cáo / XML",ReportPanel());
            tabs.SelectedIndexChanged+=(s,e)=>{if(tabs.SelectedTab!=null&&tabs.SelectedTab.Controls.Count>0){var c=tabs.SelectedTab.Controls[0] as frmDanhMuc;if(c!=null)c.RefreshData();if(tabs.SelectedTab.Controls[0]==loans)loans.RefreshData();}RefreshStats();};
            Controls.Add(tabs);Controls.Add(status);Controls.Add(head);RefreshStats();
        }
        void AddTab(string title,Control content){var t=new TabPage(title);t.Controls.Add(content);tabs.TabPages.Add(t);}
        void AddCatalog(string ten,string title){var c=new frmDanhMuc(store,ten,actor);c.Changed+=RefreshAll;catalogs.Add(c);AddTab(title,c);}
        void RefreshAll(){foreach(var c in catalogs)c.RefreshData();loans.RefreshData();RefreshStats();}
        void RefreshStats()
        {
            var d=store.BanSao;var p=FileXml.Dong(d,"PhieuMuon").ToList();
            stats.Text="Đầu sách: "+FileXml.Dong(d,"Sach").Count()+"     |     Độc giả: "+FileXml.Dong(d,"DocGia").Count()+"     |     Đang mượn: "+p.Count(x=>FileXml.GiaTri(x,"NgayTra")=="")+"     |     Quá hạn: "+p.Count(x=>FileXml.TrangThai(x)=="Quá hạn");
        }
        Control ReportPanel()
        {
            var pane=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(20)};
            var k=new TextBox{Width=340};
            pane.Controls.Add(new Label{Text="Từ khóa báo cáo (mã hoặc tên sách; có phân biệt hoa thường)",AutoSize=true});
            pane.Controls.Add(k);
            Action<string> report=mode=>BaoCaoXml.Xuat(store,Path.Combine(baseData,"ThuVien.xslt"),mode,k.Text.Trim(),true);
            pane.Controls.Add(Ui.Button("Danh mục sách → HTML",()=>report("Sach"),340,true));
            pane.Controls.Add(Ui.Button("Phiếu mượn – trả → HTML",()=>report("PhieuMuon"),340));
            pane.Controls.Add(Ui.Button("Phiếu quá hạn → HTML",()=>report("QuaHan"),340));
            pane.Controls.Add(Ui.Button("Kiểm tra XML theo XSD và nghiệp vụ",()=>{store.KiemTra(FileXml.DocAnToan(store.DuongDan));Ui.Info("XML hợp lệ.");},340));
            pane.Controls.Add(Ui.Button("Mở thư mục chứa dữ liệu XML / HTML",()=>Process.Start(new ProcessStartInfo(store.ThuMuc){UseShellExecute=true}),340));
            if(role=="Admin")
            {
                pane.Controls.Add(new Label{Text="ĐỒNG BỘ SQL SERVER (quản trị)",AutoSize=true,Font=new Font("Segoe UI",12,FontStyle.Bold),Margin=new Padding(3,18,3,3)});
                pane.Controls.Add(Ui.Button("Database → XML",()=>{
                    if(!Ui.Confirm("Thay dữ liệu XML hiện tại bằng SQL Server? Chương trình sẽ giữ .bak, sau đó đóng để đăng nhập lại."))return;
                    new DatabaseXml().DatabaseSangXml(store);Ui.Info("Đã tạo XML từ database. Mở lại chương trình để đăng nhập.");Close();
                },340));
                pane.Controls.Add(Ui.Button("XML → Database",()=>{
                    if(!Ui.Confirm("GHI ĐÈ toàn bộ 8 bảng trong database QuanLyThuVien theo bản XML? Chỉ sử dụng database dành riêng cho bài tập."))return;
                    new DatabaseXml().XmlSangDatabase(store);Ui.Info("Đồng bộ vào SQL Server thành công.");
                },340));
            }
            return pane;
        }
    }
}
