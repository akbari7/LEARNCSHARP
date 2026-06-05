using LearnCsharp.Models.DTOs.Siswa;
using LearnCsharp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LearnCsharp.Controllers;

/// <summary>
/// Endpoint untuk master data siswa.
/// Controller ini TIDAK query database langsung — semua lewat ISiswaService.
/// </summary>
[ApiController]
[Route("api/siswa")]
public class SiswaController : ControllerBase
{
    private readonly ISiswaService _siswaService;

    public SiswaController(ISiswaService siswaService)
    {
        _siswaService = siswaService;
    }

    /// <summary>Ambil data siswa. Soft-deleted tidak dikembalikan.</summary>
    /// <remarks>
    /// Query params (semua optional):
    ///   - page: halaman (1-based). Kalau ada → response pakai wrapper { data, pagination }. Kalau kosong → tampilin semua.
    ///   - pageSize: item per halaman (default 10, max 100). Hanya dipakai jika page ada.
    ///   - sort: id | nis | nama | created_at | updated_at. Default "id".
    ///   - order: asc | desc. Default "asc".
    /// </remarks>
    /// <response code="200">Berhasil mengambil daftar siswa (selalu return wrapper object).</response>
    [HttpGet]
    [ProducesResponseType(typeof(LearnCsharp.Models.DTOs.Common.PagedResult<SiswaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? page,
        [FromQuery] int? pageSize,
        [FromQuery] string? sort,
        [FromQuery] string? order)
    {
        var result = await _siswaService.GetAllAsync(page, pageSize, sort, order);
        return Ok(result);
    }

    /// <summary>Ambil data siswa berdasarkan ID.</summary>
    /// <param name="id">ID siswa</param>
    /// <response code="200">Siswa ditemukan.</response>
    /// <response code="404">Siswa tidak ditemukan.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SiswaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _siswaService.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(new { message = $"Siswa dengan ID {id} tidak ditemukan." });
        }
        return Ok(result);
    }

    /// <summary>Buat siswa baru.</summary>
    /// <param name="request">Data siswa baru</param>
    /// <response code="201">Siswa berhasil dibuat.</response>
    /// <response code="400">Data tidak valid (validasi otomatis oleh Data Annotations).</response>
    /// <response code="409">NIS sudah dipakai siswa lain.</response>
    [HttpPost]
    [ProducesResponseType(typeof(SiswaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateSiswaRequest request)
    {
        try
        {
            var result = await _siswaService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>Update data siswa (full replace — semua field wajib diisi).</summary>
    /// <param name="id">ID siswa</param>
    /// <param name="request">Data siswa yang baru</param>
    /// <response code="200">Siswa berhasil diupdate.</response>
    /// <response code="400">Data tidak valid.</response>
    /// <response code="404">Siswa tidak ditemukan.</response>
    /// <response code="409">NIS sudah dipakai siswa lain.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SiswaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSiswaRequest request)
    {
        try
        {
            var result = await _siswaService.UpdateAsync(id, request);
            if (result == null)
            {
                return NotFound(new { message = $"Siswa dengan ID {id} tidak ditemukan." });
            }
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>Hapus siswa berdasarkan ID.</summary>
    /// <param name="id">ID siswa</param>
    /// <response code="204">Siswa berhasil dihapus.</response>
    /// <response code="404">Siswa tidak ditemukan.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _siswaService.DeleteAsync(id);
        if (!success)
        {
            return NotFound(new { message = $"Siswa dengan ID {id} tidak ditemukan." });
        }
        return NoContent();
    }
}
