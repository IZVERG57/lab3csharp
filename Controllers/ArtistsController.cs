using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicApi.Data;
using MusicApi.Models;

namespace MusicApi.Controllers;

[ApiController]
[Route("api/artists")]
public class ArtistsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ArtistsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Artist>>> GetAll()
    {
        return await _db.Artists.Include(a => a.Albums).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Artist>> GetById(int id)
    {
        var artist = await _db.Artists.Include(a => a.Albums).FirstOrDefaultAsync(a => a.Id == id);
        if (artist is null) return NotFound();
        return artist;
    }

    [HttpGet("{id}/albums")]
    public async Task<ActionResult<IEnumerable<Album>>> GetAlbums(int id)
    {
        var artist = await _db.Artists.FindAsync(id);
        if (artist is null) return NotFound();
        return await _db.Albums.Where(a => a.ArtistId == id).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Artist>> Create(Artist artist)
    {
        _db.Artists.Add(artist);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = artist.Id }, artist);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Artist artist)
    {
        var existing = await _db.Artists.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Name = artist.Name;
        existing.Genre = artist.Genre;
        existing.YearFounded = artist.YearFounded;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var artist = await _db.Artists.FindAsync(id);
        if (artist is null) return NotFound();
        _db.Artists.Remove(artist);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
