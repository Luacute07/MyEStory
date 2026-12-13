using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MyEStory.Models.Entities;

namespace MyEStory.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Banner> Banners { get; set; }

    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

    public virtual DbSet<DanhGium> DanhGia { get; set; }

    public virtual DbSet<DanhMuc> DanhMucs { get; set; }

    public virtual DbSet<DiaChi> DiaChis { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<HinhAnhSanPham> HinhAnhSanPhams { get; set; }

    public virtual DbSet<MaGiamGium> MaGiamGia { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<NhaCungCap> NhaCungCaps { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }
    public virtual DbSet<LichSuSlug> LichSuSlugs{get;set;}

    public virtual DbSet<SanPhamYeuThich> SanPhamYeuThiches { get; set; }

    public virtual DbSet<SuDungMaGiamGium> SuDungMaGiamGia { get; set; }

    public virtual DbSet<ThanhToan> ThanhToans { get; set; }

    public virtual DbSet<TonKho> TonKhos { get; set; }

    public virtual DbSet<TrangThaiDonHang> TrangThaiDonHangs { get; set; }

    public virtual DbSet<VaiTro> VaiTros { get; set; }

    public virtual DbSet<VanChuyen> VanChuyens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Banner>(entity =>
        {
            entity.Property(e => e.NgayBatDau).HasDefaultValueSql("(sysdatetime())", "DF_Banner_NgayBatDau");
            entity.Property(e => e.TrangThai).HasDefaultValue(true, "DF_Banner_TrangThai");
        });

        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.Property(e => e.ThanhTien).HasComputedColumnSql("([SoLuong]*([DonGia]-[GiamGia]))", true);

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.ChiTietDonHangs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChiTietDonHang_DonHang");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.ChiTietDonHangs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChiTietDonHang_SanPham");
        });

        modelBuilder.Entity<DanhGium>(entity =>
        {
            entity.Property(e => e.NgayDanhGia).HasDefaultValueSql("(sysdatetime())", "DF_DanhGia_NgayDanhGia");
            entity.Property(e => e.TrangThai).HasDefaultValue(true, "DF_DanhGia_TrangThai");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DanhGia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DanhGia_NguoiDung");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.DanhGia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DanhGia_SanPham");
        });

        modelBuilder.Entity<DanhMuc>(entity =>
        {
            entity.Property(e => e.TrangThai).HasDefaultValue(true, "DF_DanhMuc_TrangThai");
        });

        modelBuilder.Entity<DiaChi>(entity =>
        {
            entity.HasIndex(e => e.MaNguoiDung, "UX_DiaChi_MacDinh")
                .IsUnique()
                .HasFilter("([MacDinh]=(1))");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithOne(p => p.DiaChi)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DiaChi_NguoiDung");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.Property(e => e.NgayDat).HasDefaultValueSql("(sysdatetime())", "DF_DonHang_NgayDat");
            entity.Property(e => e.TongThanhToan).HasComputedColumnSql("(([TongTienHang]+[PhiVanChuyen])-[TienGiamGia])", true);

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DonHangs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DonHang_NguoiDung");

            entity.HasOne(d => d.MaTrangThaiNavigation).WithMany(p => p.DonHangs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DonHang_TrangThaiDonHang");
        });

        modelBuilder.Entity<HinhAnhSanPham>(entity =>
        {
            entity.HasIndex(e => e.MaSanPham, "UX_HinhAnhSanPham_AnhChinh")
                .IsUnique()
                .HasFilter("([AnhChinh]=(1))");

            entity.HasOne(d => d.MaSanPhamNavigation).WithOne(p => p.HinhAnhSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HinhAnhSanPham_SanPham");
        });

        modelBuilder.Entity<MaGiamGium>(entity =>
        {
            entity.Property(e => e.TrangThai).HasDefaultValue(true, "DF_MaGiamGia_TrangThai");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(sysdatetime())", "DF_NguoiDung_NgayTao");
            entity.Property(e => e.TrangThai).HasDefaultValue(true, "DF_NguoiDung_TrangThai");

            entity.HasOne(d => d.MaVaiTroNavigation).WithMany(p => p.NguoiDungs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NguoiDung_VaiTro");
        });

        modelBuilder.Entity<NhaCungCap>(entity =>
        {
            entity.Property(e => e.TrangThai).HasDefaultValue(true, "DF_NhaCungCap_TrangThai");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(sysdatetime())", "DF_SanPham_NgayTao");
            entity.Property(e => e.TrangThai).HasDefaultValue(true, "DF_SanPham_TrangThai");

            entity.HasOne(d => d.MaDanhMucNavigation).WithMany(p => p.SanPhams)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SanPham_DanhMuc");

            entity.HasOne(d => d.MaNhaCungCapNavigation).WithMany(p => p.SanPhams).HasConstraintName("FK_SanPham_NhaCungCap");
            entity.HasIndex(e => e.Slug, "UX_SanPham_Slug")
                .IsUnique()
                .HasFilter("[Slug] IS NOT NULL");
        });

        modelBuilder.Entity<SanPhamYeuThich>(entity =>
        {
            entity.Property(e => e.NgayThem).HasDefaultValueSql("(sysdatetime())", "DF_SanPhamYeuThich_NgayThem");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.SanPhamYeuThiches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SanPhamYeuThich_NguoiDung");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.SanPhamYeuThiches)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SanPhamYeuThich_SanPham");
        });

        modelBuilder.Entity<SuDungMaGiamGium>(entity =>
        {
            entity.Property(e => e.NgaySuDung).HasDefaultValueSql("(sysdatetime())", "DF_SuDungMaGiamGia_NgaySuDung");

            entity.HasOne(d => d.MaDonHangNavigation).WithOne(p => p.SuDungMaGiamGium)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SuDungMaGiamGia_DonHang");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.SuDungMaGiamGia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SuDungMaGiamGia_NguoiDung");

            entity.HasOne(d => d.MaVoucherNavigation).WithMany(p => p.SuDungMaGiamGia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SuDungMaGiamGia_MaGiamGia");
        });

        modelBuilder.Entity<ThanhToan>(entity =>
        {
            entity.HasIndex(e => new { e.PhuongThuc, e.MaGiaoDich }, "UX_ThanhToan_MaGiaoDich")
                .IsUnique()
                .HasFilter("([MaGiaoDich] IS NOT NULL)");

            entity.Property(e => e.TrangThai).HasDefaultValue("Chờ thanh toán", "DF_ThanhToan_TrangThai");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.ThanhToans)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ThanhToan_DonHang");
        });

        modelBuilder.Entity<TonKho>(entity =>
        {
            entity.Property(e => e.NgayCapNhat).HasDefaultValueSql("(sysdatetime())", "DF_TonKho_NgayCapNhat");

            entity.HasOne(d => d.MaSanPhamNavigation).WithOne(p => p.TonKho)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TonKho_SanPham");
        });

        modelBuilder.Entity<VaiTro>(entity =>
        {
            entity.Property(e => e.TrangThai).HasDefaultValue(true, "DF_VaiTro_TrangThai");
        });

        modelBuilder.Entity<VanChuyen>(entity =>
        {
            entity.Property(e => e.TrangThai).HasDefaultValue("Chờ giao hàng", "DF_VanChuyen_TrangThai");

            entity.HasOne(d => d.MaDonHangNavigation).WithOne(p => p.VanChuyen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VanChuyen_DonHang");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
