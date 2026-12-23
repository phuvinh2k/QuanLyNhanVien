using QuanLyNhanVien.DAL;
using QuanLyNhanVien.DAL.Entities;
using System;
using System.Collections.Generic;

namespace QuanLyNhanVien.BLL.Entities
{
    public class NhanVienService
    {
        private readonly NhanVienRepository _repo = new();

        public List<NhanVien> GetAll() => _repo.GetAll();

        public void Add(NhanVien nv)
        {
            Validate(nv);
            if (_repo.GetById(nv.MSNV) != null)
                throw new InvalidOperationException($"MSNV '{nv.MSNV}' đã tồn tại.");
            _repo.Add(nv);
        }

        public void Update(NhanVien nv)
        {
            Validate(nv);
            if (_repo.GetById(nv.MSNV) == null)
                throw new KeyNotFoundException($"Không tìm thấy MSNV '{nv.MSNV}'.");
            _repo.Update(nv);
        }

        public void Delete(string msnv)
        {
            if (string.IsNullOrWhiteSpace(msnv))
                throw new ArgumentException("Vui lòng chọn nhân viên cần xóa.");
            _repo.Delete(msnv.Trim());
        }

        private static void Validate(NhanVien nv)
        {
            nv.MSNV = nv.MSNV.Trim();
            nv.TenNV = nv.TenNV.Trim();

            if (string.IsNullOrWhiteSpace(nv.MSNV))
                throw new ArgumentException("MSNV không được để trống.");
            if (string.IsNullOrWhiteSpace(nv.TenNV))
                throw new ArgumentException("Tên NV không được để trống.");
            if (nv.LuongCB < 0)
                throw new ArgumentException("Lương CB không được nhỏ hơn 0.");
        }

        public void Delete(object id)
        {
            throw new NotImplementedException();
        }
    }
}