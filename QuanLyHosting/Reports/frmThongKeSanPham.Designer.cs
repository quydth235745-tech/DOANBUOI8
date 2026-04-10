namespace QuanLyHosting.Reports
{
    partial class frmThongKeSanPham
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
            qlhtDataSet1 = new QLHTDataSet();
            panel1 = new Panel();
            panel2 = new Panel();
            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            label3 = new Label();
            label4 = new Label();
            cboLoaiSanPham = new ComboBox();
            cboHangSanXuat = new ComboBox();
            btnLocSanPham = new Button();
            ((System.ComponentModel.ISupportInitialize)qlhtDataSet1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // qlhtDataSet1
            // 
            qlhtDataSet1.DataSetName = "QLHTDataSet";
            qlhtDataSet1.Namespace = "http://tempuri.org/QLHTDataSet.xsd";
            qlhtDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnLocSanPham);
            panel1.Controls.Add(cboLoaiSanPham);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cboHangSanXuat);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1141, 94);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(reportViewer1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 94);
            panel2.Name = "panel2";
            panel2.Size = new Size(1141, 460);
            panel2.TabIndex = 0;
            // 
            // reportViewer1
            // 
            reportViewer1.Dock = DockStyle.Fill;
            reportViewer1.Location = new Point(0, 0);
            reportViewer1.Name = "reportViewer1";
            reportViewer1.ServerReport.BearerToken = null;
            reportViewer1.Size = new Size(1141, 460);
            reportViewer1.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(465, 42);
            label3.Name = "label3";
            label3.Size = new Size(112, 20);
            label3.TabIndex = 20;
            label3.Text = "Loại sản phẩm :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(61, 42);
            label4.Name = "label4";
            label4.Size = new Size(114, 20);
            label4.TabIndex = 19;
            label4.Text = "Hãng Sản Xuất :";
            // 
            // cboLoaiSanPham
            // 
            cboLoaiSanPham.FormattingEnabled = true;
            cboLoaiSanPham.Location = new Point(600, 39);
            cboLoaiSanPham.Name = "cboLoaiSanPham";
            cboLoaiSanPham.Size = new Size(217, 28);
            cboLoaiSanPham.TabIndex = 18;
            // 
            // cboHangSanXuat
            // 
            cboHangSanXuat.FormattingEnabled = true;
            cboHangSanXuat.Location = new Point(194, 39);
            cboHangSanXuat.Name = "cboHangSanXuat";
            cboHangSanXuat.Size = new Size(212, 28);
            cboHangSanXuat.TabIndex = 17;
            // 
            // btnLocSanPham
            // 
            btnLocSanPham.Location = new Point(850, 39);
            btnLocSanPham.Name = "btnLocSanPham";
            btnLocSanPham.Size = new Size(94, 29);
            btnLocSanPham.TabIndex = 16;
            btnLocSanPham.Text = "Lọc kết quả : ";
            btnLocSanPham.UseVisualStyleBackColor = true;
            // 
            // frmThongKeSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1141, 554);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "frmThongKeSanPham";
            Text = "frmThongKeSanPham";
            WindowState = FormWindowState.Maximized;
            Load += frmThongKeSanPham_Load;
            ((System.ComponentModel.ISupportInitialize)qlhtDataSet1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private QLHTDataSet qlhtDataSet1;
        private Panel panel1;
        private Panel panel2;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private Label label3;
        private Label label4;
        private ComboBox cboLoaiSanPham;
        private ComboBox cboHangSanXuat;
        private Button btnLocSanPham;
    }
}