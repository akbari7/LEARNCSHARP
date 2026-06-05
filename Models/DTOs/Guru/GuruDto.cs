namespace LearnCsharp.Models.DTOs.Guru;

/// <summary>
/// Response DTO untuk data guru yang dikembalikan dari API.
/// Jangan kembalikan entity langsung, selalu pakai DTO ini.
/// </summary>
public class GuruDto
{
    public int Id { get; set; }
    public string Nip { get; set; } = string.Empty;
    public string Nama { get; set; } = string.Empty;
    public string? Alamat { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
