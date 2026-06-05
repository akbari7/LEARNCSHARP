using LearnCsharp.Models.DTOs.Common;
using LearnCsharp.Models.DTOs.Guru;

namespace LearnCsharp.Services.Interfaces;

/// <summary>
/// Kontrak untuk service Guru. Semua logika bisnis guru ada di sini,
/// controller hanya menerima request dan mengembalikan response.
/// </summary>
public interface IGuruService
{
    /// <summary>
    /// Ambil data guru. Soft-deleted (deleted_at != null) tidak dikembalikan.
    /// </summary>
    /// <param name="page">Null = tampilkan semua. Ada nilai = paginate (1-based).</param>
    /// <param name="pageSize">Jumlah item per halaman (default 10, max 100). Hanya dipakai jika page != null.</param>
    /// <param name="sort">Field untuk ORDER BY. Null/empty = default "id". Whitelist: id, nip, nama, created_at, updated_at.</param>
    /// <param name="order">Arah sort: "asc" atau "desc". Default "asc". Case-insensitive.</param>
    Task<PagedResult<GuruDto>> GetAllAsync(int? page = null, int? pageSize = null, string? sort = null, string? order = null);

    /// <summary>Ambil guru berdasarkan ID. Mengembalikan null jika tidak ditemukan atau sudah soft-deleted.</summary>
    Task<GuruDto?> GetByIdAsync(int id);

    /// <summary>Buat guru baru. Throw InvalidOperationException jika NIP sudah dipakai.</summary>
    Task<GuruDto> CreateAsync(CreateGuruRequest request);

    /// <summary>Update guru (full replace). Mengembalikan null jika ID tidak ditemukan atau sudah soft-deleted.</summary>
    Task<GuruDto?> UpdateAsync(int id, UpdateGuruRequest request);

    /// <summary>Soft delete guru (set deleted_at = NOW). Mengembalikan false jika ID tidak ditemukan atau sudah dihapus.</summary>
    Task<bool> DeleteAsync(int id);

    /// <summary>Cek apakah NIP sudah dipakai (termasuk data soft-deleted, agar tetap unik).</summary>
    Task<bool> NipExistsAsync(string nip, int? excludeId = null);
}
