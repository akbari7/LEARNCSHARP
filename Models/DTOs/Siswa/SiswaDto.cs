namespace LearnCsharp.Models.DTOs.Siswa;

/// <summary>
/// Response DTO untuk data siswa yang dikembalikan dari API.
/// Jangan kembalikan entity langsung, selalu pakai DTO ini.
/// </summary>
public class SiswaDto
{
    public int Id { get; set; }
    public string Nis { get; set; } = string.Empty;
    public string Nama { get; set; } = string.Empty;
    public string? Alamat { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
