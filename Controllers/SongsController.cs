using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicApi.Data;
using MusicApi.Models;

namespace MusicApi.Controllers;

[ApiController]
[Route("api/songs")]
public class SongsController : ControllerBase
{
    private readonly AppDbContext _db;

    public SongsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Song>>> GetAll()
    {
        return await _db.Songs.Include(s => s.Album).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Song>> GetById(int id)
    {
        var song = await _db.Songs.Include(s => s.Album).FirstOrDefaultAsync(s => s.Id == id);
        if (song is null) return NotFound();
        return song;
    }

    [HttpPost]
    public async Task<ActionResult<Song>> Create(Song song)
    {
        _db.Songs.Add(song);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = song.Id }, song);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Song song)
    {
        var existing = await _db.Songs.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Title = song.Title;
        existing.DurationSeconds = song.DurationSeconds;
        existing.AlbumId = song.AlbumId;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var song = await _db.Songs.FindAsync(id);
        if (song is null) return NotFound();
        _db.Songs.Remove(song);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
