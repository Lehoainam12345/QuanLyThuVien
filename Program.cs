using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using(var mutex=new Mutex(true,"QuanLyThuVien_XML_NQT2338",out bool first))
            {
                if(!first){Ui.Info("Chương trình đang chạy.");return;}
                try
                {
                    string root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Data");
                    if(args.Length>0&&args[0]=="--test"){SelfTest.Run(root);return;}
                    var store=new FileXml(root,Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"DuLieuLamViec"));
                    using(var login=new frmDangNhap(store))
                        if(login.ShowDialog()==DialogResult.OK)
                        {
                            Form main = login.Quyen == "DocGia" ? (Form)new frmDocGia(store,login.MaNV) : new frmMain(store,login.MaNV,login.Quyen,root);
                            using(main) Application.Run(main);
                        }
                }
                catch(Exception e){MessageBox.Show(e.Message,"Lỗi hệ thống",MessageBoxButtons.OK,MessageBoxIcon.Error);}
                finally{mutex.ReleaseMutex();}
            }
        }
    }
}
