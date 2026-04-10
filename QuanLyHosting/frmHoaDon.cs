using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyHosting
{
    public partial class frmHoaDon : Form
    {
        public frmHoaDon()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        int id;

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadDataGridView();
        }
        private void LoadDataGridView()
        {
            dataGridView.AutoGenerateColumns = false;
            // Lấy danh sách hóa đơn kèm tên Nhân viên và Khách hàng
            var ds = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen, // Tùy tên cột trong bảng NhanVien
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                TongTienHoaDon = (double?)r.TongTien,
                XemChiTiet = "Xem chi tiết"
            }).ToList();

            dataGridView.DataSource = ds;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
                LoadDataGridView(); // <-- PHẢI CÓ DÒNG NÀY để cập nhật danh sách
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (id <= 0)
            {
                MessageBox.Show("Ní phải click chọn 1 dòng hóa đơn trên lưới rồi mới in được nha!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            printPreviewDialog1.ShowDialog();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
            {
                chiTiet.ShowDialog();
                LoadDataGridView();
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (id <= 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!", "Thông báo");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này và toàn bộ chi tiết của nó?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // 1. Tìm các chi tiết hóa đơn liên quan để xóa trước
                    var chiTiets = context.ChiTietHoaDon.Where(ct => ct.HoaDonID == id).ToList();
                    context.ChiTietHoaDon.RemoveRange(chiTiets);

                    // 2. Xóa hóa đơn chính
                    var hoadon = context.HoaDon.Find(id);
                    if (hoadon != null)
                    {
                        context.HoaDon.Remove(hoadon);
                        context.SaveChanges();
                        MessageBox.Show("Xóa hóa đơn thành công!");
                        LoadDataGridView(); // Load lại lưới
                        id = 0; // Reset id
                    }
                }
                catch (Exception ex) { MessageBox.Show("Lỗi khi xóa: " + ex.Message); }
            }

        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        DataTable table = new DataTable();
                        table.Columns.Add("Mã HĐ", typeof(int));
                        table.Columns.Add("Nhân Viên", typeof(string));
                        table.Columns.Add("Khách Hàng", typeof(string));
                        table.Columns.Add("Ngày Lập", typeof(DateTime));
                        table.Columns.Add("Tổng Tiền", typeof(double));

                        var ds = context.HoaDon.Select(r => new
                        {
                            r.ID,
                            NV = r.NhanVien.HoVaTen,
                            KH = r.KhachHang.HoVaTen,
                            r.NgayLap,
                            Tong = r.TongTien
                        }).ToList();

                        foreach (var item in ds)
                        {
                            table.Rows.Add(item.ID, item.NV, item.KH, item.NgayLap, item.Tong);
                        }

                        using (var wb = new ClosedXML.Excel.XLWorkbook())
                        {
                            wb.Worksheets.Add(table, "DanhSachHoaDon").Columns().AdjustToContents();
                            wb.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Xuất file Excel thành công!");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        using (var wb = new ClosedXML.Excel.XLWorkbook(ofd.FileName))
                        {
                            var sheet = wb.Worksheet(1);
                            var rows = sheet.RangeUsed().RowsUsed().Skip(1); // Bỏ dòng tiêu đề
                            int count = 0;

                            foreach (var row in rows)
                            {
                                try
                                {
                                    // Đọc tên từ Excel
                                    string tenNV = row.Cell(2).GetValue<string>()?.Trim();
                                    string tenKH = row.Cell(3).GetValue<string>()?.Trim();

                                    // Xử lý ngày lập
                                    DateTime ngayLap;
                                    if (!DateTime.TryParse(row.Cell(4).Value.ToString(), out ngayLap))
                                        ngayLap = DateTime.Now;

                                    // TÌM ID TƯƠNG ỨNG TRONG DATABASE
                                    var nv = context.NhanVien.FirstOrDefault(x => x.HoVaTen == tenNV);
                                    var kh = context.KhachHang.FirstOrDefault(x => x.HoVaTen == tenKH);

                                    if (nv != null && kh != null)
                                    {
                                        HoaDon hd = new HoaDon
                                        {
                                            NhanVienID = nv.ID,
                                            KhachHangID = kh.ID,
                                            NgayLap = ngayLap,
                                            TongTien = 0 // Mới tạo "vỏ" nên tổng tiền bằng 0
                                        };
                                        context.HoaDon.Add(hd);
                                        count++;
                                    }
                                }
                                catch { continue; }
                            }

                            context.SaveChanges();
                            MessageBox.Show($"Đã nhập thành công {count} hóa đơn mới! \nHãy mở chi tiết để thêm dịch vụ.", "Thông báo");
                            LoadDataGridView(); // Load lại lưới chính
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi hệ thống: " + ex.Message); }
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    // Lấy ID từ cột đầu tiên (cột số 0), khỏi lo sai tên STT hay ID nữa
                    id = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells[0].Value);
                }
            }
            catch { id = 0; }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // 1. Phóng to cái cửa sổ ra toàn màn hình
            printPreviewDialog1.WindowState = FormWindowState.Maximized;

            // 2. Zoom tờ giấy bên trong lên 100% cho chữ bự dễ đọc
            printPreviewDialog1.PrintPreviewControl.Zoom = 1.0;

           
            // 1. Tìm hóa đơn và khách hàng trong Database
            var hd = context.HoaDon.Find(id);
            if (hd == null) return;

            var kh = context.KhachHang.Find(hd.KhachHangID);
            string tenKhachHang = kh != null ? kh.HoVaTen : "Khách lẻ vô danh";
            string diaChiKH = kh != null ? kh.DiaChi : "Không có địa chỉ";

            // 2. Chuẩn bị bút vẽ
            Graphics g = e.Graphics;
            Font fontTieuDe = new Font("Arial", 20, FontStyle.Bold);
            Font fontThuong = new Font("Arial", 12, FontStyle.Regular);
            Font fontInDam = new Font("Arial", 12, FontStyle.Bold);
            Brush brush = Brushes.Black;

            // 3. Vẽ Tiêu đề và Thông tin chung
            g.DrawString("HÓA ĐƠN DỊCH VỤ", fontTieuDe, brush, new PointF(280, 50));

            g.DrawString("Mã hóa đơn: #" + hd.ID, fontThuong, brush, new PointF(50, 100));
            g.DrawString("Ngày lập: " + (hd.NgayLap != null ? Convert.ToDateTime(hd.NgayLap).ToString("dd/MM/yyyy") : ""), fontThuong, brush, new PointF(450, 100));

            g.DrawString("Khách hàng: " + tenKhachHang, fontThuong, brush, new PointF(50, 130));
            g.DrawString("Địa chỉ: " + diaChiKH, fontThuong, brush, new PointF(50, 160));

            // 4. Kẻ đường ngang phân cách
            g.DrawLine(new Pen(Color.Black, 2), 50, 190, 750, 190);

            // 5. Vẽ Tiêu đề các cột
            g.DrawString("Tên Dịch Vụ", fontInDam, brush, new PointF(50, 200));
            g.DrawString("Số Lượng", fontInDam, brush, new PointF(400, 200));
            g.DrawString("Đơn Giá", fontInDam, brush, new PointF(500, 200));
            g.DrawString("Thành Tiền", fontInDam, brush, new PointF(620, 200));

            g.DrawLine(new Pen(Color.Black, 1), 50, 230, 750, 230); // Kẻ đường gạch mỏng

            // 6. Lấy chi tiết hóa đơn và In từng dòng
            var dsChiTiet = context.ChiTietHoaDon.Where(c => c.HoaDonID == id).ToList();
            int toaDoY = 240; // Tọa độ Y bắt đầu in danh sách

            foreach (var ct in dsChiTiet)
            {
                // Phân biệt Hosting hay Tên miền
                string tenDichVu = "";
                if (ct.GoiHostingID != null)
                {
                    var hosting = context.GoiHosting.Find(ct.GoiHostingID);
                    tenDichVu = hosting != null ? hosting.TenGoi : "Hosting";
                }
                else if (ct.TenMienID != null)
                {
                    var tenmien = context.TenMien.Find(ct.TenMienID);
                    // Dùng TenMienCuaKhach hoặc TenDuoi tùy bảng DB của ní nha
                    tenDichVu = tenmien != null ? tenmien.TenDuoi : "Tên miền";
                }

                // Tính tiền
                int soLuong = Convert.ToInt32(ct.SoLuong); // Lấy thuộc tính SoLuong
                double donGia = Convert.ToDouble(ct.DonGia); // Lấy thuộc tính DonGia
                double thanhTien = soLuong * donGia;

                // In ra giấy
                g.DrawString(tenDichVu, fontThuong, brush, new PointF(50, toaDoY));
                g.DrawString(soLuong.ToString(), fontThuong, brush, new PointF(420, toaDoY));
                g.DrawString(donGia.ToString("N0"), fontThuong, brush, new PointF(500, toaDoY));
                g.DrawString(thanhTien.ToString("N0"), fontThuong, brush, new PointF(620, toaDoY));

                toaDoY += 30; // Cộng dồn tọa độ Y để dòng sau tự rớt xuống dưới
            }

            // 7. Kẻ đường chốt và tính Tổng tiền
            toaDoY += 20;
            g.DrawLine(new Pen(Color.Black, 2), 50, toaDoY, 750, toaDoY);

            double tongTienHD = Convert.ToDouble(hd.TongTien);
            g.DrawString($"TỔNG TIỀN: {tongTienHD.ToString("N0")} VNĐ", fontInDam, brush, new PointF(450, toaDoY + 20));
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // Kiểm tra xem có click đúng vào cột Link không 
                // (Lưu ý: Nếu tên cột "Xem chi tiết" của ní đặt khác thì sửa lại chữ "colXemChiTiet" cho khớp nha)
                if (e.RowIndex >= 0 && dataGridView.Columns[e.ColumnIndex].Name == "colXemChiTiet")
                {
                    // Lấy ID hóa đơn
                    int idHoaDonClick = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells[0].Value);

                    // Mở form chi tiết lên và truyền ID qua
                    using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(idHoaDonClick))
                    {
                        chiTiet.ShowDialog();
                        LoadDataGridView(); // Đóng form thì load lại lưới
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở chi tiết: " + ex.Message);
            }
        }
    }
}
