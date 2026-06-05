using LearnCsharp.Models.DTOs.Guru;
using LearnCsharp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LearnCsharp.Controllers;

/// <summary>
/// Endpoint untuk master data guru.
/// Controller ini TIDAK query database langsung — semua lewat IGuruService.
/// </summary>
[ApiController]
[Route("api/guru")]
public class GuruController : ControllerBase
{
    private readonly IGuruService _guruService;

    public GuruController(IGuruService guruService)
    {
        _guruService = guruService;
    }

    /// <summary>Ambil data guru. Soft-deleted tidak dikembalikan.</summary>
    /// <remarks>
    /// Query params (semua optional):
    ///   - page: halaman (1-based). Kalau ada → response pakai wrapper { data, pagination }. Kalau kosong → tampilin semua.
    ///   - pageSize: item per halaman (default 10, max 100). Hanya dipakai jika page ada.
    ///   - sort: id | nip | nama | created_at | updated_at. Default "id".
    ///   - order: asc | desc. Default "asc".
    /// </remarks>
    /// <response code="200">Berhasil mengambil daftar guru (selalu return wrapper object).</response>
    [HttpGet]
    [ProducesResponseType(typeof(LearnCsharp.Models.DTOs.Common.PagedResult<GuruDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? page,
        [FromQuery] int? pageSize,
        [FromQuery] string? sort,
        [FromQuery] string? order)
    {
        var result = await _guruService.GetAllAsync(page, pageSize, sort, order);
        return Ok(result);
    }

    /// <summary>Ambil data guru berdasarkan ID.</summary>
    /// <param name="id">ID guru</param>
    /// <response code="200">Guru ditemukan.</response>
    /// <response code="404">Guru tidak ditemukan.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(GuruDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _guruService.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(new { message = $"Guru dengan ID {id} tidak ditemukan." });
        }
        return Ok(result);
    }

    /// <summary>Buat guru baru.</summary>
    /// <param name="request">Data guru baru</param>
    /// <response code="201">Guru berhasil dibuat.</response>
    /// <response code="400">Data tidak valid (validasi otomatis oleh Data Annotations).</response>
    /// <response code="409">NIP sudah dipakai guru lain.</response>
    [HttpPost]
    [ProducesResponseType(typeof(GuruDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateGuruRequest request)
    {
        try
        {
            var result = await _guruService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>Update data guru (full replace — semua field wajib diisi).</summary>
    /// <param name="id">ID guru</param>
    /// <param name="request">Data guru yang baru</param>
    /// <response code="200">Guru berhasil diupdate.</response>
    /// <response code="400">Data tidak valid.</response>
    /// <response code="404">Guru tidak ditemukan.</response>
    /// <response code="409">NIP sudah dipakai guru lain.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(GuruDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateGuruRequest request)
    {
        try
        {
            var result = await _guruService.UpdateAsync(id, request);
            if (result == null)
            {
                return NotFound(new { message = $"Guru dengan ID {id} tidak ditemukan." });
            }
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>Hapus guru berdasarkan ID.</summary>
    /// <param name="id">ID guru</param>
    /// <response code="204">Guru berhasil dihapus.</response>
    /// <response code="404">Guru tidak ditemukan.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _guruService.DeleteAsync(id);
        if (!success)
        {
            return NotFound(new { message = $"Guru dengan ID {id} tidak ditemukan." });
        }
        return NoContent();
    }
}
