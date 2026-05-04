using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace QLiThuVien.Models;

public partial class QLThuVienContext : DbContext
{
    public QLThuVienContext()
    {
    }

    public QLThuVienContext(DbContextOptions<QLThuVienContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CuonSach> CuonSaches { get; set; }

    public virtual DbSet<DatMuon> DatMuons { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<Phat> Phats { get; set; }

    public virtual DbSet<PhieuMuon> PhieuMuons { get; set; }

    public virtual DbSet<PhieuTra> PhieuTras { get; set; }

    public virtual DbSet<Sach> Saches { get; set; }

    public virtual DbSet<ThanhLy> ThanhLies { get; set; }

    public virtual DbSet<TheThuVien> TheThuViens { get; set; }

    public virtual DbSet<ThongBao> ThongBaos { get; set; }

    public virtual DbSet<VaiTro> VaiTros { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CuonSach>(entity =>
        {
            entity.HasKey(e => e.MaVach).HasName("PK__CuonSach__8BBF4A1D1794D108");

            entity.ToTable("CuonSach");

            entity.Property(e => e.MaVach).HasMaxLength(50);
            entity.Property(e => e.NgayNhapSach).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Có sẵn");
            entity.Property(e => e.ViTriSach).HasMaxLength(200);

            entity.HasOne(d => d.MaSachNavigation).WithMany(p => p.CuonSaches)
                .HasForeignKey(d => d.MaSach)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CuonSach_Sach");
        });

        modelBuilder.Entity<DatMuon>(entity =>
        {
            entity.HasKey(e => e.MaDatMuon).HasName("PK__DatMuon__45BB3702B2B2785F");

            entity.ToTable("DatMuon");

            entity.Property(e => e.MaSv)
                .HasMaxLength(50)
                .HasColumnName("MaSV");
            entity.Property(e => e.ThoiGianDat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TrangThaiDat).HasMaxLength(50);

            entity.HasOne(d => d.MaSachNavigation).WithMany(p => p.DatMuons)
                .HasForeignKey(d => d.MaSach)
                .HasConstraintName("FK_DatMuon_Sach");

            entity.HasOne(d => d.MaSvNavigation).WithMany(p => p.DatMuons)
                .HasForeignKey(d => d.MaSv)
                .HasConstraintName("FK_DatMuon_TheThuVien");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.MaNguoiDung).HasName("PK__NguoiDun__C539D762F6E4E54F");

            entity.ToTable("NguoiDung");

            entity.HasIndex(e => e.Email, "UQ__NguoiDun__A9D10534122B174E").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.HoTen).HasMaxLength(255);
            entity.Property(e => e.MatKhau).HasMaxLength(255);

            entity.HasOne(d => d.MaVaiTroNavigation).WithMany(p => p.NguoiDungs)
                .HasForeignKey(d => d.MaVaiTro)
                .HasConstraintName("FK_NguoiDung_VaiTro");
        });

        modelBuilder.Entity<Phat>(entity =>
        {
            entity.HasKey(e => e.MaPhat).HasName("PK__Phat__4AC072E2B9FAF63A");

            entity.ToTable("Phat");

            entity.Property(e => e.LyDo).HasMaxLength(500);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoTien).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThaiThanhToan)
                .HasMaxLength(50)
                .HasDefaultValue("Chưa thanh toán");

            entity.HasOne(d => d.MaPhieuMuonNavigation).WithMany(p => p.Phats)
                .HasForeignKey(d => d.MaPhieuMuon)
                .HasConstraintName("FK_Phat_PhieuMuon");
        });

        modelBuilder.Entity<PhieuMuon>(entity =>
        {
            entity.HasKey(e => e.MaPhieuMuon).HasName("PK__PhieuMuo__C4C82222F0B1CF92");

            entity.ToTable("PhieuMuon");

            entity.Property(e => e.MaSv)
                .HasMaxLength(50)
                .HasColumnName("MaSV");
            entity.Property(e => e.MaVach).HasMaxLength(50);
            entity.Property(e => e.NgayHenTra).HasColumnType("datetime");
            entity.Property(e => e.NgayMuon)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Đang mượn");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.PhieuMuons)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK_PhieuMuon_NguoiDung");

            entity.HasOne(d => d.MaSvNavigation).WithMany(p => p.PhieuMuons)
                .HasForeignKey(d => d.MaSv)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PhieuMuon_TheThuVien");

            entity.HasOne(d => d.MaVachNavigation).WithMany(p => p.PhieuMuons)
                .HasForeignKey(d => d.MaVach)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PhieuMuon_CuonSach");
        });

        modelBuilder.Entity<PhieuTra>(entity =>
        {
            entity.HasKey(e => e.MaPhieuTra).HasName("PK__PhieuTra__1D880A464D138EC1");

            entity.ToTable("PhieuTra");

            entity.HasIndex(e => e.MaPhieuMuon, "UQ__PhieuTra__C4C82223ACC1D572").IsUnique();

            entity.Property(e => e.NgayTra)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TinhTrangTra).HasMaxLength(255);

            entity.HasOne(d => d.MaPhieuMuonNavigation).WithOne(p => p.PhieuTra)
                .HasForeignKey<PhieuTra>(d => d.MaPhieuMuon)
                .HasConstraintName("FK_PhieuTra_PhieuMuon");
        });

        modelBuilder.Entity<Sach>(entity =>
        {
            entity.HasKey(e => e.MaSach).HasName("PK__Sach__B235742D133C58BC");

            entity.ToTable("Sach");

            entity.Property(e => e.AnhBia).HasMaxLength(500);
            entity.Property(e => e.NhaXuatBan).HasMaxLength(255);
            entity.Property(e => e.TacGia).HasMaxLength(255);
            entity.Property(e => e.TenSach).HasMaxLength(255);
        });

        modelBuilder.Entity<ThanhLy>(entity =>
        {
            entity.HasKey(e => e.MaThanhLy).HasName("PK__ThanhLy__7EF122A91982605B");

            entity.ToTable("ThanhLy");

            entity.HasIndex(e => e.MaVach, "UQ__ThanhLy__8BBF4A1CF911EB16").IsUnique();

            entity.Property(e => e.LyDoThanhLy).HasMaxLength(500);
            entity.Property(e => e.MaVach).HasMaxLength(50);
            entity.Property(e => e.NgayThanhLy).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.MaVachNavigation).WithOne(p => p.ThanhLy)
                .HasForeignKey<ThanhLy>(d => d.MaVach)
                .HasConstraintName("FK_ThanhLy_CuonSach");
        });

        modelBuilder.Entity<TheThuVien>(entity =>
        {
            entity.HasKey(e => e.MaSv).HasName("PK__TheThuVi__2725081AC2D00A93");

            entity.ToTable("TheThuVien");

            entity.Property(e => e.MaSv)
                .HasMaxLength(50)
                .HasColumnName("MaSV");
            entity.Property(e => e.DangHoatDong).HasDefaultValue(true);

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.TheThuViens)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK_TheThuVien_NguoiDung");
        });

        modelBuilder.Entity<ThongBao>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ThongBao__3214EC27B0F45C67");

            entity.ToTable("ThongBao");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaSv)
                .HasMaxLength(50)
                .HasColumnName("MaSV");
            entity.Property(e => e.ThoiGian)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Chưa xem");

            entity.HasOne(d => d.MaSvNavigation).WithMany(p => p.ThongBaos)
                .HasForeignKey(d => d.MaSv)
                .HasConstraintName("FK__ThongBao__MaSV__76969D2E");
        });

        modelBuilder.Entity<VaiTro>(entity =>
        {
            entity.HasKey(e => e.MaVaiTro).HasName("PK__VaiTro__C24C41CF7EB76A28");

            entity.ToTable("VaiTro");

            entity.Property(e => e.TenVaiTro).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
