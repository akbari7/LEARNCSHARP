namespace LearnCsharp.Models.DTOs.Common;

/// <summary>
/// Metadata pagination yang dikembalikan saat endpoint dipanggil dengan ?page=...
/// Null = tidak pakai pagination (return semua data).
/// </summary>
public class Pagination
{
    /// <summary>Halaman saat ini (1-based).</summary>
    public int Page { get; set; }

    /// <summary>Jumlah item per halaman.</summary>
    public int PageSize { get; set; }

    /// <summary>Total seluruh data di database (yang aktif, tidak soft-deleted).</summary>
    public int TotalItems { get; set; }

    /// <summary>Total halaman = ceil(TotalItems / PageSize).</summary>
    public int TotalPages { get; set; }
}
