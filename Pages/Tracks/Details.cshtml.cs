using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicLibrary.Domain;
using MusicLibrary.Persistence;
namespace WtLab8Music.Pages.Tracks;
public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;
    public DetailsModel(AppDbContext db)=>_db=db;
    public Track? Track { get; private set; }
    public string ArtistName { get; private set; } = "";
    public string AlbumTitle { get; private set; } = "";
    public async Task<IActionResult> OnGetAsync(int id)
    {
        Track=await _db.Tracks.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);
        if (Track is null) return NotFound();
        ArtistName=await _db.Artists.Where(x=>x.Id==Track.ArtistId).Select(x=>x.Name).FirstOrDefaultAsync() ?? "Неизвестно";
        AlbumTitle=await _db.Albums.Where(x=>x.Id==Track.AlbumId).Select(x=>x.Title).FirstOrDefaultAsync() ?? "Неизвестно";
        return Page();
    }
}
