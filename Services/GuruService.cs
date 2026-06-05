using System.Data;
using Dapper;
using LearnCsharp.Models.DTOs.Guru;
using LearnCsharp.Services.Interfaces;

namespace LearnCsharp.Services;

/// <summary>
/// Implementasi IGuruService dengan Dapper (raw SQL).
/// Sesuai CLAUDE.md: semua query data lewat IDbConnection, EF Core HANYA untuk migration.
/// </summary>
public class GuruService : IGuruService
{
    private readonly IDbConnection _db;

    public GuruService(IDbConnection db)
    {
        _db = db;
    }

    public async Task<IEnumerable<GuruDto>> GetAllAsync()
    {
        const string sql = @"
            SELECT
                id,
                nip,
                nama,
                alamat,
                created_at AS CreatedAt,
                updated_at AS UpdatedAt
            FROM guru
            ORDER BY id";

        return await _db.QueryAsync<GuruDto>(sql);
    }

    public async Task<GuruDto?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                id,
                nip,
                nama,
                alamat,
                created_at AS CreatedAt,
                updated_at AS UpdatedAt
            FROM guru
            WHERE id = @Id";

        return await _db.QueryFirstOrDefaultAsync<GuruDto>(sql, new { Id = id });
    }

    public async Task<GuruDto> CreateAsync(CreateGuruRequest request)
    {
        // Validasi NIP unik sebelum insert (cek di level service)
        if (await NipExistsAsync(request.Nip))
        {
            throw new InvalidOperationException($"NIP '{request.Nip}' sudah dipakai guru lain.");
        }

        const string sql = @"
            INSERT INTO guru (nip, nama, alamat, created_at, updated_at)
            VALUES (@Nip, @Nama, @Alamat, NOW(), NOW());
            SELECT LAST_INSERT_ID();";

        var newId = await _db.ExecuteScalarAsync<int>(sql, request);
        return (await GetByIdAsync(newId))!;
    }

    public async Task<GuruDto?> UpdateAsync(int id, UpdateGuruRequest request)
    {
        // Validasi NIP unik, kecualikan guru ini sendiri
        if (await NipExistsAsync(request.Nip, excludeId: id))
        {
            throw new InvalidOperationException($"NIP '{request.Nip}' sudah dipakai guru lain.");
        }

        const string sql = @"
            UPDATE guru
            SET nip = @Nip,
                nama = @Nama,
                alamat = @Alamat,
                updated_at = NOW()
            WHERE id = @Id";

        var affected = await _db.ExecuteAsync(sql, new
        {
            request.Nip,
            request.Nama,
            request.Alamat,
            Id = id
        });

        if (affected == 0) return null;

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM guru WHERE id = @Id";
        var affected = await _db.ExecuteAsync(sql, new { Id = id });
        return affected > 0;
    }

    public async Task<bool> NipExistsAsync(string nip, int? excludeId = null)
    {
        // Query dengan optional excludeId (untuk kasus Update — jangan hitung diri sendiri)
        var sql = @"
            SELECT COUNT(1)
            FROM guru
            WHERE nip = @Nip" + (excludeId.HasValue ? " AND id != @ExcludeId" : "");

        var count = await _db.ExecuteScalarAsync<int>(sql, new
        {
            Nip = nip,
            ExcludeId = excludeId
        });
        return count > 0;
    }
}
