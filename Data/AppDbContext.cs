using LearnCsharp.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearnCsharp.Data;

/// <summary>
/// DbContext utama untuk aplikasi Sistem Akademik.
/// Konfigurasi entity dan relasi ada di sini.
/// Connection string di-register di Program.cs.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>Tabel siswa (master data siswa).</summary>
    public DbSet<Siswa> Siswa { get; set; }

    /// <summary>Tabel guru (master data guru).</summary>
    public DbSet<Guru> Guru { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Konfigurasi entity Siswa
        modelBuilder.Entity<Siswa>(entity =>
        {
            // NIS harus unik (sesuai schema DB: UNIQUE constraint)
            entity.HasIndex(s => s.Nis).IsUnique();
        });

        // Konfigurasi entity Guru
        modelBuilder.Entity<Guru>(entity =>
        {
            // NIP harus unik (sesuai schema DB: UNIQUE constraint)
            entity.HasIndex(g => g.Nip).IsUnique();
        });
    }
}
