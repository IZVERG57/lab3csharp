using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicApi.Data;
using MusicApi.Models;

namespace MusicApi.Controllers;

[ApiController]
[Route("api/playlists")]
public class PlaylistsController : ControllerBase
{
    private readonly AppDbContext _db;

    public PlaylistsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Playlist>>> GetAll()
    {
        return await _db.Playlists.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Playlist>> GetById(int id)
    {
        var playlist = await _db.Playlists.FirstOrDefaultAsync(p => p.Id == id);
        if (playlist is null) return NotFound();
        return playlist;
    }

    [HttpGet("{id}/songs")]
    public async Task<ActionResult<IEnumerable<Song>>> GetSongs(int id)
    {
        var playlist = await _db.Playlists.FindAsync(id);
        if (playlist is null) return NotFound();

        return await _db.PlaylistSongs
            .Where(ps => ps.PlaylistId == id)
            .Include(ps => ps.Song)
            .Select(ps => ps.Song)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Playlist>> Create(Playlist playlist)
    {
        _db.Playlists.Add(playlist);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = playlist.Id }, playlist);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Playlist playlist)
    {
        var existing = await _db.Playlists.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Name = playlist.Name;
        existing.Description = playlist.Description;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var playlist = await _db.Playlists.FindAsync(id);
        if (playlist is null) return NotFound();
        _db.Playlists.Remove(playlist);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{playlistId}/songs/{songId}")]
    public async Task<IActionResult> AddSong(int playlistId, int songId)
    {
        var playlist = await _db.Playlists.FindAsync(playlistId);
        if (playlist is null) return NotFound("Playlist not found");

        var song = await _db.Songs.FindAsync(songId);
        if (song is null) return NotFound("Song not found");

        var already = await _db.PlaylistSongs.FindAsync(playlistId, songId);
        if (already is not null) return Conflict("Song already in playlist");

        _db.PlaylistSongs.Add(new PlaylistSong { PlaylistId = playlistId, SongId = songId });
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{playlistId}/songs/{songId}")]
    public async Task<IActionResult> RemoveSong(int playlistId, int songId)
    {
        var entry = await _db.PlaylistSongs.FindAsync(playlistId, songId);
        if (entry is null) return NotFound();
        _db.PlaylistSongs.Remove(entry);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
