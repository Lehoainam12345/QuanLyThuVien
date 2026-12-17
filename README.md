# HỆ THỐNG QUẢN LÝ THƯ VIỆN – CÔNG NGHỆ XML


## 1. Chạy nhanh để demo (không cần SQL Server)
1. Giải nén toàn bộ thư mục. Cài Visual Studio 2022 với workload **.NET desktop development** và .NET Framework 4.8 Developer Pack/Targeting Pack.
2. Mở **QuanLyThuVien.sln**. Chọn Debug / Any CPU. Build → Build Solution (Ctrl+Shift+B); nhấn F5 hoặc Ctrl+F5.
3. Đăng nhập: `NV001` / `admin123` (quản trị); `NV002` / `thuthu123` (thủ thư). Chọn loại Độc giả: `DG001` / `docgia123`, `DG002` / `docgia456` (dữ liệu mẫu mới).
4. Chương trình tự sao chép XML mẫu vào `bin\Debug\DuLieuLamViec\ThuVien.xml` ở lần chạy đầu. Thao tác sau đó lưu vào file làm việc chứ không sửa seed trong Data.
5. Để demo lại từ đầu: đóng chương trình, sao lưu rồi đổi tên thư mục DuLieuLamViec. Mở lại sẽ tạo dữ liệu mẫu mới.

## 2. Cài SQL Server để thực hiện chuyển đổi hai chiều
- Cài SQL Server/SQL Server Express hoặc LocalDB và SSMS. Tạo database **riêng cho bài tập** bằng cách mở `Database/QuanLyThuVien.sql` trong SSMS, nhấn Execute. File tạo database và các bảng; tự nạp mẫu nếu cả 8 bảng trống.
- Sửa `App.config`, tên kết nối ThuVien, theo server của máy. Mặc định:
  `Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyThuVien;Integrated Security=True;Connect Timeout=8`
  Ví dụ SQL Express: `Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyThuVien;Integrated Security=True;Connect Timeout=8`
- Build lại sau khi đổi kết nối. Đăng nhập Admin, vào Báo cáo / XML.
- Database → XML: đọc 8 bảng trong giao dịch, kiểm tra XSD/nghiệp vụ, thay file XML làm việc, giữ .bak; ứng dụng đóng để đăng nhập lại.
- XML → Database: kiểm tra XML rồi đồng bộ toàn bộ 8 bảng trong transaction, xóa bảng con trước, thêm bảng cha trước. **Thao tác ghi đè dữ liệu của database đích; chỉ dùng DB thực hành, sao lưu SQL trước khi dùng.** Không tự đồng bộ mỗi lần thay đổi; cần bấm nút khi muốn ghi vào SQL.
- Nếu báo lỗi kết nối, xem tên server lúc đăng nhập SSMS; dùng đúng tên trong App.config, kiểm tra SQL Server đang chạy.

## 3. Kịch bản demo
1. Đăng nhập NV001. Tổng quan có 8 đầu sách, 5 độc giả, 2 phiếu chưa trả trong XML ban đầu.
2. Sách: nhập S009, tên "Lập trình C#", tác giả "Nhóm tác giả", NXB "NXB Giáo dục", năm 2025, thể loại TL001, tổng 5; Thêm. Thử thêm lại mã S009 hoặc số lượng âm để thấy kiểm tra.
3. Chọn S009 trong bảng, sửa tổng 6; Sửa. Tìm "C#". Chọn dòng S009, Xóa (chưa được tham chiếu).
4. Mượn – trả → Lập phiếu mượn → chọn DG001, S001 số lượng 1, Thêm sách; chọn S007 số lượng 1, Thêm sách; Lưu phiếu. S001 từ 11 còn 10, S007 từ 13 còn 12.
5. Chọn phiếu vừa tạo, Trả toàn bộ; tồn S001 trở về 11, S007 trở về 13. Thử trả lần hai: bị từ chối.
6. Báo cáo / XML: kiểm tra XSD; xuất danh mục sách với từ khóa S001; xuất phiếu quá hạn (tính theo ngày hệ thống). Báo cáo mở trong trình duyệt.
7. Đăng nhập NV002 thử: thẻ nhân viên, tài khoản và chức năng SQL không xuất hiện.
8. Nếu đã cấu hình SQL, đồng bộ XML → Database; xem dữ liệu trong SSMS; sau đó Database → XML.

