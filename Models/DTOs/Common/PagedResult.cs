namespace LearnCsharp.Models.DTOs.Common;

/// <summary>
/// Generic wrapper untuk response list endpoint.
/// - Data: array of items (selalu ada, meskipun kosong)
/// - Pagination: null jika tidak pakai pagination, terisi jika pakai ?page=...
/// </summary>
public class PagedResult<T>
{
    public IEnumerable<T> Data { get; set; } = Array.Empty<T>();
    public Pagination? Pagination { get; set; }
}
