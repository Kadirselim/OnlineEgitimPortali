using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Web.Models;

public partial class ProjeContext : DbContext
{
    public ProjeContext()
    {
    }

    public ProjeContext(DbContextOptions<ProjeContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Dersler> Derslers { get; set; }

    public virtual DbSet<Kullanicilar> Kullanicilars { get; set; }

    public virtual DbSet<KursKayitlari> KursKayitlaris { get; set; }

    public virtual DbSet<Kurslar> Kurslars { get; set; }

    public virtual DbSet<OdevTeslimleri> OdevTeslimleris { get; set; }

    public virtual DbSet<Odevler> Odevlers { get; set; }
    public DbSet<OgrenciKurs> OgrenciKurslari { get; set; }

    public DbSet<DersIcerikleri> DersIcerikleris { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-QVRVG6I\\SQLEXPRESS;Database=PROJE;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dersler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Dersler__3213E83FF03AF70B");

            entity.ToTable("Dersler");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DersAdi)
                .HasMaxLength(150)
                .HasColumnName("ders_adi");
            entity.Property(e => e.DosyaLinki).HasColumnName("dosya_linki");
            entity.Property(e => e.KursId).HasColumnName("kurs_id");
            entity.Property(e => e.VideoLinki).HasColumnName("video_linki");

            entity.HasOne(d => d.Kurs).WithMany(p => p.Derslers)
                .HasForeignKey(d => d.KursId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Dersler_Kurslar");
        });

        modelBuilder.Entity<Kullanicilar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kullanic__3213E83F50B60BCA");

            entity.ToTable("Kullanicilar");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Ad)
                .HasMaxLength(50)
                .HasColumnName("ad");
            entity.Property(e => e.Email)
                .HasMaxLength(40)
                .HasColumnName("email");
            entity.Property(e => e.Rol)
                .HasMaxLength(15)
                .HasColumnName("rol");
            entity.Property(e => e.Sifre)
                .HasMaxLength(70)
                .HasColumnName("sifre");
            entity.Property(e => e.Soyad)
                .HasMaxLength(50)
                .HasColumnName("soyad");
        });

        modelBuilder.Entity<KursKayitlari>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__KursKayi__3213E83F05F7346B");

            entity.ToTable("KursKayitlari");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.KursId).HasColumnName("kurs_id");
            entity.Property(e => e.OgrenciId).HasColumnName("ogrenci_id");

            entity.HasOne(d => d.Kurs).WithMany(p => p.KursKayitlaris)
                .HasForeignKey(d => d.KursId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("KursKayitlari_Kurs");

            entity.HasOne(d => d.Ogrenci).WithMany(p => p.KursKayitlaris)
                .HasForeignKey(d => d.OgrenciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("KursKayitlari_Ogrenci");
        });

        modelBuilder.Entity<Kurslar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kurslar__3213E83F730301B0");

            entity.ToTable("Kurslar");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Aciklama)
                .HasMaxLength(500)
                .HasColumnName("aciklama");
            entity.Property(e => e.KursAdi)
                .HasMaxLength(100)
                .HasColumnName("kurs_adi");
            entity.Property(e => e.OgretmenId).HasColumnName("ogretmen_id");

            entity.HasOne(d => d.Ogretmen).WithMany(p => p.Kurslars)
                .HasForeignKey(d => d.OgretmenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Kurslar_Kullanicilar");
        });

        modelBuilder.Entity<OdevTeslimleri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OdevTesl__3213E83F02332C0B");

            entity.ToTable("OdevTeslimleri");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Dosya).HasColumnName("dosya");
            entity.Property(e => e.OdevId).HasColumnName("odev_id");
            entity.Property(e => e.OgrenciId).HasColumnName("ogrenci_id");
            entity.Property(e => e.Puan)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("puan");

            entity.HasOne(d => d.Odev).WithMany(p => p.OdevTeslimleris)
                .HasForeignKey(d => d.OdevId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("OdevTeslimleri_Odev");

            entity.HasOne(d => d.Ogrenci).WithMany(p => p.OdevTeslimleris)
                .HasForeignKey(d => d.OgrenciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("OdevTeslimleri_Ogrenci");
        });

        modelBuilder.Entity<Odevler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Odevler__3213E83F29E36742");

            entity.ToTable("Odevler");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Aciklama).HasColumnName("aciklama");
            entity.Property(e => e.KursId).HasColumnName("kurs_id");
            entity.Property(e => e.OdevAdi)
                .HasMaxLength(150)
                .HasColumnName("odev_adi");
            entity.Property(e => e.TeslimTarihi)
                .HasColumnType("datetime")
                .HasColumnName("teslim_tarihi");

            entity.HasOne(d => d.Kurs).WithMany(p => p.Odevlers)
                .HasForeignKey(d => d.KursId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Odevler_Kurslar");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
