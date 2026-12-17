using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace QuanLyThuVien
{
    // Một UserControl tái sử dụng cho thể loại, sách, độc giả, nhân viên, tài khoản.
    public class frmDanhMuc : UserControl
    {
        readonly FileXml store; readonly Bang b; readonly string actor;
        readonly DataGridView grid=Ui.Grid(); readonly TextBox search=Ui.Search();
        readonly TextBox[] fields; readonly bool account, readerAccount;
        string selected; bool loading;
        public event Action Changed;
        public frmDanhMuc(FileXml store, string ten, string actor)
        {
            this.store=store;this.actor=actor;b=DanhMuc.Lay(ten);readerAccount=ten=="TaiKhoanDocGia";account=ten=="TaiKhoan"||readerAccount;
            Dock=DockStyle.Fill;BackColor=Color.White;
            string[] names=readerAccount?new[]{"Mã độc giả","Mật khẩu mới"}:account?new[]{"Mã nhân viên","Mật khẩu mới","Quyền (Admin/ThuThu)"}:b.Nhan;
            fields=new TextBox[names.Length];
            var top=new Panel{Dock=DockStyle.Top,Height=((names.Length+2)/3)*64+30,BackColor=Color.White};
            var form=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=(names.Length+2)/3,Padding=new Padding(12)};
            for(int i=0;i<3;i++) form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,33.3333f));
            for(int i=0;i<form.RowCount;i++) form.RowStyles.Add(new RowStyle(SizeType.Percent,100f/form.RowCount));
            for(int i=0;i<names.Length;i++)
            {
                var cell=new Panel{Dock=DockStyle.Fill,Padding=new Padding(5)};
                var label=new Label{Text=names[i],Dock=DockStyle.Top,Height=25,ForeColor=Ui.Navy};
                fields[i]=new TextBox{Dock=DockStyle.Top};
                if(account&&i==1) fields[i].UseSystemPasswordChar=true;
                cell.Controls.Add(fields[i]);cell.Controls.Add(label);form.Controls.Add(cell,i%3,i/3);
            }
            top.Controls.Add(form);
            var bar=Ui.Bar();
            bar.Controls.Add(Ui.Button("Thêm",()=>Save(false),90,true));
            bar.Controls.Add(Ui.Button("Sửa",()=>Save(true),85));
            bar.Controls.Add(Ui.Button("Xóa",Delete,85));
            bar.Controls.Add(Ui.Button("Làm mới",()=>{search.Clear();RefreshData();},100));
            bar.Controls.Add(search);bar.Controls.Add(Ui.Button("Tìm kiếm",RefreshData,100));
            Controls.Add(grid);Controls.Add(bar);Controls.Add(top);
            grid.CellClick+=(s,e)=>{if(e.RowIndex>=0&&!loading) Fill();};
            search.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){RefreshData();e.SuppressKeyPress=true;}};
            RefreshData();
        }
        public void RefreshData()
        {
            loading=true;
            var snapshot=store.BanSao;
            string key=search.Text.Trim();
            var rows=FileXml.Dong(snapshot,b.Ten).Where(r=>b.Cot.Where(c=>c!="Salt"&&c!="MatKhauHash").Any(c=>FileXml.GiaTri(r,c).IndexOf(key,StringComparison.CurrentCultureIgnoreCase)>=0)).ToList();
            var dt=FileXml.BangHienThi(b.Ten,rows);
            if(b.Ten=="Sach")
            {
                dt.Columns.Add("ConLai",typeof(int));
                for(int i=0;i<rows.Count;i++)dt.Rows[i]["ConLai"]=FileXml.ConLai(snapshot,rows[i]);
            }
            if(account){dt.Columns.Remove("Salt");dt.Columns.Remove("MatKhauHash");}
            Ui.Bind(grid,dt,b);
            if(grid.Columns.Contains("ConLai"))grid.Columns["ConLai"].HeaderText="Còn lại";
            Clear();loading=false;
        }
        void Clear(){selected=null;foreach(var field in fields)field.Clear();fields[0].ReadOnly=false;}
        void Fill()
        {
            if(grid.CurrentRow==null)return;
            selected=Convert.ToString(grid.CurrentRow.Cells[b.Cot[0]].Value);
            fields[0].Text=selected;fields[0].ReadOnly=true;
            if(account){fields[1].Clear();if(!readerAccount)fields[2].Text=Convert.ToString(grid.CurrentRow.Cells["Quyen"].Value);}
            else for(int i=1;i<fields.Length;i++)fields[i].Text=Convert.ToString(grid.CurrentRow.Cells[b.Cot[i]].Value);
        }
        void Save(bool edit)
        {
            if(edit&&selected==null)throw new InvalidOperationException("Chọn dòng cần sửa.");
            if(!edit&&selected!=null)throw new InvalidOperationException("Nhấn Làm mới trước khi thêm.");
            string[] values=fields.Select(f=>f.Text.Trim()).ToArray();
            values[0]=values[0].ToUpperInvariant();
            if(account)
            {
                string role=readerAccount?"DocGia":values[2];
                if(!readerAccount&&edit&&selected==actor&&role!="Admin")throw new InvalidOperationException("Không được tự hạ quyền quản trị.");
                string[] hash;
                if(edit&&fields[1].Text.Length==0)
                {
                    var old=FileXml.Tim(store.BanSao,b.Ten,selected);
                    hash=new[]{FileXml.GiaTri(old,"Salt"),FileXml.GiaTri(old,"MatKhauHash")};
                }
                else hash=FileXml.BamMatKhau(fields[1].Text);
                values=readerAccount?new[]{values[0],hash[0],hash[1]}:new[]{values[0],hash[0],hash[1],role};
            }
            else if(b.Ten=="Sach")values[5]=values[5].ToUpperInvariant();
            if(edit)store.Sua(b.Ten,selected,values);else store.Them(b.Ten,values);
            RefreshData();if(Changed!=null)Changed();Ui.Info(edit?"Đã sửa dữ liệu XML.":"Đã thêm dữ liệu XML.");
        }
        void Delete()
        {
            if(selected==null)throw new InvalidOperationException("Chọn dòng cần xóa.");
            if((b.Ten=="TaiKhoan"||b.Ten=="NhanVien")&&selected==actor)throw new InvalidOperationException("Không được xóa tài khoản/nhân viên đang đăng nhập.");
            if(!Ui.Confirm("Xóa "+selected+"? Dữ liệu đang được tham chiếu sẽ không thể xóa."))return;
            store.Xoa(b.Ten,selected);RefreshData();if(Changed!=null)Changed();Ui.Info("Đã xóa.");
        }
    }
}
