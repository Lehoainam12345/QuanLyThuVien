using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace QuanLyThuVien
{
    public class frmLapPhieu : Form
    {
        readonly Dictionary<string,int> selected=new Dictionary<string,int>();
        readonly FileXml store;readonly string actor;
        readonly ComboBox readers=new ComboBox(), books=new ComboBox();
        readonly TextBox ma=new TextBox();
        readonly NumericUpDown qty=new NumericUpDown();
        readonly DateTimePicker muon=new DateTimePicker(), han=new DateTimePicker();
        readonly DataGridView grid=Ui.Grid();
        public frmLapPhieu(FileXml store,string actor)
        {
            this.store=store;this.actor=actor;
            Ui.FormStyle(this,"Lập phiếu mượn sách",820,540);
            var panel=new Panel{Dock=DockStyle.Top,Height=195,Padding=new Padding(10)};
            panel.Controls.Add(Ui.Label("Mã phiếu",15,10,120));ma.SetBounds(135,12,180,28);panel.Controls.Add(ma);
            panel.Controls.Add(Ui.Label("Độc giả",330,10,85));readers.SetBounds(420,12,380,28);panel.Controls.Add(readers);
            panel.Controls.Add(Ui.Label("Ngày mượn",15,52,120));muon.SetBounds(135,54,180,28);muon.Format=DateTimePickerFormat.Custom;muon.CustomFormat="dd/MM/yyyy";muon.Value=DateTime.Today;muon.MaxDate=DateTime.Today;panel.Controls.Add(muon);
            panel.Controls.Add(Ui.Label("Hạn trả",330,52,85));han.SetBounds(420,54,180,28);han.Format=DateTimePickerFormat.Custom;han.CustomFormat="dd/MM/yyyy";han.Value=DateTime.Today.AddDays(14);panel.Controls.Add(han);
            panel.Controls.Add(Ui.Label("Chọn sách",15,96,120));books.SetBounds(135,98,665,28);panel.Controls.Add(books);
            panel.Controls.Add(Ui.Label("Số lượng",15,140,120));qty.SetBounds(135,142,100,28);qty.Minimum=1;qty.Maximum=100000;panel.Controls.Add(qty);
            var add=Ui.Button("Thêm sách",AddBook,130,true);add.SetBounds(250,138,130,36);panel.Controls.Add(add);
            var remove=Ui.Button("Bỏ sách",RemoveBook,110);remove.SetBounds(390,138,110,36);panel.Controls.Add(remove);
            var save=Ui.Button("Lưu phiếu mượn",Save,180,true);save.SetBounds(620,138,180,36);panel.Controls.Add(save);
            var d=store.BanSao;
            readers.DropDownStyle=ComboBoxStyle.DropDownList;books.DropDownStyle=ComboBoxStyle.DropDownList;
            foreach(var r in FileXml.Dong(d,"DocGia"))readers.Items.Add(new Item(FileXml.GiaTri(r,"MaDG"),FileXml.GiaTri(r,"HoTen")));
            foreach(var s in FileXml.Dong(d,"Sach"))books.Items.Add(new Item(FileXml.GiaTri(s,"MaSach"),FileXml.GiaTri(s,"TenSach")+" – còn "+FileXml.ConLai(d,s)));
            if(readers.Items.Count>0)readers.SelectedIndex=0;if(books.Items.Count>0)books.SelectedIndex=0;
            int n=1;while(FileXml.Tim(d,"PhieuMuon","PM"+n.ToString("D3"))!=null)n++;ma.Text="PM"+n.ToString("D3");
            Controls.Add(grid);Controls.Add(panel);RefreshGrid();
        }
        class Item
        {
            public string Key,Name;public Item(string key,string name){Key=key;Name=name;}
            public override string ToString(){return Key+" – "+Name;}
        }
        void AddBook()
        {
            var item=books.SelectedItem as Item;if(item==null)throw new InvalidOperationException("Chọn sách.");
            int q=(int)qty.Value, old=selected.ContainsKey(item.Key)?selected[item.Key]:0;
            var d=store.BanSao;var s=FileXml.Tim(d,"Sach",item.Key);
            if(old+q>FileXml.ConLai(d,s))throw new InvalidOperationException("Không đủ sách trong kho.");
            selected[item.Key]=old+q;RefreshGrid();
        }
        void RemoveBook()
        {
            if(grid.CurrentRow==null)return;selected.Remove(Convert.ToString(grid.CurrentRow.Cells[0].Value));RefreshGrid();
        }
        void RefreshGrid()
        {
            var dt=new DataTable();dt.Columns.Add("Mã sách");dt.Columns.Add("Tên sách");dt.Columns.Add("Số lượng",typeof(int));
            var d=store.BanSao;foreach(var k in selected)dt.Rows.Add(k.Key,FileXml.GiaTri(FileXml.Tim(d,"Sach",k.Key),"TenSach"),k.Value);
            grid.DataSource=dt;
        }
        void Save()
        {
            var r=readers.SelectedItem as Item;if(r==null)throw new InvalidOperationException("Chọn độc giả.");
            store.LapPhieu(ma.Text.Trim().ToUpperInvariant(),r.Key,actor,muon.Value.Date,han.Value.Date,selected);
            DialogResult=DialogResult.OK;Close();
        }
    }
}
