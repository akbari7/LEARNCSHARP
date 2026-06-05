using LearnCsharp.Models.DTOs.Siswa;

namespace LearnCsharp.Services.Interfaces;

/// <summary>
/// Kontrak untuk service Siswa. Semua logika bisnis siswa ada di sini,
/// controller hanya menerima request dan mengembalikan response.
/// </summary>
public interface ISiswaService
{
    /// <summary>Ambil semua data siswa, diurutkan berdasarkan ID.</summary>
    Task<IEnumerable<SiswaDto>> GetAllAsync();

    /// <summary>Ambil siswa berdasarkan ID. Mengembalikan null jika tidak ditemukan.</summary>
    Task<SiswaDto?> GetByIdAsync(int id);

    /// <summary>Buat siswa baru. Throw InvalidOperationException jika NIS sudah dipakai.</summary>
    Task<SiswaDto> CreateAsync(CreateSiswaRequest request);

    /// <summary>Update siswa (full replace). Mengembalikan null jika ID tidak ditemukan.</summary>
    Task<SiswaDto?> UpdateAsync(int id, UpdateSiswaRequest request);

    /// <summary>Hapus siswa. Mengembalikan false jika ID tidak ditemukan.</summary>
    Task<bool> DeleteAsync(int id);

    /// <summary>Cek apakah NIS sudah dipakai siswa lain (untuk validasi unik).</summary>
    Task<bool> NisExistsAsync(string nis, int? excludeId = null);
}
