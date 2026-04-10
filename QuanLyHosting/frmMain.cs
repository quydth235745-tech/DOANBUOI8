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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();

        }

        private void thôngTinToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void quảnLýToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        QLHTDbContext context = new QLHTDbContext(); // Khởi tạo DB
        frmDangNhap dangNhap = null; // Form đăng nhập
        string hoVaTenNhanVien = "";
        public void ChuaDangNhap()
        {
            // Mở nút Đăng nhập, Khóa nút Đăng xuất
            mnuDangNhap.Visible = true; //(Nếu ní có tạo nút Đăng nhập trên menu)
            mnuDangXuat.Visible = true;

            // KHÓA SẠCH CÁC MENU QUẢN LÝ
            mnuLoaiHosting.Enabled = false;
            mnuNhaCungCap.Enabled = false;
            mnuGoiHosting.Enabled = false;
            mnuTenMien.Enabled = false;
            mnuWebsite.Enabled = false;
            mnuGiaHan.Enabled = false;
            mnuKhachHang.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuHoaDon.Enabled = false;

            lblTrangThai.Text = "Chưa đăng nhập."; // In xuống góc dưới
        }
        public void QuyenQuanLy()
        {
            // Quản lý thì được xài HẾT, sáng đèn toàn bộ!
            mnuDangNhap.Visible = true;
            mnuDangXuat.Visible = true;

            mnuLoaiHosting.Enabled = true;
            mnuNhaCungCap.Enabled = true;
            mnuGoiHosting.Enabled = true;
            mnuTenMien.Enabled = true;
            mnuWebsite.Enabled = true;
            mnuGiaHan.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuNhanVien.Enabled = true; // Quản lý mới được coi Nhân viên
            mnuHoaDon.Enabled = true;

            lblTrangThai.Text = "Quản lý: " + hoVaTenNhanVien;
        }
        public void QuyenNhanVien()
        {
            // Nhân viên thì bị khóa bớt mấy cái nhạy cảm
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;

            mnuKhachHang.Enabled = true;
            mnuGiaHan.Enabled = true;
            mnuHoaDon.Enabled = true;

            // Khóa mấy cái quan trọng của sếp
            mnuLoaiHosting.Enabled = false;
            mnuNhaCungCap.Enabled = false;
            mnuNhanVien.Enabled = false; // Nhân viên không được quản lý nhân viên khác

            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        private void MoFormCon(Type typeForm)
        {
            foreach (Control ctrl in panel2.Controls)
            {
                if (ctrl.GetType() == typeForm)
                {
                    ctrl.BringToFront();
                    return;
                }
            }

            Form fCon = (Form)Activator.CreateInstance(typeForm);

            fCon.TopLevel = false;
            fCon.AutoScroll = true;
            fCon.FormBorderStyle = FormBorderStyle.None;
            fCon.Dock = DockStyle.Fill;
            panel2.Controls.Add(fCon);

            fCon.Show();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
        }
        private void DangNhap()
        {
        LamLai: // Điểm neo để quay lại nếu nhập sai (Theo đúng chuẩn tài liệu của ní)
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();

            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                // Lấy dữ liệu từ form Đăng nhập
                string tenDangNhap = dangNhap.txtTenDangNhap.Text;
                string matKhau = dangNhap.txtMatKhau.Text;

                // Kiểm tra rỗng
                if (tenDangNhap.Trim() == "")
                {
                    MessageBox.Show("Bạn chưa nhập Tên đăng nhập kìa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtTenDangNhap.Focus();
                    goto LamLai;
                }
                else if (matKhau.Trim() == "")
                {
                    MessageBox.Show("Quên nhập Mật khẩu rồi bạn ơi!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtMatKhau.Focus();
                    goto LamLai;
                }
                else
                {
                    // 🔥 CHỖ NÀY NÈ NÍ: Mở 1 kết nối MỚI TINH tới CSDL để check
                    using (QLHTDbContext freshContext = new QLHTDbContext())
                    {
                        // Lục trong CSDL xem có ông nhân viên nào tên này không (Dùng freshContext nha)
                        var nv = freshContext.NhanVien.Where(n => n.TenDangNhap == tenDangNhap).FirstOrDefault();

                        if (nv == null)
                        {
                            MessageBox.Show("Tên đăng nhập không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dangNhap.txtTenDangNhap.Focus();
                            goto LamLai;
                        }
                        else
                        {
                            if (BCrypt.Net.BCrypt.Verify(matKhau, nv.MatKhau))
                            {
                                hoVaTenNhanVien = nv.HoVaTen; // Lấy tên thật in ra màn hình
                                QLHTDbContext.taiKhoanDangDung = nv.TenDangNhap;

                                // Phân quyền
                                if (nv.QuyenHan == 1)
                                    QuyenQuanLy();
                                else
                                    QuyenNhanVien();
                                MessageBox.Show($"Chào mừng {hoVaTenNhanVien} đã đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Mật khẩu sai bét rồi ní!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                dangNhap.txtMatKhau.Focus();
                                goto LamLai;
                            }
                        }
                    } // Kết thúc using -> Tự động đóng kết nối mới
                }
            }
            else // NẾU BẤM NÚT HỦY BỎ
            {
                ChuaDangNhap(); // Trở về trạng thái khóa toàn tập
            }
        }
        private void mnuDangNhap_Click_1(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void mnuLoaiHosting_Click_1(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmLoaiHosting));
        }

        private void mnuNhaCungCap_Click_1(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmNhanCungCap));
        }

        private void mnuGoiHosting_Click_1(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmGoiHosting));
        }

        private void mnuTenMien_Click_1(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmTenMien));
        }

        private void mnuWebsite_Click_1(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmWebsite));
        }

        private void mnuGiaHan_Click_1(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmGiaHan));
        }

        private void mnuKhachHang_Click_1(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmKhachHang));
        }

        private void mnuNhanVien_Click_1(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmNhanVien));
        }

        private void mnuHoaDon_Click_1(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmHoaDon));
        }

        private void mnuDangXuat_Click_1(object sender, EventArgs e)
        {
            // Hỏi xác nhận cho chắc cú
            DialogResult kq = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                // Đóng hết các cửa sổ con đang mở
                foreach (Form child in MdiChildren)
                {
                    child.Close();
                }

                ChuaDangNhap(); // Trả giao diện về trạng thái khóa

                // Báo thành công
                MessageBox.Show("Đã đăng xuất an toàn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DangNhap(); // Văng cái form đăng nhập lên lại bắt đăng nhập người khác
            }
        }

        private void mnuDoiMatKhau_Click_1(object sender, EventArgs e)
        {
            frmDoiMatKhau f = new frmDoiMatKhau();
            f.ShowDialog();
        }

        private void mnuThoat_Click_1(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có chắc chắn muốn thoát phần mềm không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void mnuThongKeSanPham_Click_1(object sender, EventArgs e)
        {
            MoFormCon(typeof(QuanLyHosting.Reports.frmThongKeSanPham));
        }

        private void mnuThongKeDoanhThu_Click_1(object sender, EventArgs e)
        {
            MoFormCon(typeof(QuanLyHosting.Reports.frmThongKeDoanhThu));
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void mnuHuongDan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Vui lòng xem file HDSD.pdf đính kèm trong thư mục cài đặt phần mềm!",
                     "Hướng dẫn sử dụng",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Information);
        }

        private void mnuThongTin_Click(object sender, EventArgs e)
        {
            string thongTin = "PHẦN MỀM QUẢN LÝ HOSTING, TÊN MIỀN, WEBSITE\n\n" +
                      "Phiên bản: 1.0 Pro\n" +
                      "Bản quyền: © 2026 Khoa CNTT\n" +
                      "Phát triển bởi: Quý và những người bạn\n\n" +
                      "Đồ án môn học - Lập trình quản lý";

            MessageBox.Show(thongTin,
                            "Thông tin phần mềm",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void mnuLienHe_Click_1(object sender, EventArgs e)
        {
            string lienHe = "TỔNG ĐÀI HỖ TRỢ KỸ THUẬT 24/7\n\n" +
                    "Hotline: 0354504037 \n" +
                    "Email: nphuquy260@gmail.com\n" +
                    "Zalo OA: Nguyễn Phú Quý: SDT 0354504037";

            MessageBox.Show(lienHe,
                            "Liên hệ hỗ trợ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }
    }
}
