using System.Data;
using Dapper;
using LearnCsharp.Models.DTOs.Siswa;
using LearnCsharp.Services.Interfaces;

namespace LearnCsharp.Services;

/// <summary>
/// Implementasi ISiswaService dengan Dapper (raw SQL).
/// Sesuai CLAUDE.md: semua query data lewat IDbConnection, EF Core HANYA untuk migration.
/// </summary>
public class SiswaService : ISiswaService
{
    private readonly IDbConnection _db;

    public SiswaService(IDbConnection db)
    {
        _db = db;
    }

    public async Task<IEnumerable<SiswaDto>> GetAllAsync()
    {
        const string sql = @"
            SELECT
                id,
                nis,
                nama,
                alamat,
                created_at AS CreatedAt,
                updated_at AS UpdatedAt
            FROM siswa
            ORDER BY id";

        return await _db.QueryAsync<SiswaDto>(sql);
    }

    public async Task<SiswaDto?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                id,
                nis,
                nama,
                alamat,
                created_at AS CreatedAt,
                updated_at AS UpdatedAt
            FROM siswa
            WHERE id = @Id";

        return await _db.QueryFirstOrDefaultAsync<SiswaDto>(sql, new { Id = id });
    }

    public async Task<SiswaDto> CreateAsync(CreateSiswaRequest request)
    {
        // Validasi NIS unik sebelum insert (cek di level service)
        if (await NisExistsAsync(request.Nis))
        {
            throw new InvalidOperationException($"NIS '{request.Nis}' sudah dipakai siswa lain.");
        }

        const string sql = @"
            INSERT INTO siswa (nis, nama, alamat, created_at, updated_at)
            VALUES (@Nis, @Nama, @Alamat, NOW(), NOW());
            SELECT LAST_INSERT_ID();";

        var newId = await _db.ExecuteScalarAsync<int>(sql, request);
        return (await GetByIdAsync(newId))!;
    }

    public async Task<SiswaDto?> UpdateAsync(int id, UpdateSiswaRequest request)
    {
        // Validasi NIS unik, kecualikan siswa ini sendiri
        if (await NisExistsAsync(request.Nis, excludeId: id))
        {
            throw new InvalidOperationException($"NIS '{request.Nis}' sudah dipakai siswa lain.");
        }

        const string sql = @"
            UPDATE siswa
            SET nis = @Nis,
                nama = @Nama,
                alamat = @Alamat,
                updated_at = NOW()
            WHERE id = @Id";

        var affected = await _db.ExecuteAsync(sql, new
        {
            request.Nis,
            request.Nama,
            request.Alamat,
            Id = id
        });

        if (affected == 0) return null;

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM siswa WHERE id = @Id";
        var affected = await _db.ExecuteAsync(sql, new { Id = id });
        return affected > 0;
    }

    public async Task<bool> NisExistsAsync(string nis, int? excludeId = null)
    {
        // Query dengan optional excludeId (untuk kasus Update — jangan hitung diri sendiri)
        var sql = @"
            SELECT COUNT(1)
            FROM siswa
            WHERE nis = @Nis" + (excludeId.HasValue ? " AND id != @ExcludeId" : "");

        var count = await _db.ExecuteScalarAsync<int>(sql, new
        {
            Nis = nis,
            ExcludeId = excludeId
        });
        return count > 0;
    }
}
