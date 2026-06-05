using LearnCsharp.Models.DTOs.Common;
using LearnCsharp.Models.DTOs.Siswa;

namespace LearnCsharp.Services.Interfaces;

/// <summary>
/// Kontrak untuk service Siswa. Semua logika bisnis siswa ada di sini,
/// controller hanya menerima request dan mengembalikan response.
/// </summary>
public interface ISiswaService
{
    /// <summary>
    /// Ambil data siswa. Soft-deleted (deleted_at != null) tidak dikembalikan.
    /// </summary>
    /// <param name="page">Null = tampilkan semua. Ada nilai = paginate (1-based).</param>
    /// <param name="pageSize">Jumlah item per halaman (default 10, max 100). Hanya dipakai jika page != null.</param>
    /// <param name="sort">Field untuk ORDER BY. Null/empty = default "id". Whitelist: id, nis, nama, created_at, updated_at.</param>
    /// <param name="order">Arah sort: "asc" atau "desc". Default "asc". Case-insensitive.</param>
    Task<PagedResult<SiswaDto>> GetAllAsync(int? page = null, int? pageSize = null, string? sort = null, string? order = null);

    /// <summary>Ambil siswa berdasarkan ID. Mengembalikan null jika tidak ditemukan atau sudah soft-deleted.</summary>
    Task<SiswaDto?> GetByIdAsync(int id);

    /// <summary>Buat siswa baru. Throw InvalidOperationException jika NIS sudah dipakai.</summary>
    Task<SiswaDto> CreateAsync(CreateSiswaRequest request);

    /// <summary>Update siswa (full replace). Mengembalikan null jika ID tidak ditemukan atau sudah soft-deleted.</summary>
    Task<SiswaDto?> UpdateAsync(int id, UpdateSiswaRequest request);

    /// <summary>Soft delete siswa (set deleted_at = NOW). Mengembalikan false jika ID tidak ditemukan atau sudah dihapus.</summary>
    Task<bool> DeleteAsync(int id);

    /// <summary>Cek apakah NIS sudah dipakai (termasuk data soft-deleted, agar tetap unik).</summary>
    Task<bool> NisExistsAsync(string nis, int? excludeId = null);
}
