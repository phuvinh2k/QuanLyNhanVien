namespace QuanLyNhanVien.UI
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblHoTen;
        private Label lblChucVu;
        private Label lblLuong;
        private TextBox txtHoTen;
        private TextBox txtChucVu;
        private NumericUpDown numLuong;
        private Button btnLuu;
        private Button btnDong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHoTen = new Label();
            lblChucVu = new Label();
            lblLuong = new Label();
            txtHoTen = new TextBox();
            txtChucVu = new TextBox();
            numLuong = new NumericUpDown();
            btnLuu = new Button();
            btnDong = new Button();

            ((System.ComponentModel.ISupportInitialize)numLuong).BeginInit();
            SuspendLayout();

            // lblHoTen
            lblHoTen.Location = new Point(24, 28);
            lblHoTen.Size = new Size(90, 23);
            lblHoTen.Text = "Họ tên";

            // txtHoTen
            txtHoTen.Location = new Point(125, 25);
            txtHoTen.Size = new Size(250, 27);

            // lblChucVu
            lblChucVu.Location = new Point(24, 72);
            lblChucVu.Size = new Size(90, 23);
            lblChucVu.Text = "Chức vụ";

            // txtChucVu
            txtChucVu.Location = new Point(125, 69);
            txtChucVu.Size = new Size(250, 27);

            // lblLuong
            lblLuong.Location = new Point(24, 116);
            lblLuong.Size = new Size(90, 23);
            lblLuong.Text = "Lương";

            // numLuong
            numLuong.Location = new Point(125, 113);
            numLuong.Size = new Size(250, 27);
            numLuong.Maximum = 1000000000;
            numLuong.DecimalPlaces = 0;

            // btnLuu
            btnLuu.Location = new Point(125, 168);
            btnLuu.Size = new Size(110, 34);
            btnLuu.Text = "Lưu";
            btnLuu.Click += btnLuu_Click;

            // btnDong
            btnDong.Location = new Point(265, 168);
            btnDong.Size = new Size(110, 34);
            btnDong.Text = "Đóng";
            btnDong.Click += btnDong_Click;

            // Form2
            ClientSize = new Size(412, 235);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblChucVu);
            Controls.Add(txtChucVu);
            Controls.Add(lblLuong);
            Controls.Add(numLuong);
            Controls.Add(btnLuu);
            Controls.Add(btnDong);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thông tin nhân viên";

            ((System.ComponentModel.ISupportInitialize)numLuong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}