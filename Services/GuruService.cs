using LearnCsharp.Data;
using LearnCsharp.Models.DTOs.Guru;
using LearnCsharp.Models.Entities;
using LearnCsharp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LearnCsharp.Services;

/// <summary>
/// Implementasi IGuruService.
/// Semua akses database guru harus lewat service ini, bukan langsung dari controller.
/// </summary>
public class GuruService : IGuruService
{
    private readonly AppDbContext _context;

    public GuruService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GuruDto>> GetAllAsync()
    {
        return await _context.Guru
            .OrderBy(g => g.Id)
            .Select(g => new GuruDto
            {
                Id = g.Id,
                Nip = g.Nip,
                Nama = g.Nama,
                Alamat = g.Alamat,
                CreatedAt = g.CreatedAt,
                UpdatedAt = g.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<GuruDto?> GetByIdAsync(int id)
    {
        var guru = await _context.Guru.FindAsync(id);
        if (guru == null) return null;

        return MapToDto(guru);
    }

    public async Task<GuruDto> CreateAsync(CreateGuruRequest request)
    {
        // Validasi NIP unik di level service (selain validasi DB)
        if (await NipExistsAsync(request.Nip))
        {
            throw new InvalidOperationException($"NIP '{request.Nip}' sudah dipakai guru lain.");
        }

        var guru = new Guru
        {
            Nip = request.Nip,
            Nama = request.Nama,
            Alamat = request.Alamat,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.Guru.Add(guru);
        await _context.SaveChangesAsync();

        return MapToDto(guru);
    }

    public async Task<GuruDto?> UpdateAsync(int id, UpdateGuruRequest request)
    {
        var guru = await _context.Guru.FindAsync(id);
        if (guru == null) return null;

        // Validasi NIP unik, kecualikan guru ini sendiri
        if (await NipExistsAsync(request.Nip, excludeId: id))
        {
            throw new InvalidOperationException($"NIP '{request.Nip}' sudah dipakai guru lain.");
        }

        guru.Nip = request.Nip;
        guru.Nama = request.Nama;
        guru.Alamat = request.Alamat;
        guru.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return MapToDto(guru);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var guru = await _context.Guru.FindAsync(id);
        if (guru == null) return false;

        _context.Guru.Remove(guru);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> NipExistsAsync(string nip, int? excludeId = null)
    {
        var query = _context.Guru.Where(g => g.Nip == nip);
        if (excludeId.HasValue)
        {
            query = query.Where(g => g.Id != excludeId.Value);
        }
        return await query.AnyAsync();
    }

    /// <summary>Helper untuk map entity ke DTO. Konsisten dipakai di semua method.</summary>
    private static GuruDto MapToDto(Guru guru) => new()
    {
        Id = guru.Id,
        Nip = guru.Nip,
        Nama = guru.Nama,
        Alamat = guru.Alamat,
        CreatedAt = guru.CreatedAt,
        UpdatedAt = guru.UpdatedAt
    };
}
