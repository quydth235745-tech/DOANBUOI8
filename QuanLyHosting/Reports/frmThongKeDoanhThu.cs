using Microsoft.Reporting.WinForms;
using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyHosting.Reports
{
    public partial class frmThongKeDoanhThu : Form
    {
        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext();
        QLHTDataSet.DanhSachHoaDonDataTable doanhThuDataTable = new QLHTDataSet.DanhSachHoaDonDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net10.0-windows", "Reports");
        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy dữ liệu từ CSDL
                var dsDoanhThu = context.HoaDon.Select(h => new
                {
                    ID = h.ID,
                    NhanVienID = h.NhanVienID,
                    HoVaTenNhanVien = h.NhanVien.HoVaTen,
                    KhachHangID = h.KhachHangID,
                    HoVaTenKhachHang = h.KhachHang.HoVaTen,
                    NgayLap = h.NgayLap,
                    TongTien = h.TongTien
                }).ToList();

                // 2. Đổ dữ liệu vào DataTable
                QLHTDataSet.DanhSachHoaDonDataTable dt = new QLHTDataSet.DanhSachHoaDonDataTable();
                dt.Clear();

                foreach (var r in dsDoanhThu)
                {
                    // DÙNG CONVERT LÀ CHÂN ÁI: Nó sẽ tự động hiểu và không bao giờ bị gạch đỏ nữa
                    int id = Convert.ToInt32(r.ID);
                    int nvID = Convert.ToInt32(r.NhanVienID);
                    string tenNV = Convert.ToString(r.HoVaTenNhanVien);
                    int khID = Convert.ToInt32(r.KhachHangID);
                    string tenKH = Convert.ToString(r.HoVaTenKhachHang);

                    string ghiChu = ""; // Cột GhiChuHoaDon thứ 6 trong DataSet, truyền rỗng cho nó

                    // Riêng ngày lập mình đổi nó ra String để in cho đẹp
                    string ngay = r.NgayLap != null ? Convert.ToDateTime(r.NgayLap).ToString("dd/MM/yyyy") : "";

                    double tien = Convert.ToDouble(r.TongTien);

                    // 3. TRUYỀN VÀO HÀM (Đúng 8 cột y xì đúc DataSet)
                    dt.AddDanhSachHoaDonRow(id, nvID, tenNV, khID, tenKH, ghiChu, ngay, tien);
                }

                // 4. Cấu hình ReportDataSource
                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "DoanhThu";
                reportDataSource.Value = dt;

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);
                reportViewer1.LocalReport.ReportPath = System.IO.Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");

                ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", "(Tất cả thời gian)");
                reportViewer1.LocalReport.SetParameters(reportParameter);

                // 5. Cấu hình hiển thị ReportViewer
                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                string loiChiTiet = ex.InnerException != null ? ex.InnerException.Message : ex.Message;

                MessageBox.Show("Có lỗi khi tạo báo cáo: \n" + loiChiTiet, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void btnLocKetQua_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy ngày từ công cụ chọn ngày (Cắt lấy đúng phần Date)
                DateTime tuNgay = dtpTuNgay.Value.Date;
                // Mẹo: Cộng thêm 1 ngày rồi trừ đi 1 tick để lấy đến đúng 23:59:59 của ngày kết thúc
                DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);

                // 2. Lấy dữ liệu CÓ KÈM ĐIỀU KIỆN LỌC NGÀY
                var dsDoanhThu = context.HoaDon
                    .Where(h => h.NgayLap >= tuNgay && h.NgayLap <= denNgay) // 👉 DÒNG ĂN TIỀN NẰM Ở ĐÂY
                    .Select(h => new
                    {
                        ID = h.ID,
                        NhanVienID = h.NhanVienID,
                        HoVaTenNhanVien = h.NhanVien.HoVaTen,
                        KhachHangID = h.KhachHangID,
                        HoVaTenKhachHang = h.KhachHang.HoVaTen,
                        NgayLap = h.NgayLap,
                        TongTien = h.TongTien
                    }).ToList();

                // 3. Đổ dữ liệu vào DataTable (Giữ nguyên cấu trúc xịn xò của ní)
                QLHTDataSet.DanhSachHoaDonDataTable dt = new QLHTDataSet.DanhSachHoaDonDataTable();
                dt.Clear();

                foreach (var r in dsDoanhThu)
                {
                    int id = Convert.ToInt32(r.ID);
                    int nvID = Convert.ToInt32(r.NhanVienID);
                    string tenNV = Convert.ToString(r.HoVaTenNhanVien);
                    int khID = Convert.ToInt32(r.KhachHangID);
                    string tenKH = Convert.ToString(r.HoVaTenKhachHang);
                    string ghiChu = "";
                    string ngay = r.NgayLap != null ? Convert.ToDateTime(r.NgayLap).ToString("dd/MM/yyyy") : "";
                    double tien = Convert.ToDouble(r.TongTien);

                    dt.AddDanhSachHoaDonRow(id, nvID, tenNV, khID, tenKH, ghiChu, ngay, tien);
                }

                // 4. Cấu hình ReportDataSource
                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "DoanhThu";
                reportDataSource.Value = dt;

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);
                reportViewer1.LocalReport.ReportPath = System.IO.Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");

                // 👉 5. TRUYỀN THAM SỐ CHỮ VÀO BÁO CÁO (Này trong PDF yêu cầu nè)
                ReportParameter reportParameter = new ReportParameter("MoTaKetQuaHienThi", "Từ ngày: " + dtpTuNgay.Value.ToString("dd/MM/yyyy") + " Đến ngày: " + dtpDenNgay.Value.ToString("dd/MM/yyyy"));
                reportViewer1.LocalReport.SetParameters(reportParameter);

                // 6. Cấu hình hiển thị ReportViewer
                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi lọc báo cáo: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            frmThongKeDoanhThu_Load(sender, e);
        }
    }
}
