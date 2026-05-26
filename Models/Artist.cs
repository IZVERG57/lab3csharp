namespace MusicApi.Models;

public class Artist
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int YearFounded { get; set; }
    public List<Album> Albums { get; set; } = new();
}
