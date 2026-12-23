using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanVien.DAL
{
    [Table("NhanVien")]
    public class NhanVien
    {
        [Key]
        [StringLength(20)]
        public string MSNV { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TenNV { get; set; } = string.Empty;

        public decimal LuongCB { get; set; }

        public string? HoTen { get; set; }

        public string? ChucVu { get; set; }
    }
}