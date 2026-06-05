using LearnCsharp.Data;
using LearnCsharp.Models.DTOs.Siswa;
using LearnCsharp.Models.Entities;
using LearnCsharp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LearnCsharp.Services;

/// <summary>
/// Implementasi ISiswaService.
/// Semua akses database siswa harus lewat service ini, bukan langsung dari controller.
/// </summary>
public class SiswaService : ISiswaService
{
    private readonly AppDbContext _context;

    public SiswaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SiswaDto>> GetAllAsync()
    {
        return await _context.Siswa
            .OrderBy(s => s.Id)
            .Select(s => new SiswaDto
            {
                Id = s.Id,
                Nis = s.Nis,
                Nama = s.Nama,
                Alamat = s.Alamat,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<SiswaDto?> GetByIdAsync(int id)
    {
        var siswa = await _context.Siswa.FindAsync(id);
        if (siswa == null) return null;

        return MapToDto(siswa);
    }

    public async Task<SiswaDto> CreateAsync(CreateSiswaRequest request)
    {
        // Validasi NIS unik di level service (selain validasi DB)
        if (await NisExistsAsync(request.Nis))
        {
            throw new InvalidOperationException($"NIS '{request.Nis}' sudah dipakai siswa lain.");
        }

        var siswa = new Siswa
        {
            Nis = request.Nis,
            Nama = request.Nama,
            Alamat = request.Alamat,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.Siswa.Add(siswa);
        await _context.SaveChangesAsync();

        return MapToDto(siswa);
    }

    public async Task<SiswaDto?> UpdateAsync(int id, UpdateSiswaRequest request)
    {
        var siswa = await _context.Siswa.FindAsync(id);
        if (siswa == null) return null;

        // Validasi NIS unik, kecualikan siswa ini sendiri
        if (await NisExistsAsync(request.Nis, excludeId: id))
        {
            throw new InvalidOperationException($"NIS '{request.Nis}' sudah dipakai siswa lain.");
        }

        siswa.Nis = request.Nis;
        siswa.Nama = request.Nama;
        siswa.Alamat = request.Alamat;
        siswa.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return MapToDto(siswa);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var siswa = await _context.Siswa.FindAsync(id);
        if (siswa == null) return false;

        _context.Siswa.Remove(siswa);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> NisExistsAsync(string nis, int? excludeId = null)
    {
        var query = _context.Siswa.Where(s => s.Nis == nis);
        if (excludeId.HasValue)
        {
            query = query.Where(s => s.Id != excludeId.Value);
        }
        return await query.AnyAsync();
    }

    /// <summary>Helper untuk map entity ke DTO. Konsisten dipakai di semua method.</summary>
    private static SiswaDto MapToDto(Siswa siswa) => new()
    {
        Id = siswa.Id,
        Nis = siswa.Nis,
        Nama = siswa.Nama,
        Alamat = siswa.Alamat,
        CreatedAt = siswa.CreatedAt,
        UpdatedAt = siswa.UpdatedAt
    };
}
