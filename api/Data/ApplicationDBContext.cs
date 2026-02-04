using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace api.Data
{
    public class ApplicationDBContext : IdentityDbContext<User>
    {
        public ApplicationDBContext(DbContextOptions dbContextOptions)
        : base(dbContextOptions)
        {

        }

        public DbSet<NguyenLieu> NguyenLieu { get; set; }
        public DbSet<MonAn> MonAn { get; set; }
        public DbSet<MonAn_NguyenLieu> MonAn_NguyenLieu { get; set; }
        public DbSet<ThucDon> ThucDon { get; set; }
        public DbSet<DanhGia> DanhGia { get; set; }
        public DbSet<BuaAn> BuaAn { get; set; }
        public DbSet<MonAnChiTiet> MonAnChiTiet { get; set; }
        public DbSet<LoTrinhAn> LoTrinhAn { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<MonAn_NguyenLieu>(x => x.HasKey(p => new { p.IdMonAn, p.IdNguyenLieu }));
            modelBuilder.Entity<MonAn_NguyenLieu>()
            .HasOne(u => u.MonAn)
            .WithMany(u => u.MonAn_NguyenLieu)
            .HasForeignKey(foreignKeyExpression: p => p.IdMonAn);
            modelBuilder.Entity<MonAn_NguyenLieu>()
            .HasOne(u => u.NguyenLieu)
            .WithMany(navigationExpression: u => u.monAn_NguyenLieu)
            .HasForeignKey(p => p.IdNguyenLieu);

            modelBuilder.Entity<BuaAn>()
            .HasOne(ba => ba.ThucDon)
            .WithMany(td => td.BuaAn)
            .HasForeignKey(ba => ba.ThucDonId);

            modelBuilder.Entity<MonAnChiTiet>()
            .HasOne(ct => ct.BuaAn)
            .WithMany(ba => ba.MonAnChiTiet)
            .HasForeignKey(ct => ct.BuaAnId);

            modelBuilder.Entity<MonAnChiTiet>()
            .HasOne(ct => ct.MonAn)
            .WithMany(ba => ba.MonAnChiTiet)
            .HasForeignKey(ct => ct.MonAnId);

            modelBuilder.Entity<User>()
            .HasOne(u => u.LoTrinhAn)
            .WithMany()
            .HasForeignKey(u => u.LoTrinhAnId)
            .OnDelete(DeleteBehavior.SetNull);


            modelBuilder.Entity<User>()
                .Property(u => u.LanDangNhapCuoi)
                .HasColumnType("datetime2");


            List<IdentityRole> roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Name = "User",
                    NormalizedName = "USER"
                },
            };
            modelBuilder.Entity<IdentityRole>().HasData(roles);
        }



    }
}