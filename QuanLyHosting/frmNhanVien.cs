using BCrypt.Net; // Thêm using cho BCrypt
using ClosedXML.Excel;
using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;


namespace QuanLyHosting
{
    public partial class frmNhanVien : Form
    {
        public frmNhanVien()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext();
        bool xuLyThem = false;
        int id = 0;

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            // BƯỚC QUAN TRỌNG: Dùng Select để chỉ lấy những gì cần hiện lên màn hình
            cboQuyenHan.Items.Clear();
            cboQuyenHan.Items.Add("Quản trị");
            cboQuyenHan.Items.Add("Kế toán");
            cboQuyenHan.Items.Add("Nhân viên bán hàng");

            var dsHienThi = context.NhanVien.Select(x => new
            {
                ID = x.ID,
                HoVaTen = x.HoVaTen,
                DienThoai = x.DienThoai,
                Email = x.Email, // 👉 CHÈN THÊM DÒNG NÀY NÈ NÍ
                DiaChi = x.DiaChi,
                NgaySinh = x.NgaySinh,
                TenDangNhap = x.TenDangNhap,
                QuyenHan = x.QuyenHan == 1 ? "Quản trị" : (x.QuyenHan == 2 ? "Kế toán" : "Nhân viên bán hàng")
            }).ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = dsHienThi;

            // Thiết lập cho DataGridView
            dataGridView.DataSource = bs;

            // Đổi tên tiêu đề cột cho tiếng Việt có dấu cho chuyên nghiệp
            dataGridView.Columns["HoVaTen"].HeaderText = "Họ và Tên";
            dataGridView.Columns["DienThoai"].HeaderText = "Điện thoại";
            dataGridView.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dataGridView.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            dataGridView.Columns["QuyenHan"].HeaderText = "Quyền hạn";

            // Ẩn cột ID nếu ní không muốn hiện
            if (dataGridView.Columns["ID"] != null) dataGridView.Columns["STT"].Visible = false;

            // Binding dữ liệu ngược lại TextBox (để click vào dòng là hiện lên ô nhập)
            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bs, "HoVaTen", false, DataSourceUpdateMode.Never);

