using QuanLyNhanVien.BLL;
using QuanLyNhanVien.BLL.Entities;
using QuanLyNhanVien.DAL;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhanVien.UI
{
    public partial class Form1 : Form
    {
        private readonly NhanVienService _service = new();
        private List<NhanVien> _currentList = new();

        public Form1()
        {
            InitializeComponent();
            InitListViewColumns();
        }

        private void InitListViewColumns()
        {
            lvNhanVien.Columns.Clear();
            lvNhanVien.Columns.Add("MSNV", 90);
            lvNhanVien.Columns.Add("TenNV", 180);
            lvNhanVien.Columns.Add("ChucVu", 130);
            lvNhanVien.Columns.Add("LuongCB", 110, HorizontalAlignment.Right);
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            _currentList = _service.GetAll() ?? new List<NhanVien>();
            lvNhanVien.Items.Clear();

            foreach (var nv in _currentList)
            {
                string ten = !string.IsNullOrWhiteSpace(nv.TenNV)
                    ? nv.TenNV
                    : (nv.HoTen ?? string.Empty);

                var item = new ListViewItem(nv.MSNV ?? string.Empty);
                item.SubItems.Add(ten);
                item.SubItems.Add(nv.ChucVu ?? string.Empty);
                item.SubItems.Add(nv.LuongCB.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")));
                item.Tag = nv;
                lvNhanVien.Items.Add(item);
            }
        }

        private NhanVien? GetSelectedNhanVien()
        {
            if (lvNhanVien.SelectedItems.Count == 0)
                return null;
            return lvNhanVien.SelectedItems[0].Tag as NhanVien;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            using var frm = new Form2();
            if (frm.ShowDialog(this) == DialogResult.OK)
                LoadData();
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            var selected = GetSelectedNhanVien();
            if (selected == null)
            {
                MessageBox.Show("Chọn một nhân viên để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var frm = new Form2(selected);
            if (frm.ShowDialog(this) == DialogResult.OK)
                LoadData();
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            var selected = GetSelectedNhanVien();
            if (selected == null || string.IsNullOrWhiteSpace(selected.MSNV))
            {
                MessageBox.Show("Chọn một nhân viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string displayName = !string.IsNullOrWhiteSpace(selected.TenNV)
                ? selected.TenNV
                : (selected.HoTen ?? selected.MSNV);

            var confirm = MessageBox.Show(
                $"Xóa nhân viên \"{displayName}\"?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _service.Delete(selected.MSNV);
                LoadData();
            }
        }

        private void btnDong_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}