using DocumentFormat.OpenXml.InkML;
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
    public partial class frmDoiMatKhau : Form
    {
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext();

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            // 1. LẤY CHỮ THÔ (CHƯA MÃ HÓA GÌ HẾT)
            string mkCu = txtMatKhauCu.Text.Trim();
            string mkMoi = txtMatKhauMoi.Text.Trim();
            string xacNhan = txtXacNhanMatKhau.Text.Trim();

            // 2. Kiểm tra trống
            if (mkCu == "" || mkMoi == "" || xacNhan == "")
            {
                MessageBox.Show("Vui lòng điền đầy đủ các ô!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. SO SÁNH CHỮ THÔ ("234" có bằng "234" không)
            if (mkMoi != xacNhan)
            {
                MessageBox.Show("Mật khẩu mới và Xác nhận không khớp nhau!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtXacNhanMatKhau.Focus();
                return;
            }

            // 4. Móc CSDL lên
            string taiKhoan = QLHTDbContext.taiKhoanDangDung;
            var nv = context.NhanVien.FirstOrDefault(n => n.TenDangNhap == taiKhoan);

            if (nv != null)
            {
                // 5. Kiểm tra mật khẩu cũ (Khúc này mới dùng BCrypt Verify nè)
                if (BCrypt.Net.BCrypt.Verify(mkCu, nv.MatKhau))
                {
                    // 6. CHUẨN BỊ LƯU THÌ MỚI BẮT ĐẦU MÃ HÓA MẬT KHẨU MỚI
                    nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(mkMoi);

                    context.SaveChanges();

                    MessageBox.Show("Đổi mật khẩu thành công tuyệt rực rỡ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Mật khẩu cũ sai bét rồi ní ơi!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhauCu.Focus();
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkMK_CheckedChanged(object sender, EventArgs e)
        {
            // Nếu người dùng tích vào ô (Checked == true)
            if (checkMK.Checked)
            {
                // Hiện mật khẩu: Set PasswordChar về ký tự rỗng ('\0')
                txtXacNhanMatKhau.PasswordChar = '\0';
                txtMatKhauMoi.PasswordChar = '\0';
                txtMatKhauCu.PasswordChar = '\0';
            }
            else // Nếu bỏ tích
            {
                // Ẩn mật khẩu: Set PasswordChar lại thành dấu sao '*'
                txtXacNhanMatKhau.PasswordChar = '*';
                txtMatKhauMoi.PasswordChar = '*';
                txtMatKhauCu.PasswordChar = '*';
            }
        }
    }
}
