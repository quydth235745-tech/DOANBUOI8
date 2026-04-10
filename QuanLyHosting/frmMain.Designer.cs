namespace QuanLyHosting
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            thoátToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            lblLienKet = new ToolStripStatusLabel();
            menuStrip1 = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuLoaiHosting = new ToolStripMenuItem();
            mnuNhaCungCap = new ToolStripMenuItem();
            mnuGoiHosting = new ToolStripMenuItem();
            mnuTenMien = new ToolStripMenuItem();
            mnuWebsite = new ToolStripMenuItem();
            mnuGiaHan = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            mnuKhachHang = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            mnuHoaDon = new ToolStripMenuItem();
            mnuThongKeBaoCao = new ToolStripMenuItem();
            mnuThongKeSanPham = new ToolStripMenuItem();
            mnuThongKeDoanhThu = new ToolStripMenuItem();
            mnuTroGiup = new ToolStripMenuItem();
            mnuHuongDan = new ToolStripMenuItem();
            mnuThongTin = new ToolStripMenuItem();
            mnuLienHe = new ToolStripMenuItem();
            panel2 = new Panel();
            statusStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // thoátToolStripMenuItem
            // 
            thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            thoátToolStripMenuItem.Size = new Size(224, 26);
            thoátToolStripMenuItem.Text = "Thoát";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, toolStripStatusLabel1, toolStripStatusLabel2, lblLienKet });
            statusStrip1.Location = new Point(0, 565);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1530, 26);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(124, 20);
            lblTrangThai.Text = "Chưa đăng nhập..";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(0, 20);
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(1310, 20);
            toolStripStatusLabel2.Spring = true;
            // 
            // lblLienKet
            // 
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(81, 20);
            lblLienKet.Text = "© 2026 FIT";
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.White;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuThongKeBaoCao, mnuTroGiup });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1530, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.BackColor = Color.White;
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangNhap, mnuDangXuat, mnuDoiMatKhau, toolStripSeparator1, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(88, 24);
            mnuHeThong.Text = "Hệ Thống";
            // 
            // mnuDangNhap
            // 
            mnuDangNhap.Name = "mnuDangNhap";
            mnuDangNhap.Size = new Size(183, 26);
            mnuDangNhap.Text = "Đăng nhập";
            mnuDangNhap.Click += mnuDangNhap_Click_1;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(183, 26);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click_1;
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(183, 26);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click_1;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(180, 6);
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Size = new Size(183, 26);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click_1;
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.BackColor = Color.White;
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuLoaiHosting, mnuNhaCungCap, mnuGoiHosting, mnuTenMien, mnuWebsite, mnuGiaHan, toolStripSeparator2, mnuKhachHang, mnuNhanVien, toolStripSeparator3, mnuHoaDon });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(75, 24);
            mnuQuanLy.Text = "Quản Lý";
            // 
            // mnuLoaiHosting
            // 
            mnuLoaiHosting.Name = "mnuLoaiHosting";
            mnuLoaiHosting.Size = new Size(224, 26);
            mnuLoaiHosting.Text = "Loại Hosting";
            mnuLoaiHosting.Click += mnuLoaiHosting_Click_1;
            // 
            // mnuNhaCungCap
            // 
            mnuNhaCungCap.Name = "mnuNhaCungCap";
            mnuNhaCungCap.Size = new Size(224, 26);
            mnuNhaCungCap.Text = "Nhà Cung Cấp";
            mnuNhaCungCap.Click += mnuNhaCungCap_Click_1;
            // 
            // mnuGoiHosting
            // 
            mnuGoiHosting.Name = "mnuGoiHosting";
            mnuGoiHosting.Size = new Size(224, 26);
            mnuGoiHosting.Text = "Gói Hosting";
            mnuGoiHosting.Click += mnuGoiHosting_Click_1;
            // 
            // mnuTenMien
            // 
            mnuTenMien.Name = "mnuTenMien";
            mnuTenMien.Size = new Size(224, 26);
            mnuTenMien.Text = "Tên Miền ";
            mnuTenMien.Click += mnuTenMien_Click_1;
            // 
            // mnuWebsite
            // 
            mnuWebsite.Name = "mnuWebsite";
            mnuWebsite.Size = new Size(224, 26);
            mnuWebsite.Text = "Website";
            mnuWebsite.Click += mnuWebsite_Click_1;
            // 
            // mnuGiaHan
            // 
            mnuGiaHan.Name = "mnuGiaHan";
            mnuGiaHan.Size = new Size(224, 26);
            mnuGiaHan.Text = "Gia Hạn dịch vụ";
            mnuGiaHan.Click += mnuGiaHan_Click_1;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(221, 6);
            // 
            // mnuKhachHang
            // 
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Size = new Size(224, 26);
            mnuKhachHang.Text = "Khách Hàng";
            mnuKhachHang.Click += mnuKhachHang_Click_1;
            // 
            // mnuNhanVien
            // 
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Size = new Size(224, 26);
            mnuNhanVien.Text = "Nhân Viên";
            mnuNhanVien.Click += mnuNhanVien_Click_1;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(221, 6);
            // 
            // mnuHoaDon
            // 
            mnuHoaDon.Name = "mnuHoaDon";
            mnuHoaDon.Size = new Size(224, 26);
            mnuHoaDon.Text = "Hóa Đơn bán hàng";
            mnuHoaDon.Click += mnuHoaDon_Click_1;
            // 
            // mnuThongKeBaoCao
            // 
            mnuThongKeBaoCao.BackColor = Color.White;
            mnuThongKeBaoCao.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeSanPham, mnuThongKeDoanhThu });
            mnuThongKeBaoCao.Name = "mnuThongKeBaoCao";
            mnuThongKeBaoCao.Size = new Size(156, 24);
            mnuThongKeBaoCao.Text = "Thống Kê - Báo Cáo";
            // 
            // mnuThongKeSanPham
            // 
            mnuThongKeSanPham.Name = "mnuThongKeSanPham";
            mnuThongKeSanPham.Size = new Size(224, 26);
            mnuThongKeSanPham.Text = "Thống kê sản phẩm";
            mnuThongKeSanPham.Click += mnuThongKeSanPham_Click_1;
            // 
            // mnuThongKeDoanhThu
            // 
            mnuThongKeDoanhThu.Name = "mnuThongKeDoanhThu";
            mnuThongKeDoanhThu.Size = new Size(224, 26);
            mnuThongKeDoanhThu.Text = "Thống kê doanh thu";
            mnuThongKeDoanhThu.Click += mnuThongKeDoanhThu_Click_1;
            // 
            // mnuTroGiup
            // 
            mnuTroGiup.BackColor = Color.White;
            mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDan, mnuThongTin, mnuLienHe });
            mnuTroGiup.Name = "mnuTroGiup";
            mnuTroGiup.Size = new Size(79, 24);
            mnuTroGiup.Text = "Trợ Giúp";
            // 
            // mnuHuongDan
            // 
            mnuHuongDan.Name = "mnuHuongDan";
            mnuHuongDan.Size = new Size(227, 26);
            mnuHuongDan.Text = "Hướng dẫn sử dụng";
            mnuHuongDan.Click += mnuHuongDan_Click;
            // 
            // mnuThongTin
            // 
            mnuThongTin.Name = "mnuThongTin";
            mnuThongTin.Size = new Size(227, 26);
            mnuThongTin.Text = "Thông tin sản phẩm ";
            mnuThongTin.Click += mnuThongTin_Click;
            // 
            // mnuLienHe
            // 
            mnuLienHe.Name = "mnuLienHe";
            mnuLienHe.Size = new Size(227, 26);
            mnuLienHe.Text = "Liên hệ hỗ trợ";
            mnuLienHe.Click += mnuLienHe_Click_1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightCyan;
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 28);
            panel2.Name = "panel2";
            panel2.Size = new Size(1530, 537);
            panel2.TabIndex = 6;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1530, 591);
            Controls.Add(panel2);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);
            IsMdiContainer = true;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Bán Hosting, Tên Miền, Website";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ToolStripMenuItem thoátToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel lblLienKet;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuLoaiHosting;
        private ToolStripMenuItem mnuNhaCungCap;
        private ToolStripMenuItem mnuGoiHosting;
        private ToolStripMenuItem mnuTenMien;
        private ToolStripMenuItem mnuWebsite;
        private ToolStripMenuItem mnuGiaHan;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem mnuHoaDon;
        private ToolStripMenuItem mnuThongKeBaoCao;
        private ToolStripMenuItem mnuThongKeSanPham;
        private ToolStripMenuItem mnuThongKeDoanhThu;
        private ToolStripMenuItem mnuTroGiup;
        private ToolStripMenuItem mnuHuongDan;
        private ToolStripMenuItem mnuThongTin;
        private Panel panel2;
        private ToolStripMenuItem mnuLienHe;
    }
}