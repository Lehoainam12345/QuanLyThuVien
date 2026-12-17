using System;
using System.IO;
using System.Xml;
using System.Xml.Xsl;
using System.Diagnostics;

namespace QuanLyThuVien
{
    public static class BaoCaoXml
    {
        public static string Xuat(FileXml store, string xslt, string mode, string key, bool open)
        {
            var transform = new XslCompiledTransform();
            transform.Load(xslt, XsltSettings.Default, null);
            var args = new XsltArgumentList();
            args.AddParam("CheDo","",mode);
            args.AddParam("TuKhoa","",key);
            args.AddParam("HomNay","",FileXml.DinhDangNgay(DateTime.Today).Replace("-",""));
            string path = Path.Combine(store.ThuMuc,"BaoCao-"+mode+".html");
            using (var reader = store.BanSao.CreateReader())
            using (var writer = XmlWriter.Create(path,transform.OutputSettings))
                transform.Transform(reader,args,writer);
            if (open) Process.Start(new ProcessStartInfo(path){UseShellExecute=true});
            return path;
        }
    }
}