            // Nạp lại danh sách vào ComboBox (đảm bảo không bị trống)

        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtEmail.Enabled = giaTri;
            dateNgaySinh.Enabled = giaTri;
            txtTenDangNhap.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboQuyenHan.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }
        private void LoadNhanVien()
        {
            // Tạo context mới để đảm bảo dữ liệu luôn mới nhất
            using (var db = new QLHTDbContext())
            {
                var ds = db.NhanVien.Select(x => new
                {
                    Mã = x.ID,
                    Họ_Tên = x.HoVaTen,
                    SĐT = x.DienThoai,
                    Địa_Chỉ = x.DiaChi,
                    Email = x.Email,
                    Ngay_Sinh = x.NgaySinh,
                    Tài_Khoản = x.TenDangNhap,
                    Quyền = x.QuyenHan == 1 ? "Quản trị" : "Nhân viên"
                }).ToList();

                BindingSource bs = new BindingSource();
                bs.DataSource = ds;
                dataGridView.DataSource = bs;

                // Làm mới Binding cho các TextBox
                txtHoVaTen.DataBindings.Clear();
                txtHoVaTen.DataBindings.Add("Text", bs, "Họ_Tên", false, DataSourceUpdateMode.Never);
                txtDiaChi.DataBindings.Clear();
                txtDiaChi.DataBindings.Add("Text", bs, "Địa_Chỉ", false, DataSourceUpdateMode.Never);
                txtEmail.DataBindings.Clear();
                txtEmail.DataBindings.Add("Text", bs, "Email", false, DataSourceUpdateMode.Never);
                txtDienThoai.DataBindings.Clear();
                txtDienThoai.DataBindings.Add("Text", bs, "SĐT", false, DataSourceUpdateMode.Never);
                txtTenDangNhap.DataBindings.Clear();
                txtTenDangNhap.DataBindings.Add("Text", bs, "Tài_Khoản", false, DataSourceUpdateMode.Never);
                dateNgaySinh.DataBindings.Clear();
                dateNgaySinh.DataBindings.Add("Value", bs, "Ngay_Sinh", false, DataSourceUpdateMode.Never);
                cboQuyenHan.DataBindings.Clear();
                cboQuyenHan.DataBindings.Add("Text", bs, "Quyền", false, DataSourceUpdateMode.Never);
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true; // Phải có dòng này thì nút Lưu mới biết là đang Thêm mới
            BatTatChucNang(true);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            dateNgaySinh.Value = DateTime.Now; // Mặc định ngày sinh là ngày hiện tại
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.SelectedIndex = 0;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["STT"].Value.ToString());
                NhanVien nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    context.NhanVien.Remove(nv);
                }
                context.SaveChanges();
                frmNhanVien_Load(sender, e);
                if (dataGridView.CurrentRow == null)
                {
                    MessageBox.Show("Bạn phải chọn 1 nhân viên dưới lưới trước nha!", "Nhắc nhở");
                    return;
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["STT"].Value.ToString());
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Bạn phải chọn 1 nhân viên dưới lưới trước nha!", "Nhắc nhở");
                return;
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            // 1. Kiểm tra trống
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
                MessageBox.Show("Vui lòng nhập họ tên!", "Lỗi");
            else if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Lỗi");
            else if (cboQuyenHan.SelectedIndex == -1)
                MessageBox.Show("Vui lòng chọn quyền hạn!", "Lỗi");
            else
            {
                try
                {
                    // CHỖ SỬA 1: Khai báo biến xét 3 quyền hạn dựa vào text của ComboBox
                    int quyenLuu = 3; // Mặc định 3 là Nhân viên bán hàng
                    if (cboQuyenHan.Text == "Quản trị") quyenLuu = 1;
                    else if (cboQuyenHan.Text == "Kế toán") quyenLuu = 2;

                    if (xuLyThem)
                    {
                        if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                            MessageBox.Show("Vui lòng nhập mật khẩu!", "Lỗi");
                        else
                        {
                            NhanVien nv = new NhanVien();
                            nv.HoVaTen = txtHoVaTen.Text;
                            nv.DienThoai = txtDienThoai.Text;
                            nv.DiaChi = txtDiaChi.Text;
                            nv.TenDangNhap = txtTenDangNhap.Text;
                            nv.Email = txtEmail.Text;
                            nv.NgaySinh = dateNgaySinh.Value.ToString("yyyy-MM-dd");
                            nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text);

                            // CHỖ SỬA 2: Gán quyền mới xét ở trên vào DB
                            nv.QuyenHan = quyenLuu;

                            context.NhanVien.Add(nv);
                            context.SaveChanges();
                        }
                    }
                    else // Trường hợp SỬA
                    {
                        var nv = context.NhanVien.Find(id);
                        if (nv != null)
                        {
                            nv.HoVaTen = txtHoVaTen.Text;
                            nv.DienThoai = txtDienThoai.Text;
                            nv.DiaChi = txtDiaChi.Text;
                            nv.TenDangNhap = txtTenDangNhap.Text;
                            nv.Email = txtEmail.Text;
                            nv.NgaySinh = dateNgaySinh.Value.ToString("yyyy-MM-dd");

                            // CHỖ SỬA 3: Gán quyền mới xét ở trên vào DB khi Sửa
                            nv.QuyenHan = quyenLuu;

                            if (!string.IsNullOrEmpty(txtMatKhau.Text))
                            {
                                nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text);
                            }

                            context.NhanVien.Update(nv);
                            context.SaveChanges();
                        }
                    }
                    frmNhanVien_Load(sender, e);
                    MessageBox.Show("Lưu thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    string loiThucSu = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    MessageBox.Show("Lỗi: " + loiThucSu);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmNhanVien_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        bool KiemTraDuLieu()
        {

            // Họ tên
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên", "Lỗi");
                txtHoVaTen.Focus();
                return false;
            }
            // SĐT
            if (!string.IsNullOrWhiteSpace(txtDienThoai.Text))
            {
                string pattern = @"^\d{10}$"; // Giả sử SĐT phải là 10 chữ số
                if (!Regex.IsMatch(txtDienThoai.Text, pattern))
                {
                    MessageBox.Show("Số điện thoại không hợp lệ. Vui lòng nhập 10 chữ số.", "Lỗi");
                    txtDienThoai.Focus();
                    return false;
                }
            }
            // Địa chỉ
            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ", "Lỗi");
                txtDiaChi.Focus();
                return false;
            }

            //Email
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!Regex.IsMatch(txtEmail.Text, emailPattern))
                {
                    MessageBox.Show("Email không hợp lệ. Vui lòng nhập đúng định dạng email.", "Lỗi");
                    txtEmail.Focus();
                    return false;
                }
            }
            // Địa chỉ
            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ", "Lỗi");
                txtDiaChi.Focus();
                return false;
            }
            //Ngay sinh
            if (dateNgaySinh.Value > DateTime.Now)
            {
                MessageBox.Show("Ngày sinh không thể lớn hơn ngày hiện tại.", "Lỗi");
                dateNgaySinh.Focus();
                return false;
            }
            return true;
        }

        private void txtSDT_TextChanged(object sender, KeyPressEventArgs e)
        {

        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu người dùng nhập (chuyển về chữ thường để tìm cho dễ)
            string hoTen = txtHoVaTen.Text.Trim().ToLower();
            string sdt = txtDienThoai.Text.Trim();
            string email = txtEmail.Text.Trim().ToLower();

            // Nếu người ta bỏ trống hết mà bấm Tìm thì mình load lại danh sách gốc
            if (string.IsNullOrEmpty(hoTen) && string.IsNullOrEmpty(sdt) && string.IsNullOrEmpty(email))
            {
                LoadNhanVien(); // Gọi lại hàm load lưới của ní
                return;
            }

            using (var db = new QLHTDbContext())
            {
                // 2. Bộ lọc thông minh: Ô nào có chữ thì lọc theo ô đó
                var dsTimKiem = db.NhanVien
                    .Where(nv =>
                        (string.IsNullOrEmpty(hoTen) || nv.HoVaTen.ToLower().Contains(hoTen)) &&
                        (string.IsNullOrEmpty(sdt) || nv.DienThoai.Contains(sdt)) &&
                        (string.IsNullOrEmpty(email) || nv.Email.ToLower().Contains(email))
                    )
                    .Select(x => new
                    {
                        Mã = x.ID,
                        Họ_Tên = x.HoVaTen,
                        SĐT = x.DienThoai,
                        Địa_Chỉ = x.DiaChi,
                        Tài_Khoản = x.TenDangNhap,
                        Quyền = x.QuyenHan == 1 ? "Quản trị" : "Nhân viên"
                    }).ToList();

                // 3. Đổ kết quả ra lưới
                BindingSource bs = new BindingSource();
                bs.DataSource = dsTimKiem;
                dataGridView.DataSource = bs;

                // 4. Thông báo kết quả
                if (dsTimKiem.Count > 0)
                    MessageBox.Show($"Tìm thấy {dsTimKiem.Count} nhân viên khớp thông tin!", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Tìm không ra ai hết ní ơi! Đổi từ khóa khác thử xem.", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        using (var wb = new XLWorkbook(ofd.FileName))
                        {
                            var rows = wb.Worksheet(1).RangeUsed().RowsUsed().Skip(1);
                            int count = 0;

                            foreach (var row in rows)
                            {
                                try
                                {
                                    if (row.Cell(2).IsEmpty()) continue;

                                    string hoTen = row.Cell(2).GetValue<string>()?.Trim();
                                    string sdt = row.Cell(3).GetValue<string>()?.Trim();
                                    string diaChi = row.Cell(4).GetValue<string>()?.Trim();
                                    string email = row.Cell(5).GetValue<string>()?.Trim();
                                    string tenDN = row.Cell(6).GetValue<string>()?.Trim(); // Tên ĐN là cột 6
                                    string quyenChu = row.Cell(7).GetValue<string>()?.Trim(); // Quyền là cột 7

                                    // Kiểm tra trùng Tên đăng nhập
                                    if (!context.NhanVien.Any(x => x.TenDangNhap == tenDN))
                                    {
                                        NhanVien nv = new NhanVien
                                        {
                                            HoVaTen = hoTen,
                                            DienThoai = sdt,
                                            DiaChi = diaChi,
                                            TenDangNhap = tenDN,
                                            NgaySinh = DateTime.Now.ToString("yyyy-MM-dd"), // Không có trong Excel thì để ngày hiện tại
                                            Email = "", // Không có trong Excel thì để trống
                                            MatKhau = BCrypt.Net.BCrypt.HashPassword("123"), // Mật khẩu mặc định
                                            QuyenHan = (quyenChu == "Quản trị") ? 1 : 0
                                        };
                                        context.NhanVien.Add(nv);
                                        count++;
                                    }
                                }
                                catch { continue; }
                            }
                            context.SaveChanges();
                            MessageBox.Show($"Đã nhập thành công {count} nhân viên!");
                            frmNhanVien_Load(sender, e);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi nhập file: " + ex.Message); }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        DataTable table = new DataTable();
                        // Thiết kế 6 cột chuẩn bài
                        table.Columns.Add("ID", typeof(int));
                        table.Columns.Add("Họ Tên", typeof(string));
                        table.Columns.Add("Điện thoại", typeof(string));
                        table.Columns.Add("Địa chỉ", typeof(string));
                        table.Columns.Add("Tên đăng nhập", typeof(string));
                        table.Columns.Add("Ngày sinh", typeof(string));
                        table.Columns.Add("Email", typeof(string));
                        table.Columns.Add("Quyền hạn", typeof(string));

                        var ds = context.NhanVien.ToList();
                        foreach (var nv in ds)
                        {
                            // Chuyển số 1/0 thành chữ cho người ta dễ đọc
                            string quyen = nv.QuyenHan == 1 ? "Quản trị" : (nv.QuyenHan == 2 ? "Kế toán" : "Nhân viên bán hàng");

                            // CHỖ NÀY QUAN TRỌNG: Chỉ add đúng 6 giá trị tương ứng 6 cột trên
                            table.Rows.Add(nv.ID, nv.HoVaTen, nv.DienThoai, nv.DiaChi, nv.TenDangNhap, nv.Email, quyen);
                        }

                        using (var wb = new XLWorkbook())
                        {
                            wb.Worksheets.Add(table, "NhanVien").Columns().AdjustToContents();
                            wb.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Xuất danh sách nhân viên thành công rồi nhé ní!");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi xuất file: " + ex.Message); }
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dateNgaySinh_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtTenDangNhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy cái dòng mà ní vừa click chuột vào
                DataGridViewRow row = dataGridView.Rows[e.RowIndex];

                // 1. Lưu lại ID của nhân viên đang chọn (để lát nữa bấm nút Sửa hoặc Xóa còn biết là ai)
                id = Convert.ToInt32(row.Cells["STT"].Value);

                // 2. Bắn dữ liệu từ lưới lên các ô TextBox tương ứng
                txtHoVaTen.Text = row.Cells["HoVaTen"].Value?.ToString();
                txtDienThoai.Text = row.Cells["DienThoai"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                dateNgaySinh.Value = DateTime.TryParse(row.Cells["NgaySinh"].Value?.ToString(), out DateTime ns) ? ns : DateTime.Now;
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
                txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value?.ToString();

                // 3. Xử lý ComboBox Quyền Hạn
                cboQuyenHan.Text = row.Cells["QuyenHan"].Value?.ToString();

                // 4. Mật khẩu thì KHÔNG lôi lên vì lý do bảo mật, cứ để trống. 
                // (Khi nào Sửa mà có gõ pass mới thì cập nhật, không thì DB tự giữ pass cũ)
                txtMatKhau.Text = "";
            }
        }
    }
}
