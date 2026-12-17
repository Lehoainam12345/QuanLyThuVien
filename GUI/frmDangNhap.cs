using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public class frmDangNhap : Form
    {
        public string MaNV, Quyen;
        public frmDangNhap(FileXml store)
        {
            Ui.FormStyle(this,"Đăng nhập – Quản lý thư viện",490,420);
            FormBorderStyle=FormBorderStyle.FixedDialog; MaximizeBox=false; MinimizeBox=false;
            var header=new Label {Text="QUẢN LÝ THƯ VIỆN",Dock=DockStyle.Top,Height=95,BackColor=Ui.Teal,ForeColor=Color.White,
                Font=new Font("Segoe UI",20,FontStyle.Bold),TextAlign=ContentAlignment.MiddleCenter};
            Controls.Add(header);
            Controls.Add(Ui.Label("Loại tài khoản",45,105,400));
            var kind=new ComboBox{Left=45,Top=134,Width=400,DropDownStyle=ComboBoxStyle.DropDownList};
            kind.Items.AddRange(new object[]{"Nhân viên (quản trị / thủ thư)","Độc giả"});kind.SelectedIndex=0;Controls.Add(kind);
            Controls.Add(Ui.Label("Mã nhân viên / mã độc giả",45,170,400));
            var user=new TextBox {Left=45,Top=199,Width=400,Text="NV001"}; Controls.Add(user);
            Controls.Add(Ui.Label("Mật khẩu",45,235));
            var pass=new TextBox {Left=45,Top=264,Width=400,UseSystemPasswordChar=true}; Controls.Add(pass);
            var login=Ui.Button("Đăng nhập",()=>{
                string ma=user.Text.Trim().ToUpperInvariant();
                string role=store.DangNhap(ma,pass.Text,kind.SelectedIndex==1);
                if(role==null) {Ui.Info("Sai mã tài khoản hoặc mật khẩu.");pass.Clear();pass.Focus();return;}
                MaNV=ma;Quyen=role;DialogResult=DialogResult.OK;Close();
            },400,true);
            login.Left=45;login.Top=309;Controls.Add(login);AcceptButton=login;
            var note=Ui.Label("UTE Đà Nẵng • Đồ án Công nghệ XML",45,365,400);
            note.ForeColor=Ui.Teal;Controls.Add(note);
            kind.SelectedIndexChanged+=(s,e)=>{user.Text=kind.SelectedIndex==1?"DG001":"NV001";pass.Clear();pass.Focus();};
            Shown+=(s,e)=>pass.Focus();
        }
    }
}
