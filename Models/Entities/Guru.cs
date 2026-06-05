using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LearnCsharp.Models.Entities;

/// <summary>
/// Entity untuk tabel guru (master data guru).
/// Field sesuai dengan skema database di CLAUDE.md.
/// </summary>
[Table("guru")]
public class Guru
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>Nomor Induk Pegawai. Unik, tidak boleh kosong.</summary>
    [Required]
    [MaxLength(20)]
    [Column("nip")]
    public string Nip { get; set; } = string.Empty;

    /// <summary>Nama lengkap guru.</summary>
    [Required]
    [MaxLength(100)]
    [Column("nama")]
    public string Nama { get; set; } = string.Empty;

    /// <summary>Alamat guru. Boleh kosong (opsional).</summary>
    [Column("alamat", TypeName = "TEXT")]
    public string? Alamat { get; set; }

    /// <summary>Tanggal data dibuat. Diset otomatis saat insert.</summary>
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>Tanggal data terakhir diubah. Diset otomatis saat insert dan update.</summary>
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Soft delete timestamp. NULL = data aktif, terisi = data sudah dihapus (tersembunyi dari list).
    /// </summary>
    [Column("deleted_at")]
    public DateTime? DeletedAt { get; set; }
}
