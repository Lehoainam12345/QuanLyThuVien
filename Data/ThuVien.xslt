<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>
  <xsl:param name="CheDo" select="'Sach'"/>
  <xsl:param name="TuKhoa" select="''"/>
  <xsl:param name="HomNay" select="'20261206'"/>
  <xsl:key name="sach" match="DSSach/Sach" use="MaSach"/>
  <xsl:key name="theloai" match="DSTL/TheLoai" use="MaTL"/>
  <xsl:key name="docgia" match="DSDocGia/DocGia" use="MaDG"/>
  <xsl:key name="phieu" match="DSPhieuMuon/PhieuMuon" use="MaPM"/>
  <xsl:key name="chitiet" match="DSChiTiet/ChiTietPhieuMuon" use="MaPM"/>
  <xsl:template match="/ThuVien">
    <html lang="vi"><head><meta charset="utf-8"/><title>Báo cáo thư viện</title>
      <style>body{font:16px Arial,sans-serif;background:#f2f5f7;color:#18334a;margin:0}main{max-width:1080px;margin:30px auto;background:white;padding:32px;border:1px solid #dbe3e9}h1{margin:0 0 6px;color:#135e6a}p{color:#536b7c}table{width:100%;border-collapse:collapse;margin-top:20px}th,td{padding:10px;border-bottom:1px solid #dbe3e9;text-align:left}th{background:#176375;color:white}tbody tr:nth-child(even){background:#f3f7fa}.bad{color:#b42318;font-weight:bold}footer{margin-top:22px;color:#617584}@media print{body{background:white}main{margin:0;border:none;padding:0}}</style>
    </head><body><main>
      <h1>HỆ THỐNG QUẢN LÝ THƯ VIỆN</h1><p>Trường Đại học Sư phạm Kỹ thuật – Đại học Đà Nẵng</p>
      <xsl:choose>
        <xsl:when test="$CheDo='Sach'">
          <h2>Danh mục sách và số lượng còn lại</h2>
          <p>Từ khóa (phân biệt hoa thường): <xsl:value-of select="$TuKhoa"/></p>
          <table><thead><tr><th>Mã sách</th><th>Tên sách</th><th>Tác giả</th><th>Thể loại</th><th>Tổng</th><th>Đang mượn</th><th>Còn lại</th></tr></thead><tbody>
            <xsl:for-each select="DSSach/Sach[contains(MaSach,$TuKhoa) or contains(TenSach,$TuKhoa) or contains(TacGia,$TuKhoa)]">
              <xsl:sort select="TenSach"/>
              <xsl:variable name="ma" select="MaSach"/>
              <xsl:variable name="dangMuon" select="sum(/ThuVien/DSChiTiet/ChiTietPhieuMuon[MaSach=$ma and key('phieu',MaPM)/NgayTra='']/SoLuong)"/>
              <tr><td><xsl:value-of select="MaSach"/></td><td><xsl:value-of select="TenSach"/></td><td><xsl:value-of select="TacGia"/></td><td><xsl:value-of select="key('theloai',MaTL)/TenTL"/></td><td><xsl:value-of select="SoLuong"/></td><td><xsl:value-of select="$dangMuon"/></td><td><xsl:value-of select="SoLuong - $dangMuon"/></td></tr>
            </xsl:for-each>
          </tbody></table>
        </xsl:when>
        <xsl:otherwise>
          <h2><xsl:choose><xsl:when test="$CheDo='QuaHan'">Phiếu mượn quá hạn</xsl:when><xsl:otherwise>Danh sách phiếu mượn – trả</xsl:otherwise></xsl:choose></h2>
          <table><thead><tr><th>Mã phiếu</th><th>Độc giả</th><th>Sách (số bản)</th><th>Ngày mượn</th><th>Hạn trả</th><th>Ngày trả</th><th>Trạng thái</th></tr></thead><tbody>
            <xsl:for-each select="DSPhieuMuon/PhieuMuon[(contains(MaPM,$TuKhoa) or contains(MaDG,$TuKhoa)) and ($CheDo!='QuaHan' or (NgayTra='' and number(translate(HanTra,'-','')) &lt; number($HomNay)))]">
              <tr><td><xsl:value-of select="MaPM"/></td><td><xsl:value-of select="key('docgia',MaDG)/HoTen"/></td>
                <td><xsl:for-each select="key('chitiet',MaPM)"><xsl:value-of select="key('sach',MaSach)/TenSach"/> (<xsl:value-of select="SoLuong"/>)<br/></xsl:for-each></td>
                <td><xsl:value-of select="NgayMuon"/></td><td><xsl:value-of select="HanTra"/></td><td><xsl:value-of select="NgayTra"/></td>
                <td><xsl:choose><xsl:when test="NgayTra!=''">Đã trả</xsl:when><xsl:when test="number(translate(HanTra,'-','')) &lt; number($HomNay)"><span class="bad">Quá hạn</span></xsl:when><xsl:otherwise>Đang mượn</xsl:otherwise></xsl:choose></td>
              </tr>
            </xsl:for-each>
          </tbody></table>
        </xsl:otherwise>
      </xsl:choose>
      <footer>Xuất từ XML bằng XSLT 1.0. Không hiển thị thông tin mật khẩu.</footer>
    </main></body></html>
  </xsl:template>
</xsl:stylesheet>
