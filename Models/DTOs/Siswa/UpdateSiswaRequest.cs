using System.ComponentModel.DataAnnotations;

namespace LearnCsharp.Models.DTOs.Siswa;

/// <summary>
/// Request DTO untuk endpoint PUT /api/siswa/{id} (full replace).
/// Semua field wajib diisi sama seperti Create.
/// </summary>
public class UpdateSiswaRequest
{
    /// <summary>Nomor Induk Siswa. Wajib diisi, maksimal 20 karakter, harus unik.</summary>
    [Required(ErrorMessage = "NIS wajib diisi")]
    [MaxLength(20, ErrorMessage = "NIS maksimal 20 karakter")]
    public string Nis { get; set; } = string.Empty;

    /// <summary>Nama lengkap siswa. Wajib diisi, maksimal 100 karakter.</summary>
    [Required(ErrorMessage = "Nama wajib diisi")]
    [MaxLength(100, ErrorMessage = "Nama maksimal 100 karakter")]
    public string Nama { get; set; } = string.Empty;

    /// <summary>Alamat siswa. Opsional.</summary>
    public string? Alamat { get; set; }
}
