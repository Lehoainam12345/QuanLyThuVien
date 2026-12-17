using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public class frmMuonTra : UserControl
    {
        readonly FileXml store;readonly string actor;
        readonly DataGridView grid=Ui.Grid(), details=Ui.Grid();
        readonly TextBox search=Ui.Search();readonly ComboBox status=new ComboBox();
        public event Action Changed;
        public frmMuonTra(FileXml store,string actor)
        {
            this.store=store;this.actor=actor;Dock=DockStyle.Fill;
            var bar=Ui.Bar();
            bar.Controls.Add(Ui.Button("Lập phiếu mượn",()=>{using(var f=new frmLapPhieu(store,actor))if(f.ShowDialog()==DialogResult.OK){RefreshData();Notify();}},140,true));
            bar.Controls.Add(Ui.Button("Trả toàn bộ",Return,125));
            status.DropDownStyle=ComboBoxStyle.DropDownList;status.Width=130;status.Margin=new Padding(4,8,4,4);
            status.Items.AddRange(new object[]{"Tất cả","Đang mượn","Quá hạn","Đã trả"});status.SelectedIndex=0;bar.Controls.Add(status);bar.Controls.Add(search);bar.Controls.Add(Ui.Button("Tìm / lọc",RefreshData,100));
            var split=new SplitContainer{Dock=DockStyle.Fill,Orientation=Orientation.Horizontal,Size=new System.Drawing.Size(900,450),SplitterDistance=185};
            split.Panel1.Controls.Add(grid);split.Panel2.Controls.Add(details);
            var label=new Label{Text="CHI TIẾT PHIẾU MƯỢN (chọn một dòng ở bảng trên)",Dock=DockStyle.Top,Height=32,BackColor=Ui.Pale,Padding=new Padding(8)};
            split.Panel2.Controls.Add(label);Controls.Add(split);Controls.Add(bar);
            grid.SelectionChanged+=(s,e)=>Detail();status.SelectedIndexChanged+=(s,e)=>RefreshData();
            search.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){RefreshData();e.SuppressKeyPress=true;}};
            RefreshData();
        }
        void Notify(){if(Changed!=null)Changed();}
        public void RefreshData()
        {
            var d=store.BanSao;string key=search.Text.Trim();
            var rows=FileXml.Dong(d,"PhieuMuon").Where(p=>(status.SelectedIndex==0||FileXml.TrangThai(p)==status.Text)&&
                (FileXml.GiaTri(p,"MaPM").IndexOf(key,StringComparison.OrdinalIgnoreCase)>=0||FileXml.GiaTri(p,"MaDG").IndexOf(key,StringComparison.OrdinalIgnoreCase)>=0)).ToList();
            var dt=FileXml.BangHienThi("PhieuMuon",rows);dt.Columns.Add("TrangThai");
            for(int i=0;i<rows.Count;i++)dt.Rows[i]["TrangThai"]=FileXml.TrangThai(rows[i]);
            Ui.Bind(grid,dt,DanhMuc.Lay("PhieuMuon"));grid.Columns["TrangThai"].HeaderText="Trạng thái";Detail();
        }
        void Detail()
        {
            var dt=new DataTable();dt.Columns.Add("Mã sách");dt.Columns.Add("Tên sách");dt.Columns.Add("Số bản",typeof(int));
            if(grid.CurrentRow!=null&&grid.Columns.Contains("MaPM"))
            {
                string ma=Convert.ToString(grid.CurrentRow.Cells["MaPM"].Value);
                var d=store.BanSao;
                foreach(var c in FileXml.Dong(d,"ChiTietPhieuMuon").Where(c=>FileXml.GiaTri(c,"MaPM")==ma))
                {string s=FileXml.GiaTri(c,"MaSach");dt.Rows.Add(s,FileXml.GiaTri(FileXml.Tim(d,"Sach",s),"TenSach"),FileXml.So(c,"SoLuong"));}
            }
            details.DataSource=dt;
        }
        void Return()
        {
            if(grid.CurrentRow==null)throw new InvalidOperationException("Chọn phiếu cần trả.");
            string ma=Convert.ToString(grid.CurrentRow.Cells["MaPM"].Value);
            if(!Ui.Confirm("Xác nhận đã nhận lại toàn bộ sách của phiếu "+ma+"?"))return;
            store.TraSach(ma);RefreshData();Notify();Ui.Info("Đã trả sách.");
        }
    }
}
