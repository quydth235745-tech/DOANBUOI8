namespace QuanLyHosting.Reports
{
    partial class frmThongKeDoanhThu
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
            panel2 = new Panel();
            btnHienTatCa = new Button();
            btnLocKetQua = new Button();
            label2 = new Label();
            label1 = new Label();
            dtpDenNgay = new DateTimePicker();
            dtpTuNgay = new DateTimePicker();
            panel1 = new Panel();
            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            ((System.ComponentModel.ISupportInitialize)qlhtDataSet1).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // qlhtDataSet1
            // 
            qlhtDataSet1.DataSetName = "QLHTDataSet";
            qlhtDataSet1.Namespace = "http://tempuri.org/QLHTDataSet.xsd";
            qlhtDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnHienTatCa);
            panel2.Controls.Add(btnLocKetQua);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(dtpDenNgay);
            panel2.Controls.Add(dtpTuNgay);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1213, 96);
            panel2.TabIndex = 12;
            // 
            // btnHienTatCa
            // 
            btnHienTatCa.Location = new Point(1018, 35);
            btnHienTatCa.Name = "btnHienTatCa";
            btnHienTatCa.Size = new Size(129, 29);
            btnHienTatCa.TabIndex = 24;
            btnHienTatCa.Text = "Hiện tất cả";
            btnHienTatCa.UseVisualStyleBackColor = true;
            btnHienTatCa.Click += btnHienTatCa_Click;
            // 
            // btnLocKetQua
            // 
            btnLocKetQua.Location = new Point(837, 33);
            btnLocKetQua.Name = "btnLocKetQua";
            btnLocKetQua.Size = new Size(121, 29);
            btnLocKetQua.TabIndex = 23;
            btnLocKetQua.Text = "Lọc kết quả";
            btnLocKetQua.UseVisualStyleBackColor = true;
            btnLocKetQua.Click += btnLocKetQua_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(451, 42);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 22;
            label2.Text = "Đến ngày :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 42);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 21;
            label1.Text = "Từ ngày :";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(560, 35);
            dtpDenNgay.MaxDate = new DateTime(2100, 12, 31, 0, 0, 0, 0);
            dtpDenNgay.MinDate = new DateTime(2020, 1, 1, 0, 0, 0, 0);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(197, 27);
            dtpDenNgay.TabIndex = 20;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(155, 35);
            dtpTuNgay.MaxDate = new DateTime(2100, 12, 31, 0, 0, 0, 0);
            dtpTuNgay.MinDate = new DateTime(2020, 1, 1, 0, 0, 0, 0);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(206, 27);
            dtpTuNgay.TabIndex = 19;
            // 
            // panel1
            // 
            panel1.Controls.Add(reportViewer1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 96);
            panel1.Name = "panel1";
            panel1.Size = new Size(1213, 438);
            panel1.TabIndex = 13;
            // 
            // reportViewer1
            // 
            reportViewer1.Dock = DockStyle.Fill;
            reportViewer1.Location = new Point(0, 0);
            reportViewer1.Name = "reportViewer1";
            reportViewer1.ServerReport.BearerToken = null;
            reportViewer1.Size = new Size(1213, 438);
            reportViewer1.TabIndex = 0;
            // 
            // frmThongKeDoanhThu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1213, 534);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "frmThongKeDoanhThu";
            Text = "Thống kê doanh thu";
            WindowState = FormWindowState.Maximized;
            Load += frmThongKeDoanhThu_Load;
            ((System.ComponentModel.ISupportInitialize)qlhtDataSet1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private QLHTDataSet qlhtDataSet1;
        private Panel panel2;
        private Panel panel1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private Button btnHienTatCa;
        private Button btnLocKetQua;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpDenNgay;
        private DateTimePicker dtpTuNgay;
    }
}