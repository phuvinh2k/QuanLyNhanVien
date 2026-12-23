using QuanLyNhanVien.BLL;
using QuanLyNhanVien.BLL.Entities;
using QuanLyNhanVien.DAL;
using System;
using System.Windows.Forms;

namespace QuanLyNhanVien.UI
{
    public partial class Form2 : Form
    {
        private readonly NhanVienService _service = new();
        private readonly NhanVien? _editing;

        public Form2(NhanVien? nhanVien = null)
        {
            InitializeComponent();
            _editing = nhanVien;

            if (_editing != null)
            {
                Text = "Sửa nhân viên";
                txtHoTen.Text = !string.IsNullOrWhiteSpace(_editing.TenNV)
                    ? _editing.TenNV
                    : (_editing.HoTen ?? string.Empty);
                txtChucVu.Text = _editing.ChucVu ?? string.Empty;
                numLuong.Value = Math.Clamp(_editing.LuongCB, numLuong.Minimum, numLuong.Maximum);
            }
            else
            {
                Text = "Thêm nhân viên";
            }
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string chucVu = txtChucVu.Text.Trim();
            decimal luongCB = numLuong.Value;

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập họ tên.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            if (_editing == null)
            {
                var nv = new NhanVien
                {
                    MSNV = $"NV{DateTime.Now:yyyyMMddHHmmss}",
                    TenNV = hoTen,
                    HoTen = hoTen,
                    ChucVu = chucVu,
                    LuongCB = luongCB
                };
                _service.Add(nv);
            }
            else
            {
                var nv = new NhanVien
                {
                    MSNV = _editing.MSNV,
                    TenNV = hoTen,
                    HoTen = hoTen,
                    ChucVu = chucVu,
                    LuongCB = luongCB
                };
                _service.Update(nv);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnDong_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}