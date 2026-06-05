using System.Data;
using Dapper;
using LearnCsharp.Models.DTOs.Common;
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

    // Whitelist field yang boleh dipakai untuk ORDER BY (cegah SQL injection).
    // Key: input dari user (lowercase). Value: kolom DB yang aman.
    private static readonly Dictionary<string, string> SortableFields = new(StringComparer.OrdinalIgnoreCase)
    {
        { "id", "id" },
        { "nis", "nis" },
        { "nama", "nama" },
        { "created_at", "created_at" },
        { "updated_at", "updated_at" }
    };

    public SiswaService(IDbConnection db)
    {
        _db = db;
    }

    public async Task<PagedResult<SiswaDto>> GetAllAsync(
        int? page = null,
        int? pageSize = null,
        string? sort = null,
        string? order = null)
    {
        // Normalisasi & validasi parameter
        var sortColumn = ResolveSortColumn(sort);
        var sortOrder = ResolveSortOrder(order);
        var effectivePageSize = ClampPageSize(pageSize ?? 10);
        var effectivePage = page.HasValue ? Math.Max(1, page.Value) : 1;

        // Bangun SQL dasar (selalu filter soft-deleted)
        var sql = @"
            SELECT
                id,
                nis,
                nama,
                alamat,
                created_at AS CreatedAt,
                updated_at AS UpdatedAt
            FROM siswa
            WHERE deleted_at IS NULL
            ORDER BY " + sortColumn + " " + sortOrder;

        // Kalau ada page, tambahkan LIMIT/OFFSET
        if (page.HasValue)
        {
            sql += $"\n            LIMIT @PageSize OFFSET @Offset";
        }

        var queryParams = new DynamicParameters();
        if (page.HasValue)
        {
            queryParams.Add("PageSize", effectivePageSize);
            queryParams.Add("Offset", (effectivePage - 1) * effectivePageSize);
        }

        var data = await _db.QueryAsync<SiswaDto>(sql, queryParams);

        // Kalau paginate, hitung total items + total pages
        Pagination? pagination = null;
        if (page.HasValue)
        {
            const string countSql = "SELECT COUNT(*) FROM siswa WHERE deleted_at IS NULL";
            var totalItems = await _db.ExecuteScalarAsync<int>(countSql);
            pagination = new Pagination
            {
                Page = effectivePage,
                PageSize = effectivePageSize,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling((double)totalItems / effectivePageSize)
            };
        }

        return new PagedResult<SiswaDto>
        {
            Data = data,
            Pagination = pagination
        };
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
            WHERE id = @Id AND deleted_at IS NULL";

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
            WHERE id = @Id AND deleted_at IS NULL";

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
        // Soft delete: set deleted_at = NOW() (bukan hapus row)
        const string sql = @"
            UPDATE siswa
            SET deleted_at = NOW()
            WHERE id = @Id AND deleted_at IS NULL";

        var affected = await _db.ExecuteAsync(sql, new { Id = id });
        return affected > 0;
    }

    public async Task<bool> NisExistsAsync(string nis, int? excludeId = null)
    {
        // Cek NIS di semua row (termasuk soft-deleted) supaya tetap unik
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

    // ===== Helper methods =====

    /// <summary>Map input sort ke kolom DB yang aman. Default "id" kalau input kosong/tidak dikenal.</summary>
    private static string ResolveSortColumn(string? sort)
    {
        if (string.IsNullOrWhiteSpace(sort)) return "id";
        return SortableFields.TryGetValue(sort, out var column) ? column : "id";
    }

    /// <summary>Normalisasi order ke "asc" atau "desc". Default "asc".</summary>
    private static string ResolveSortOrder(string? order)
    {
        return order?.ToLowerInvariant() switch
        {
            "desc" => "DESC",
            _ => "ASC"
        };
    }

    /// <summary>Clamp pageSize ke range aman [1, 100]. Default 10.</summary>
    private static int ClampPageSize(int pageSize)
    {
        return Math.Clamp(pageSize, 1, 100);
    }
}
