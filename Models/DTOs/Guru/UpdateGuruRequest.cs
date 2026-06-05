using System.ComponentModel.DataAnnotations;

namespace LearnCsharp.Models.DTOs.Guru;

/// <summary>
/// Request DTO untuk endpoint PUT /api/guru/{id} (full replace).
/// Semua field wajib diisi sama seperti Create.
/// </summary>
public class UpdateGuruRequest
{
    /// <summary>Nomor Induk Pegawai. Wajib diisi, maksimal 20 karakter, harus unik.</summary>
    [Required(ErrorMessage = "NIP wajib diisi")]
    [MaxLength(20, ErrorMessage = "NIP maksimal 20 karakter")]
    public string Nip { get; set; } = string.Empty;

    /// <summary>Nama lengkap guru. Wajib diisi, maksimal 100 karakter.</summary>
    [Required(ErrorMessage = "Nama wajib diisi")]
    [MaxLength(100, ErrorMessage = "Nama maksimal 100 karakter")]
    public string Nama { get; set; } = string.Empty;

    /// <summary>Alamat guru. Opsional.</summary>
    public string? Alamat { get; set; }
}
