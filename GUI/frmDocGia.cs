using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    // Giao diện riêng: chỉ tra cứu và xem phiếu của độc giả đang đăng nhập.
    public class frmDocGia : Form
    {
        readonly FileXml store;
        readonly string maDG;
        public frmDocGia(FileXml store, string maDG)
        {
            this.store=store; this.maDG=maDG;
            var dg=FileXml.Tim(store.BanSao,"DocGia",maDG);
            if(dg==null) throw new InvalidOperationException("Không tìm thấy độc giả.");
            Ui.FormStyle(this,"Thư viện – Cổng độc giả",1120,660);
            MinimumSize=new Size(900,540);
            var head=new Panel{Dock=DockStyle.Top,Height=68,BackColor=Ui.Teal};
            var exit=Ui.Button("Thoát",Close,100);exit.Dock=DockStyle.Right;
            head.Controls.Add(new Label{Dock=DockStyle.Fill,Padding=new Padding(18,12,8,8),ForeColor=Color.White,
                Font=new Font("Segoe UI",17,FontStyle.Bold),Text="THƯ VIỆN | "+maDG+" – "+FileXml.GiaTri(dg,"HoTen")});
            head.Controls.Add(exit);
            var tabs=new TabControl{Dock=DockStyle.Fill,Padding=new Point(16,7)};
            tabs.TabPages.Add(Profile());tabs.TabPages.Add(Books());tabs.TabPages.Add(History());tabs.TabPages.Add(Password());
            Controls.Add(tabs);Controls.Add(head);
        }
        TabPage Profile()
        {
            var page=new TabPage("Thông tin cá nhân");page.BackColor=Color.White;
            var d=store.BanSao;var dg=FileXml.Tim(d,"DocGia",maDG);
            var own=FileXml.Dong(d,"PhieuMuon").Where(x=>FileXml.GiaTri(x,"MaDG")==maDG).ToList();
            page.Controls.Add(new Label{Dock=DockStyle.Fill,Padding=new Padding(28),Font=new Font("Segoe UI",14),ForeColor=Ui.Navy,
                Text="THÔNG TIN ĐỘC GIẢ\n\nMã độc giả: "+maDG+"\nHọ tên: "+FileXml.GiaTri(dg,"HoTen")+"\nLớp: "+FileXml.GiaTri(dg,"Lop")+"\nĐiện thoại: "+FileXml.GiaTri(dg,"SDT")+
                "\n\nTổng phiếu: "+own.Count+"\nChưa trả: "+own.Count(x=>FileXml.GiaTri(x,"NgayTra")=="")+"\nQuá hạn: "+own.Count(x=>FileXml.TrangThai(x)=="Quá hạn")+"\n\nLiên hệ thủ thư để mượn, trả hoặc gia hạn sách."});
            return page;
        }
        TabPage Books()
        {
            var page=new TabPage("Tra cứu sách");var grid=Ui.Grid();var bar=Ui.Bar();var search=Ui.Search();
            var genre=new ComboBox{Width=210,DropDownStyle=ComboBoxStyle.DropDownList,Margin=new Padding(4,10,4,4)};
            genre.Items.Add("Tất cả thể loại");var cats=store.Dong("TheLoai").ToList();foreach(var c in cats)genre.Items.Add(FileXml.GiaTri(c,"TenTL"));genre.SelectedIndex=0;
            Action refresh=()=>{
                var d=store.BanSao;string k=search.Text.Trim();string tl=genre.SelectedIndex>0?FileXml.GiaTri(cats[genre.SelectedIndex-1],"MaTL"):null;
                var rows=FileXml.Dong(d,"Sach").Where(x=>(tl==null||FileXml.GiaTri(x,"MaTL")==tl)&&new[]{"MaSach","TenSach","TacGia"}.Any(c=>FileXml.GiaTri(x,c).IndexOf(k,StringComparison.CurrentCultureIgnoreCase)>=0)).ToList();
                var dt=FileXml.BangHienThi("Sach",rows);dt.Columns.Add("ConLai",typeof(int));
                for(int i=0;i<rows.Count;i++)dt.Rows[i]["ConLai"]=FileXml.ConLai(d,rows[i]);
                Ui.Bind(grid,dt,DanhMuc.Lay("Sach"));grid.Columns["ConLai"].HeaderText="Còn lại";
            };
            bar.Controls.Add(search);bar.Controls.Add(genre);bar.Controls.Add(Ui.Button("Tìm kiếm",refresh,110,true));bar.Controls.Add(Ui.Button("Làm mới",()=>{search.Clear();genre.SelectedIndex=0;refresh();},110));
            search.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){refresh();e.SuppressKeyPress=true;}};genre.SelectedIndexChanged+=(s,e)=>refresh();
            page.Controls.Add(grid);page.Controls.Add(bar);refresh();return page;
        }
        TabPage History()
        {
            var page=new TabPage("Lịch sử mượn – trả");var grid=Ui.Grid();var bar=Ui.Bar();
            var filter=new ComboBox{Width=180,DropDownStyle=ComboBoxStyle.DropDownList,Margin=new Padding(4,10,4,4)};
            filter.Items.AddRange(new object[]{"Tất cả","Đang mượn","Quá hạn","Đã trả"});filter.SelectedIndex=0;
            Action refresh=()=>{
                var d=store.BanSao;var dt=new DataTable();foreach(string c in new[]{"Mã phiếu","Mã sách","Tên sách","Số lượng","Ngày mượn","Hạn trả","Ngày trả","Trạng thái"})dt.Columns.Add(c);
                foreach(var loan in FileXml.Dong(d,"PhieuMuon").Where(x=>FileXml.GiaTri(x,"MaDG")==maDG).OrderByDescending(x=>FileXml.GiaTri(x,"NgayMuon")))
                {
                    string state=FileXml.TrangThai(loan), id=FileXml.GiaTri(loan,"MaPM");
                    if(filter.SelectedIndex>0 && state!=Convert.ToString(filter.SelectedItem))continue;
                    foreach(var line in FileXml.Dong(d,"ChiTietPhieuMuon").Where(x=>FileXml.GiaTri(x,"MaPM")==id))
                    {
                        string book=FileXml.GiaTri(line,"MaSach");var info=FileXml.Tim(d,"Sach",book);
                        dt.Rows.Add(id,book,FileXml.GiaTri(info,"TenSach"),FileXml.GiaTri(line,"SoLuong"),FileXml.GiaTri(loan,"NgayMuon"),FileXml.GiaTri(loan,"HanTra"),FileXml.GiaTri(loan,"NgayTra"),state);
                    }
                }
                grid.DataSource=dt;grid.ClearSelection();grid.CurrentCell=null;
            };
            bar.Controls.Add(filter);bar.Controls.Add(Ui.Button("Làm mới",refresh,110));filter.SelectedIndexChanged+=(s,e)=>refresh();
            page.Controls.Add(grid);page.Controls.Add(bar);refresh();return page;
        }
        TabPage Password()
        {
            var page=new TabPage("Đổi mật khẩu");page.BackColor=Color.White;
            var old=new TextBox{Left=30,Top=62,Width=320,UseSystemPasswordChar=true};
            var next=new TextBox{Left=30,Top=137,Width=320,UseSystemPasswordChar=true};
            var confirm=new TextBox{Left=30,Top=212,Width=320,UseSystemPasswordChar=true};
            page.Controls.Add(Ui.Label("Mật khẩu hiện tại",30,30,320));page.Controls.Add(old);
            page.Controls.Add(Ui.Label("Mật khẩu mới (ít nhất 6 ký tự)",30,105,320));page.Controls.Add(next);
            page.Controls.Add(Ui.Label("Nhập lại mật khẩu mới",30,180,320));page.Controls.Add(confirm);
            var save=Ui.Button("Đổi mật khẩu",()=>{
                if(store.DangNhap(maDG,old.Text,true)!="DocGia")throw new InvalidOperationException("Mật khẩu hiện tại không đúng.");
                if(next.Text!=confirm.Text)throw new InvalidOperationException("Mật khẩu xác nhận không khớp.");
                var h=FileXml.BamMatKhau(next.Text);store.Sua("TaiKhoanDocGia",maDG,new[]{maDG,h[0],h[1]});
                old.Clear();next.Clear();confirm.Clear();Ui.Info("Đã đổi mật khẩu độc giả.");
            },180,true);save.Left=30;save.Top=265;page.Controls.Add(save);return page;
        }
    }
}
