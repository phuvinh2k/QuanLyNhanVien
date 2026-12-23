using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.DAL.Entities;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyNhanVien.DAL.Entities
{
    public class AppDbContext : DbContext
    {
        public DbSet<NhanVien> NhanViens => Set<NhanVien>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
     @"Server=(localdb)\MSSQLLocalDB;Database=QLNhanVien;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }

    public class NhanVienRepository
    {
        public List<NhanVien> GetAll()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            return db.NhanViens.OrderBy(x => x.MSNV).ToList();
        }

        public NhanVien? GetById(string msnv)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            return db.NhanViens.FirstOrDefault(x => x.MSNV == msnv);
        }

        public void Add(NhanVien nv)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            db.NhanViens.Add(nv);
            db.SaveChanges();
        }

        public void Update(NhanVien nv)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            var entity = db.NhanViens.FirstOrDefault(x => x.MSNV == nv.MSNV);
            if (entity == null) return;
            entity.TenNV = nv.TenNV;
            entity.LuongCB = nv.LuongCB;
            db.SaveChanges();
        }

        public void Delete(string msnv)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
            var entity = db.NhanViens.FirstOrDefault(x => x.MSNV == msnv);
            if (entity == null) return;
            db.NhanViens.Remove(entity);
            db.SaveChanges();
        }
    }
}