## 4. Cấu trúc
- Data/ThuVien.xml: dữ liệu mẫu 8 nhóm.
- Data/ThuVien.xsd: kiểu, giới hạn, khóa chính, khóa ngoại, khóa ghép.
- Data/ThuVien.xslt: báo cáo danh mục, mượn–trả và quá hạn (XSLT 1.0).
- Class/FileXml.cs: LINQ to XML, XPathSelectElements, CRUD, xác thực, kiểm tra nghiệp vụ và tồn.
- Class/DatabaseXml.cs: chuyển đổi SQL/XML; truy vấn tham số và transaction.
- Class/BaoCaoXml.cs: XslCompiledTransform, tham số lọc, tạo HTML.
- GUI/: các form đăng nhập, chính, danh mục, lập phiếu và mượn trả. Giao diện dựng bằng C# (không dùng Designer).
- Tests/SelfTest.cs: test logic C# độc lập dữ liệu đang dùng; sau Build chạy PowerShell: `& .\bin\Debug\QuanLyThuVien.exe --test`. Kết quả hiện hộp thoại.
- Tests/test_xml.py: kiểm thử độc lập XML/XSD/XSLT bằng Python/lxml (không bắt buộc cài Python để chạy WinForms).
- BaoCaoMau/: HTML thực tế đã tạo bằng stylesheet từ XML seed, quá hạn tại ngày 06/12/2026.

## 5. Quy tắc nghiệp vụ và giới hạn
- Mượn nhiều đầu sách trên cùng phiếu; hạn trả mặc định 14 ngày, có thể chỉnh; trả toàn bộ phiếu, chưa hỗ trợ trả một phần, gia hạn, phạt hoặc mã vạch.
- Tồn = tổng bản – tổng số lượng trên phiếu chưa trả. Không lưu tồn dư thừa. Không được xóa dữ liệu có liên kết lịch sử.
- Mã khóa chính viết hoa không dấu (1–12 ký tự); không sửa khóa chính. Điện thoại 10–11 số; năm xuất bản 1000–2100; số bản 0–100000.
- Tài khoản demo băm PBKDF2 SHA-1 với salt ngẫu nhiên và 100.000 vòng; chỉ dành cho bài mô phỏng local, không phải triển khai bảo mật thực tế. Xin đổi mật khẩu khi sử dụng ngoài demo.
- Ứng dụng 1 máy; XML không phải CSDL đa người dùng. Dữ liệu mẫu minh họa, không phải dữ liệu thật UTE.
- Kiểm thử độc lập đã chạy đối với XML/XSD/XSLT; môi trường soạn không có Windows, .NET Framework/C# compiler và SQL Server nên **chưa xác nhận Build/F5/SQL thực tế**. Khi chạy trên Windows, thực hiện kịch bản demo và SelfTest.

## 6. Bản nâng cấp tài khoản độc giả (17/12/2026)
- Quản trị: tab Tài khoản độc giả, nhập mã độc giả đã tồn tại và mật khẩu từ 6 ký tự, nhấn Thêm; chọn dòng để sửa mật khẩu hoặc xóa tài khoản. Không cấp quyền quản trị cho độc giả.
- Độc giả: chọn loại tài khoản Độc giả khi đăng nhập; xem thông tin cá nhân, tra cứu sách, lọc thể loại, xem số bản còn lại, lịch sử mượn/trả của chính mình, lọc trạng thái, đổi mật khẩu. Nhấn Thoát để đóng ứng dụng rồi F5 để đăng nhập tài khoản khác. Không tự lập phiếu, vẫn do thủ thư xử lý.
- SQL: bảng thứ 8 dbo.TaiKhoanDocGia (MaDG là PK/FK tới DocGia). Chạy lại script Database/QuanLyThuVien.sql trên đúng database bài tập để thêm bảng nếu chưa có. Script không xóa dữ liệu cũ. Sau đó đồng bộ XML → Database nếu muốn giữ XML hiện tại (sao lưu SQL trước, nút đồng bộ ghi đè 8 bảng).
- Nâng cấp từ bản cũ: đóng ứng dụng, sao lưu thư mục cũ. Giải nén bản mới riêng. Nếu muốn giữ dữ liệu, sau Build và trước khi chạy, sao chép file bin/Debug/DuLieuLamViec/ThuVien.xml cũ vào cùng vị trí ở bản mới. Chương trình tự thêm nhóm DSTaiKhoanDocGia trống và giữ bản sao .bak, không tự tạo tài khoản mật khẩu mặc định trên dữ liệu cũ. Quản trị cấp tài khoản sau khi đăng nhập. Không sao chép XSD hay exe cũ. Nếu dùng tài khoản sa, tự chỉnh App.config (tên kết nối ThuVien) theo cấu hình máy; không đưa mật khẩu vào Git hoặc video.
- Phạm vi bảo mật: giao diện tách quyền, lịch sử lọc theo MaDG đã xác thực; ứng dụng desktop chạy cục bộ, không bảo vệ được XML khỏi người có quyền đọc/sửa trực tiếp thư mục. Không dùng dữ liệu/mật khẩu thật cho demo.
- Kiểm tra WinForms trên Windows: Build, đăng nhập Admin, tạo tài khoản cho DG004, đăng nhập thử, tra cứu và xem lịch sử, đổi mật khẩu, đăng nhập lại. So sánh DG001 chỉ xem PM001, DG002 chỉ xem PM002 với dữ liệu gốc. Dùng --test để chạy SelfTest C# trên bản XML mẫu.
