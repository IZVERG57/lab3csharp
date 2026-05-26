using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicApi.Data;
using MusicApi.Models;

namespace MusicApi.Controllers;

[ApiController]
[Route("api/albums")]
public class AlbumsController : ControllerBase
{
    private readonly AppDbContext _db;

    public AlbumsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Album>>> GetAll()
    {
        return await _db.Albums.Include(a => a.Artist).Include(a => a.Songs).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Album>> GetById(int id)
    {
        var album = await _db.Albums.Include(a => a.Artist).Include(a => a.Songs).FirstOrDefaultAsync(a => a.Id == id);
        if (album is null) return NotFound();
        return album;
    }

    [HttpGet("{id}/songs")]
    public async Task<ActionResult<IEnumerable<Song>>> GetSongs(int id)
    {
        var album = await _db.Albums.FindAsync(id);
        if (album is null) return NotFound();
        return await _db.Songs.Where(s => s.AlbumId == id).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Album>> Create(Album album)
    {
        _db.Albums.Add(album);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = album.Id }, album);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Album album)
    {
        var existing = await _db.Albums.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Title = album.Title;
        existing.ReleaseYear = album.ReleaseYear;
        existing.ArtistId = album.ArtistId;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var album = await _db.Albums.FindAsync(id);
        if (album is null) return NotFound();
        _db.Albums.Remove(album);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
