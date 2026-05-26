namespace MusicApi.Models;

public class Playlist
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<PlaylistSong> PlaylistSongs { get; set; } = new();
}
