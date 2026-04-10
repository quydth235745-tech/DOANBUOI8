namespace QuanLyHosting
{
    partial class frmDoiMatKhau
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
            txtMatKhauCu = new TextBox();
            txtMatKhauMoi = new TextBox();
            txtXacNhanMatKhau = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnDoiMatKhau = new Button();
            btnHuyBo = new Button();
            checkMK = new CheckBox();
            SuspendLayout();
            // 
            // txtMatKhauCu
            // 
            txtMatKhauCu.Location = new Point(123, 95);
            txtMatKhauCu.Name = "txtMatKhauCu";
            txtMatKhauCu.PasswordChar = '*';
            txtMatKhauCu.Size = new Size(411, 27);
            txtMatKhauCu.TabIndex = 0;
            // 
            // txtMatKhauMoi
            // 
            txtMatKhauMoi.Location = new Point(123, 167);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.PasswordChar = '*';
            txtMatKhauMoi.Size = new Size(411, 27);
            txtMatKhauMoi.TabIndex = 1;
            // 
            // txtXacNhanMatKhau
            // 
            txtXacNhanMatKhau.Location = new Point(123, 251);
            txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            txtXacNhanMatKhau.PasswordChar = '*';
            txtXacNhanMatKhau.Size = new Size(411, 27);
            txtXacNhanMatKhau.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(61, 211);
            label1.Name = "label1";
            label1.Size = new Size(186, 25);
            label1.TabIndex = 3;
            label1.Text = "Xác nhận mật khẩu :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(66, 134);
            label2.Name = "label2";
            label2.Size = new Size(140, 25);
            label2.TabIndex = 4;
            label2.Text = "Mật khẩu mới :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(66, 58);
            label3.Name = "label3";
            label3.Size = new Size(178, 25);
            label3.TabIndex = 5;
            label3.Text = "Nhập mật khẩu cũ :";
            // 
            // btnDoiMatKhau
            // 
            btnDoiMatKhau.BackColor = Color.Cyan;
            btnDoiMatKhau.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDoiMatKhau.ForeColor = Color.Black;
            btnDoiMatKhau.Location = new Point(107, 318);
            btnDoiMatKhau.Name = "btnDoiMatKhau";
            btnDoiMatKhau.Size = new Size(155, 36);
            btnDoiMatKhau.TabIndex = 6;
            btnDoiMatKhau.Text = "Đổi mật khẩu";
            btnDoiMatKhau.UseVisualStyleBackColor = false;
            btnDoiMatKhau.Click += btnDoiMatKhau_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuyBo.Location = new Point(369, 318);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(111, 36);
            btnHuyBo.TabIndex = 7;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // checkMK
            // 
            checkMK.AutoSize = true;
            checkMK.Location = new Point(104, 284);
            checkMK.Name = "checkMK";
            checkMK.Size = new Size(126, 24);
            checkMK.TabIndex = 8;
            checkMK.Text = "Xem mật khẩu";
            checkMK.UseVisualStyleBackColor = true;
            checkMK.CheckedChanged += checkMK_CheckedChanged;
            // 
            // frmDoiMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 255);
            ClientSize = new Size(644, 412);
            Controls.Add(checkMK);
            Controls.Add(btnHuyBo);
            Controls.Add(btnDoiMatKhau);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtXacNhanMatKhau);
            Controls.Add(txtMatKhauMoi);
            Controls.Add(txtMatKhauCu);
            Name = "frmDoiMatKhau";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đổi Mật Khẩu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMatKhauCu;
        private TextBox txtMatKhauMoi;
        private TextBox txtXacNhanMatKhau;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnDoiMatKhau;
        private Button btnHuyBo;
        private CheckBox checkMK;
    }
}