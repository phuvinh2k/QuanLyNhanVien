namespace QuanLyNhanVien.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private ListView lvNhanVien;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnDong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lvNhanVien = new ListView();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnDong = new Button();

            SuspendLayout();

            // lvNhanVien
            lvNhanVien.Location = new Point(16, 16);
            lvNhanVien.Size = new Size(520, 340);
            lvNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvNhanVien.View = View.Details;
            lvNhanVien.FullRowSelect = true;
            lvNhanVien.GridLines = false;
            lvNhanVien.MultiSelect = false;
            lvNhanVien.HideSelection = false;

            // btnThem
            btnThem.Location = new Point(556, 16);
            btnThem.Size = new Size(100, 34);
            btnThem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;

            // btnSua
            btnSua.Location = new Point(556, 58);
            btnSua.Size = new Size(100, 34);
            btnSua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;

            // btnXoa
            btnXoa.Location = new Point(556, 100);
            btnXoa.Size = new Size(100, 34);
            btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;

            // btnDong
            btnDong.Location = new Point(556, 142);
            btnDong.Size = new Size(100, 34);
            btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDong.Text = "Đóng";
            btnDong.Click += btnDong_Click;

            // Form1
            ClientSize = new Size(676, 376);
            Controls.Add(lvNhanVien);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnDong);
            Name = "Form1";
            Text = "Quản lý nhân viên";
            Load += Form1_Load;

            ResumeLayout(false);
        }
    }
}