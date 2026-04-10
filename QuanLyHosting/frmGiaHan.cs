using ClosedXML.Excel;
using Microsoft.VisualBasic.Devices;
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
    public partial class frmGiaHan : Form
    {
        public frmGiaHan()
        {
            InitializeComponent();
            cboKhachHang.Leave += cboKhachHang_Leave;
            cboLoaiDichVu.Leave += cboLoaiDichVu_Leave;
            cboDoiTuong.Leave += cboDoiTuong_Leave;
            numSoTien.Leave += numSoTien_Leave;
        }
        QLHTDbContext context = new QLHTDbContext();
        int id = 0; // Biến id dùng chung cho mọi form
        ErrorProvider ep = new ErrorProvider();
        private void dtpNgayHetHan_ValueChanged(object sender, EventArgs e)
        {

        }


        private void frmGiaHan_Load(object sender, EventArgs e)
        {
            // Nạp danh sách Khách Hàng
            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.DisplayMember = "HoVaTen";
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.SelectedIndex = -1;

            // Nạp 3 sự lựa chọn vào Loại Dịch Vụ
            cboLoaiDichVu.Items.Clear();
            cboLoaiDichVu.Items.Add("Website");
            cboLoaiDichVu.Items.Add("Tên Miền");
            cboLoaiDichVu.Items.Add("Gói Hosting");
            cboLoaiDichVu.SelectedIndex = -1;

            numSoNam.Value = 1;
            numSoTien.Value = 0;

            LoadGridGiaHan();
            BatTatChucNang(false);
        }
        private void LoadGridGiaHan(string keyword = "")
        {
            dgvGiaHan.AutoGenerateColumns = false;

            var query = context.GiaHanTaiKhoan.AsQueryable();

            // Chức năng Tìm kiếm: Nếu có chữ tìm kiếm thì lọc theo tên khách
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(g => g.KhachHang.HoVaTen.Contains(keyword));
            }

            var dsGiaHan = query.ToList().Select(g => new
            {
                ID = g.ID,
                TenKhachHang = g.KhachHang != null ? g.KhachHang.HoVaTen : "Không rõ",
                LoaiDichVu = g.DichVuGiaHan,
                TenDichVu = GetTenDichVu(g.DichVuGiaHan, g.DichVuID),
                SoNam = (g.NgayHetHanMoi.Year - g.NgayGiaHan.Year),
                SoTien = g.SoTien,
                NgayHetHanMoi = g.NgayHetHanMoi
            }).ToList();

            dgvGiaHan.DataSource = dsGiaHan;
        }
        private string GetTenDichVu(string loai, int dichVuID)
        {
            if (loai == "Website") { var w = context.Website.Find(dichVuID); return w != null ? w.TenMienCuaKhach : ""; }
            if (loai == "Tên Miền") { var t = context.TenMien.Find(dichVuID); return t != null ? t.TenDuoi : ""; }
            if (loai == "Gói Hosting") { var h = context.GoiHosting.Find(dichVuID); return h != null ? h.TenGoi : ""; }
            return "";
        }
        private void BatTatChucNang(bool dangCapNhat)
        {
            cboKhachHang.Enabled = dangCapNhat;
            cboLoaiDichVu.Enabled = dangCapNhat;
            cboDoiTuong.Enabled = dangCapNhat;
            numSoNam.Enabled = dangCapNhat;
            numSoTien.Enabled = dangCapNhat;

            btnLuu.Enabled = dangCapNhat;
            btnThem.Enabled = !dangCapNhat;
            btnSua.Enabled = !dangCapNhat;
            btnXoa.Enabled = !dangCapNhat;
        }
        private void cboLoaiDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoaiDichVu.SelectedItem == null) return;
            string loai = cboLoaiDichVu.SelectedItem.ToString();

            if (loai == "Website")
            {
                cboDoiTuong.DataSource = context.Website.ToList();
                cboDoiTuong.DisplayMember = "TenMienCuaKhach";
                cboDoiTuong.ValueMember = "ID";
            }
            else if (loai == "Tên Miền")
            {
                cboDoiTuong.DataSource = context.TenMien.ToList();
                cboDoiTuong.DisplayMember = "TenDuoi";
                cboDoiTuong.ValueMember = "ID";
            }
            else if (loai == "Gói Hosting")
            {
                cboDoiTuong.DataSource = context.GoiHosting.ToList();
                cboDoiTuong.DisplayMember = "TenGoi";
                cboDoiTuong.ValueMember = "ID";
            }

            cboDoiTuong.SelectedIndex = -1;
            dtpNgayHetHanCu.Value = DateTime.Now;
            dtpNgayHetHanMoi.Value = DateTime.Now.AddYears(1);
        }

        private void cboDoiTuong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDoiTuong.SelectedValue != null && cboDoiTuong.SelectedValue is int objId && cboLoaiDichVu.SelectedItem != null)
            {
                string loai = cboLoaiDichVu.SelectedItem.ToString();
                DateTime ngayCu = DateTime.Now;

                // Moi ngày hết hạn cũ dưới DB lên
                if (loai == "Website")
                {
                    var web = context.Website.Find(objId);
                    if (web != null && web.NgayHetHan.HasValue) ngayCu = web.NgayHetHan.Value;
                }
                else if (loai == "Tên Miền") { /* Nếu Tên miền có Ngày hết hạn thì xử lý ở đây */ }
                else if (loai == "Gói Hosting") { /* Nếu Hosting có Ngày hết hạn thì xử lý ở đây */ }

                dtpNgayHetHanCu.Value = ngayCu;
                dtpNgayHetHanMoi.Value = ngayCu.AddYears((int)numSoNam.Value);
            }
        }

        private void numSoNam_ValueChanged(object sender, EventArgs e)
        {
            dtpNgayHetHanMoi.Value = dtpNgayHetHanCu.Value.AddYears((int)numSoNam.Value);
        }

        private void dgvGiaHan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = Convert.ToInt32(dgvGiaHan.Rows[e.RowIndex].Cells[0].Value);
                var gh = context.GiaHanTaiKhoan.Find(id);
                if (gh != null)
                {
                    cboKhachHang.SelectedValue = gh.KhachHangID;
                    cboLoaiDichVu.Text = gh.DichVuGiaHan;
                    cboDoiTuong.SelectedValue = gh.DichVuID;
                    numSoTien.Value = gh.SoTien;
                    dtpNgayHetHanMoi.Value = gh.NgayHetHanMoi;

                    // Tính ngược lại số năm dựa trên ngày mới và ngày cũ
                    int soNam = gh.NgayHetHanMoi.Year - gh.NgayGiaHan.Year;
                    if (soNam > 0) numSoNam.Value = soNam;
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            cboKhachHang.SelectedIndex = -1;
            cboLoaiDichVu.SelectedIndex = -1;
            cboDoiTuong.DataSource = null;
            numSoNam.Value = 1;
            numSoTien.Value = 0;
            id = 0;
            ep.Clear(); // Tắt hết đèn đỏ báo lỗi
            BatTatChucNang(true);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (id > 0) BatTatChucNang(true);
            else MessageBox.Show("Chọn 1 dòng ở dưới để sửa nha bạn!");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedIndex == -1 || cboDoiTuong.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn phải chọn đủ Khách Hàng và Dịch Vụ cần gia hạn nha!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (numSoNam.Value <= 0)
            {
                MessageBox.Show("Gia hạn thì phải lớn hơn 0 năm chứ!", "Bắt bẻ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // HỎI LẠI TRƯỚC KHI CHỐT
            if (MessageBox.Show($"Xác nhận gia hạn dịch vụ này thêm {numSoNam.Value} năm?", "Chốt đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return; // Quay xe
            }

            int dichVuID = (int)cboDoiTuong.SelectedValue;
            string loai = cboLoaiDichVu.Text;

            if (id == 0) // THÊM MỚI
            {
                GiaHanTaiKhoan ghMoi = new GiaHanTaiKhoan();
                ghMoi.KhachHangID = (int)cboKhachHang.SelectedValue;
                ghMoi.DichVuGiaHan = loai;
                ghMoi.DichVuID = dichVuID;
                ghMoi.NgayGiaHan = DateTime.Now;
                ghMoi.NgayHetHanMoi = dtpNgayHetHanMoi.Value;
                ghMoi.SoTien = numSoTien.Value;
                context.GiaHanTaiKhoan.Add(ghMoi);

                // Cập nhật lại ngày vô bảng gốc
                if (loai == "Website")
                {
                    var web = context.Website.Find(dichVuID);
                    if (web != null) web.NgayHetHan = dtpNgayHetHanMoi.Value;
                }
                // (Làm tương tự cho Tên miền / Hosting nếu bảng đó có cột Ngày Hết Hạn)

                MessageBox.Show("Gia hạn thành công! Tiền đã vào túi!");
            }
            else // SỬA
            {
                var ghCu = context.GiaHanTaiKhoan.Find(id);
                if (ghCu != null)
                {
                    ghCu.KhachHangID = (int)cboKhachHang.SelectedValue;
                    ghCu.SoTien = numSoTien.Value;
                    MessageBox.Show("Cập nhật lại lịch sử thành công!");
                }
            }

            context.SaveChanges();
            LoadGridGiaHan();
            BatTatChucNang(false);
            ep.Clear();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (id > 0 && MessageBox.Show("Xóa lịch sử gia hạn này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var gh = context.GiaHanTaiKhoan.Find(id);
                if (gh != null)
                {
                    context.GiaHanTaiKhoan.Remove(gh);
                    context.SaveChanges();
                    LoadGridGiaHan();
                    btnHuyBo_Click(null, null);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmGiaHan_Load(sender, e);
            ep.Clear();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (dgvGiaHan.Rows.Count == 0) return;
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel|*.xlsx", FileName = "LichSuGiaHan.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var wb = new XLWorkbook();
                    var ws = wb.Worksheets.Add("LichSuGiaHan");

                    // Vẽ tiêu đề cột
                    for (int i = 0; i < dgvGiaHan.Columns.Count; i++)
                        ws.Cell(1, i + 1).Value = dgvGiaHan.Columns[i].HeaderText;

                    // Vẽ dữ liệu
                    for (int i = 0; i < dgvGiaHan.Rows.Count; i++)
                        for (int j = 0; j < dgvGiaHan.Columns.Count; j++)
                            ws.Cell(i + 2, j + 1).Value = dgvGiaHan.Rows[i].Cells[j].Value?.ToString();

                    ws.Columns().AdjustToContents();
                    wb.SaveAs(sfd.FileName);
                    MessageBox.Show("Xuất file Excel thành công rực rỡ!", "Thông báo");
                }
            }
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
                            var rows = sheet.RangeUsed().RowsUsed().Skip(1); // Bỏ qua cái dòng tiêu đề (dòng 1)
                            int count = 0;

                            foreach (var row in rows)
                            {
                                try
                                {
                                    // 1. Đọc dữ liệu từ các cột Excel (Dựa theo thứ tự cột trên lưới dgvGiaHan của ní)
                                    // Cột 1 là ID (Bỏ qua vì khi thêm mới SQL sẽ tự đẻ ra ID khác)
                                    string tenKH = row.Cell(2).GetValue<string>()?.Trim();
                                    string loaiDV = row.Cell(3).GetValue<string>()?.Trim();
                                    string tenDV = row.Cell(4).GetValue<string>()?.Trim();
                                    // Cột 5 là Số năm (Mình không lưu số năm, mình lưu Ngày hết hạn mới)
                                    decimal soTien = row.Cell(6).GetValue<decimal>();

                                    // Đọc ngày hết hạn mới (Nếu lỗi không đọc được thì mặc định là lấy ngày hôm nay + 1 năm)
                                    DateTime ngayHetHanMoi;
                                    if (!DateTime.TryParse(row.Cell(7).Value.ToString(), out ngayHetHanMoi))
                                        ngayHetHanMoi = DateTime.Now.AddYears(1);

                                    // ==========================================
                                    // 2. TRUY LÙNG ID TRONG DATABASE
                                    // ==========================================

                                    // Tìm ID Khách hàng
                                    var kh = context.KhachHang.FirstOrDefault(x => x.HoVaTen == tenKH);
                                    if (kh == null) continue; // Khách này không có trong DB thì bỏ qua, đọc dòng tiếp theo

                                    // Tìm ID Dịch vụ
                                    int dichVuID = 0;
                                    if (loaiDV == "Website")
                                    {
                                        var web = context.Website.FirstOrDefault(w => w.TenMienCuaKhach == tenDV);
                                        if (web != null) dichVuID = web.ID;
                                    }
                                    else if (loaiDV == "Tên Miền")
                                    {
                                        var tm = context.TenMien.FirstOrDefault(t => t.TenDuoi == tenDV);
                                        if (tm != null) dichVuID = tm.ID;
                                    }
                                    else if (loaiDV == "Gói Hosting")
                                    {
                                        var host = context.GoiHosting.FirstOrDefault(h => h.TenGoi == tenDV);
                                        if (host != null) dichVuID = host.ID;
                                    }

                                    if (dichVuID == 0) continue; // Tìm không ra dịch vụ cũng bỏ qua luôn

                                    // ==========================================
                                    // 3. TẠO BIÊN LAI GIA HẠN VÀ LƯU VÀO DB
                                    // ==========================================
                                    GiaHanTaiKhoan ghMoi = new GiaHanTaiKhoan
                                    {
                                        KhachHangID = kh.ID,
                                        DichVuGiaHan = loaiDV,
                                        DichVuID = dichVuID,
                                        NgayGiaHan = DateTime.Now,
                                        NgayHetHanMoi = ngayHetHanMoi,
                                        SoTien = soTien
                                    };
                                    context.GiaHanTaiKhoan.Add(ghMoi);

                                    // 4. Cập nhật lại ngày vào bảng gốc luôn cho đồng bộ
                                    if (loaiDV == "Website")
                                    {
                                        var web = context.Website.Find(dichVuID);
                                        if (web != null) web.NgayHetHan = ngayHetHanMoi;
                                    }
                                    // (Bỏ comment bên dưới nếu bảng Tên Miền / Hosting của ní có cột NgayHetHan)
                                    // else if (loaiDV == "Tên Miền") { var tm = context.TenMien.Find(dichVuID); if(tm != null) tm.NgayHetHan = ngayHetHanMoi; }
                                    // else if (loaiDV == "Gói Hosting") { var ht = context.GoiHosting.Find(dichVuID); if(ht != null) ht.NgayHetHan = ngayHetHanMoi; }

                                    count++;
                                }
                                catch { continue; } // Dòng nào Excel bị lỗi (ví dụ chữ thay vì số) thì cho nó lướt qua luôn, không làm sập phần mềm
                            }

                            context.SaveChanges();
                            MessageBox.Show($"Đã nạp thành công {count} lượt gia hạn từ file Excel vào phần mềm!", "Thành công mỹ mãn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadGridGiaHan(); // Load lại lưới chính để ngắm thành quả
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file Excel: " + ex.Message, "Sự cố", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static class Prompt
        {
            public static string ShowDialog(string text, string caption)
            {
                Form prompt = new Form() { Width = 400, Height = 150, FormBorderStyle = FormBorderStyle.FixedDialog, Text = caption, StartPosition = FormStartPosition.CenterScreen };
                Label textLabel = new Label() { Left = 20, Top = 20, Text = text, Width = 350 };
                TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 340 };
                Button confirmation = new Button() { Text = "Tìm ngay", Left = 260, Width = 100, Top = 80, DialogResult = DialogResult.OK };
                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(textBox);
                prompt.Controls.Add(confirmation);
                prompt.AcceptButton = confirmation;
                return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
            }
        }

        private void cboKhachHang_Leave(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedIndex == -1) ep.SetError(cboKhachHang, "Bạn quên chọn Khách hàng kìa!");
            else ep.SetError(cboKhachHang, "");
        }

        private void cboLoaiDichVu_Leave(object sender, EventArgs e)
        {
            if (cboLoaiDichVu.SelectedIndex == -1) ep.SetError(cboLoaiDichVu, "Chưa chọn loại dịch vụ (Hosting/Tên miền)!");
            else ep.SetError(cboLoaiDichVu, "");
        }

        private void cboDoiTuong_Leave(object sender, EventArgs e)
        {
            if (cboDoiTuong.SelectedIndex == -1) ep.SetError(cboDoiTuong, "Gia hạn cho món nào phải chọn cụ thể nha!");
            else ep.SetError(cboDoiTuong, "");
        }

        private void numSoTien_Leave(object sender, EventArgs e)
        {
            if (numSoTien.Value <= 0) ep.SetError(numSoTien, "Nhớ thu tiền khách nha, đừng cho gia hạn chùa!");
            else ep.SetError(numSoTien, "");
        }
    }
}
