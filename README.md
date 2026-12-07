# 6551071033_BuiHuuHung_QuanLyQuanTraSua
BoBaFlow – Ứng dụng quản lý quán trà sữa
## Thông tin sinh viên
- Họ tên: Bùi Hữu Hùng
- MSSV: 6551071033
## Thông tin ứng dụng
- Tên ứng dụng: BoBaFlow
- Loại ứng dụng: Desktop Application
- Ngôn ngữ lập trình: C#
- Công nghệ giao diện: Windows Forms (WinForms)
- Nền tảng: .NET 10
- Cơ sở dữ liệu: SQLite
## Mô tả ngắn gọn
BoBaFlow là ứng dụng desktop hỗ trợ quản lý các hoạt động cơ bản của một quán trà sữa. Ứng dụng được xây dựng bằng C# WinForms và sử dụng SQLite để lưu trữ dữ liệu. Phần mềm giúp người dùng quản lý sản phẩm, tạo đơn hàng, lưu hóa đơn và theo dõi doanh thu. Dữ liệu được lưu trữ lâu dài, không bị mất khi đóng ứng dụng.

Ứng dụng hướng đến giao diện đơn giản, trực quan và dễ sử dụng, phù hợp với quy mô một quán trà sữa nhỏ.
## Các chức năng dự kiến
 1. Quản lý sản phẩm: Thêm, sửa, xóa và tìm kiếm sản phẩm; quản lý tên món, danh mục, giá bán và trạng thái còn/hết hàng.
 2. Quản lý danh mục: Thêm, sửa, xóa và xem các danh mục đồ uống như trà sữa, trà trái cây, trà nguyên chất và topping.
 3. Bán hàng: Chọn sản phẩm, nhập số lượng, quản lý giỏ hàng và tự động tính tổng tiền.
 4. Quản lý hóa đơn: Thanh toán, lưu hóa đơn và chi tiết hóa đơn; tìm kiếm và xem lại lịch sử giao dịch.
 5. Thống kê doanh thu: Theo dõi doanh thu và số lượng đơn hàng theo ngày hoặc theo tháng.
## Công nghệ sử dụng
- C#: Ngôn ngữ lập trình chính.
- Windows Forms: Xây dựng giao diện ứng dụng desktop.
- .NET 10: Nền tảng phát triển và chạy ứng dụng.
- SQLite: Lưu trữ dữ liệu cục bộ.
- Microsoft.Data.Sqlite: Thư viện kết nối và thao tác với SQLite.
## Dự kiến các màn hình
- Trang chủ (Dashboard): Hiển thị thông tin tổng quan về sản phẩm, đơn hàng và doanh thu.
- Quản lý sản phẩm: Hiển thị danh sách và thực hiện các thao tác quản lý sản phẩm.
- Bán hàng: Chọn món, quản lý giỏ hàng và thanh toán.
- Hóa đơn và thống kê: Tra cứu hóa đơn và theo dõi doanh thu.
7. Lưu trữ dữ liệu
Ứng dụng sử dụng SQLite với tệp cơ sở dữ liệu dự kiến có tên bobaflow.db. Dữ liệu sản phẩm, danh mục, hóa đơn và chi tiết hóa đơn được lưu trong cơ sở dữ liệu để có thể sử dụng lại sau khi tắt và mở ứng dụng.
