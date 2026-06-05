using LearnCsharp.Models.DTOs.Guru;

namespace LearnCsharp.Services.Interfaces;

/// <summary>
/// Kontrak untuk service Guru. Semua logika bisnis guru ada di sini,
/// controller hanya menerima request dan mengembalikan response.
/// </summary>
public interface IGuruService
{
    /// <summary>Ambil semua data guru, diurutkan berdasarkan ID.</summary>
    Task<IEnumerable<GuruDto>> GetAllAsync();

    /// <summary>Ambil guru berdasarkan ID. Mengembalikan null jika tidak ditemukan.</summary>
    Task<GuruDto?> GetByIdAsync(int id);

    /// <summary>Buat guru baru. Throw InvalidOperationException jika NIP sudah dipakai.</summary>
    Task<GuruDto> CreateAsync(CreateGuruRequest request);

    /// <summary>Update guru (full replace). Mengembalikan null jika ID tidak ditemukan.</summary>
    Task<GuruDto?> UpdateAsync(int id, UpdateGuruRequest request);

    /// <summary>Hapus guru. Mengembalikan false jika ID tidak ditemukan.</summary>
    Task<bool> DeleteAsync(int id);

    /// <summary>Cek apakah NIP sudah dipakai guru lain (untuk validasi unik).</summary>
    Task<bool> NipExistsAsync(string nip, int? excludeId = null);
}
