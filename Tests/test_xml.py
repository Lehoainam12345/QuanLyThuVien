"""Kiểm tra độc lập XML/XSD/XPath/XSLT. Chạy: python Tests/test_xml.py (cần lxml)."""
from pathlib import Path
from copy import deepcopy
from lxml import etree as E
import hashlib,base64

root = Path(__file__).resolve().parents[1]
doc = E.parse(str(root/'Data/ThuVien.xml'))
schema = E.XMLSchema(E.parse(str(root/'Data/ThuVien.xsd')))
xslt = E.XSLT(E.parse(str(root/'Data/ThuVien.xslt')))
checks=[]
def check(name, test):
    assert test,name
    checks.append(name)
    print('PASS:',name)
def changed(xpath,text):
    d=deepcopy(doc);d.xpath(xpath)[0].text=text;return d
check('XML gốc hợp lệ',schema.validate(doc))
check('8 đầu sách',len(doc.xpath('/ThuVien/DSSach/Sach'))==8)
check('Khóa chính trùng bị chặn',not schema.validate(changed('//Sach[MaSach="S002"]/MaSach','S001')))
check('Khóa ngoại không tồn tại bị chặn',not schema.validate(changed('//Sach[MaSach="S002"]/MaTL','TL999')))
check('Số lượng âm bị chặn',not schema.validate(changed('//Sach[MaSach="S001"]/SoLuong','-1')))
check('Chi tiết số lượng bằng 0 bị chặn',not schema.validate(changed('//ChiTietPhieuMuon[1]/SoLuong','0')))
check('Điện thoại không hợp lệ bị chặn',not schema.validate(changed('//DocGia[1]/SDT','abc')))
check('Quyền sai bị chặn',not schema.validate(changed('//TaiKhoan[1]/Quyen','DocGia')))
check('Ngày sai định dạng bị chặn',not schema.validate(changed('//PhieuMuon[1]/HanTra','31/12/2026')))
d=deepcopy(doc);g=d.xpath('//DSChiTiet')[0];g.append(deepcopy(g[0]))
check('Khóa ghép trùng bị chặn',not schema.validate(d))
for ma,pw in [('NV001','admin123'),('NV002','thuthu123')]:
    acc=doc.xpath('//TaiKhoan[MaNV=$ma]',ma=ma)[0]
    hash_=hashlib.pbkdf2_hmac('sha1',pw.encode(),base64.b64decode(acc.findtext('Salt')),100000,32)
    check('Mật khẩu mẫu '+ma,base64.b64encode(hash_).decode()==acc.findtext('MatKhauHash'))
def render(mode,key='',source=doc):
    return xslt(source,CheDo=E.XSLT.strparam(mode),TuKhoa=E.XSLT.strparam(key),HomNay=E.XSLT.strparam('20261206'))
def rows(result):
    return E.HTML(str(result)).xpath('//tbody/tr')
r=rows(render('Sach','S001'))
check('XSLT lọc S001',len(r)==1 and r[0][0].text=='S001')
check('XSLT tồn S001 = 11',r[0][-1].text=='11' and r[0][-2].text=='1')
r=rows(render('Sach','S002'))
check('XSLT tồn S002 = 8',r[0][-1].text=='8')
r=rows(render('PhieuMuon'))
check('XSLT 3 phiếu',len(r)==3)
r=rows(render('QuaHan'))
check('XSLT quá hạn tại 06/12/2026: PM002',len(r)==1 and r[0][0].text=='PM002')
d=changed('//PhieuMuon[MaPM="PM003"]/NgayTra','2026-12-06')
check('XML ngày trả hợp lệ',schema.validate(d))
check('XSLT sau trả PM003, tồn S001 = 12',rows(render('Sach','S001',d))[0][-1].text=='12')
check('Báo cáo không lộ mật khẩu',all(acc.findtext('MatKhauHash') not in str(render('Sach')) for acc in doc.xpath('//TaiKhoan')))
for ma,pw in [('DG001','docgia123'),('DG002','docgia456')]:
    a=doc.xpath('//TaiKhoanDocGia[MaDG=$ma]',ma=ma)[0]
    h=hashlib.pbkdf2_hmac('sha1',pw.encode(),base64.b64decode(a.findtext('Salt')),100000,32)
    check('Mật khẩu độc giả '+ma,base64.b64encode(h).decode()==a.findtext('MatKhauHash'))
check('Tài khoản độc giả trùng bị chặn',not schema.validate(changed('//TaiKhoanDocGia[MaDG="DG002"]/MaDG','DG001')))
check('Tài khoản không có độc giả bị chặn',not schema.validate(changed('//TaiKhoanDocGia[1]/MaDG','DG999')))
d=deepcopy(doc); d.xpath('//DocGia[MaDG="DG001"]')[0].getparent().remove(d.xpath('//DocGia[MaDG="DG001"]')[0]);check('Không xóa độc giả đang được tham chiếu',not schema.validate(d))
check('Báo cáo không lộ hash độc giả',all(a.findtext('MatKhauHash') not in str(render('Sach'))+str(render('PhieuMuon'))+str(render('QuaHan')) for a in doc.xpath('//TaiKhoanDocGia')))
check('DG001 chỉ có PM001',doc.xpath('//PhieuMuon[MaDG="DG001"]/MaPM/text()')==['PM001'])
check('DG002 chỉ có PM002',doc.xpath('//PhieuMuon[MaDG="DG002"]/MaPM/text()')==['PM002'])
d=deepcopy(doc);g=d.xpath('//DSTaiKhoanDocGia')[0];g.clear();check('XML cũ sau thêm nhóm trống hợp lệ',schema.validate(d))
print(f'Kết quả: {len(checks)}/{len(checks)} PASS. Không phải kiểm thử thực thi WinForms/SQL Server.')
