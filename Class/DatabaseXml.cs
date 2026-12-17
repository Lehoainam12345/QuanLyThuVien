using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Xml.Linq;
using System.Globalization;

namespace QuanLyThuVien
{
    public class DatabaseXml
    {
        private readonly string conn = ConfigurationManager.ConnectionStrings["ThuVien"].ConnectionString;
        // Đọc 8 bảng trong một giao dịch nhất quán. XML chỉ được thay khi đã hợp lệ.
        public void DatabaseSangXml(FileXml store)
        {
            var root = new XElement("ThuVien");
            using (var cn = new SqlConnection(conn))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    foreach (Bang b in DanhMuc.TatCa)
                    {
                        var group = new XElement(b.Nhom);
                        using (var cmd = new SqlCommand("SELECT " + string.Join(",",b.Cot) + " FROM dbo." + b.Ten, cn, tx))
                        using (var reader = cmd.ExecuteReader())
                            while (reader.Read())
                            {
                                var row = new XElement(b.Ten);
                                for (int i=0;i<b.Cot.Length;i++)
                                {
                                    object v = reader.GetValue(i);
                                    string text = v == DBNull.Value ? "" : v is DateTime ?
                                        FileXml.DinhDangNgay((DateTime)v) : Convert.ToString(v,CultureInfo.InvariantCulture);
                                    row.Add(new XElement(b.Cot[i],text));
                                }
                                group.Add(row);
                            }
                        root.Add(group);
                    }
                    tx.Commit();
                }
            }
            store.Luu(new XDocument(root));
        }
        // Đồng bộ snapshot: xóa từ bảng con, chèn từ bảng cha.
        // SQL transaction rollback nếu bất kỳ bước nào thất bại.
        public void XmlSangDatabase(FileXml store)
        {
            var doc = store.BanSao;
            store.KiemTra(doc);
            using (var cn = new SqlConnection(conn))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        foreach (Bang b in DanhMuc.TatCa.Reverse())
                            using (var cmd = new SqlCommand("DELETE FROM dbo."+b.Ten,cn,tx)) cmd.ExecuteNonQuery();
                        foreach (Bang b in DanhMuc.TatCa)
                        {
                            foreach (var row in FileXml.Dong(doc,b.Ten))
                            {
                                string[] ps = b.Cot.Select((c,i)=>"@p"+i).ToArray();
                                using (var cmd = new SqlCommand("INSERT INTO dbo."+b.Ten+" ("+string.Join(",",b.Cot)+") VALUES ("+string.Join(",",ps)+")",cn,tx))
                                {
                                    for (int i=0;i<b.Cot.Length;i++)
                                    {
                                        string c=b.Cot[i], v=FileXml.GiaTri(row,c);
                                        if (c=="NamXB" || c=="SoLuong") cmd.Parameters.Add(ps[i],SqlDbType.Int).Value=int.Parse(v,CultureInfo.InvariantCulture);
                                        else if (c=="NgayMuon" || c=="HanTra" || c=="NgayTra")
                                            cmd.Parameters.Add(ps[i],SqlDbType.Date).Value=v==""?(object)DBNull.Value:DateTime.ParseExact(v,"yyyy-MM-dd",CultureInfo.InvariantCulture);
                                        else cmd.Parameters.Add(ps[i],SqlDbType.NVarChar,200).Value=v;
                                    }
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        tx.Commit();
                    }
                    catch { try { tx.Rollback(); } catch { } throw; }
                }
            }
        }
    }
}
