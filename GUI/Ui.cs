using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Linq;

namespace QuanLyThuVien
{
    public static class Ui
    {
        public static readonly Color Teal = Color.FromArgb(23,99,117);
        public static readonly Color Navy = Color.FromArgb(25,51,72);
        public static readonly Color Pale = Color.FromArgb(242,247,249);
        public static void FormStyle(Form f, string title, int w, int h)
        {
            f.Text=title; f.StartPosition=FormStartPosition.CenterScreen;
            f.ClientSize=new Size(w,h); f.Font=new Font("Segoe UI",10);
            f.BackColor=Color.White;
        }
        public static Label Label(string text, int x, int y, int width=150)
        {
            return new Label {Text=text, Left=x, Top=y, Width=width, Height=28, TextAlign=ContentAlignment.MiddleLeft};
        }
        public static Button Button(string text, Action click, int w=120, bool primary=false)
        {
            var b=new Button {Text=text, Width=w, Height=36, FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand,
                BackColor=primary?Teal:Color.White, ForeColor=primary?Color.White:Navy, Margin=new Padding(4)};
            b.FlatAppearance.BorderColor=Teal;
            b.Click+=(s,e)=>Safe(click); return b;
        }
        public static void Safe(Action action)
        {
            try { action(); } catch(Exception e) { MessageBox.Show(e.Message,"Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
        }
        public static void Info(string s) { MessageBox.Show(s,"Thư viện",MessageBoxButtons.OK,MessageBoxIcon.Information); }
        public static bool Confirm(string s) { return MessageBox.Show(s,"Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes; }
        public static DataGridView Grid()
        {
            var g=new DataGridView {Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false, AllowUserToDeleteRows=false,
                MultiSelect=false, SelectionMode=DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor=Color.White, BorderStyle=BorderStyle.None, RowHeadersVisible=false, RowTemplate={Height=32},
                EnableHeadersVisualStyles=false, ColumnHeadersHeight=36};
            g.ColumnHeadersDefaultCellStyle.BackColor=Teal; g.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
            g.DefaultCellStyle.SelectionBackColor=Color.FromArgb(214,235,238); g.DefaultCellStyle.SelectionForeColor=Navy;
            g.AlternatingRowsDefaultCellStyle.BackColor=Pale; return g;
        }
        public static void Bind(DataGridView g, DataTable dt, Bang b)
        {
            g.DataSource=dt;
            for(int i=0;i<b.Cot.Length;i++)
                if(g.Columns.Contains(b.Cot[i])) g.Columns[b.Cot[i]].HeaderText=b.Nhan[i];
            g.ClearSelection(); g.CurrentCell=null;
        }
        public static FlowLayoutPanel Bar() { return new FlowLayoutPanel {Dock=DockStyle.Top,Height=50,Padding=new Padding(5),BackColor=Pale,WrapContents=false,AutoScroll=true}; }
        public static TextBox Search() { return new TextBox {Width=180,Margin=new Padding(4,10,4,4)}; }
    }
}
