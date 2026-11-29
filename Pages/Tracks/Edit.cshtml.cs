using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MusicLibrary.Domain;
using MusicLibrary.Persistence;
namespace WtLab8Music.Pages.Tracks;
public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db)=>_db=db;
    [BindProperty] public Track Track { get; set; } = new();
    public List<SelectListItem> Artists { get; private set; } = new();
    public List<SelectListItem> Albums { get; private set; } = new();
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var track=await _db.Tracks.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);
        if(track is null) return NotFound(); Track=track; await LoadOptionsAsync(); return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!await _db.Artists.AnyAsync(x => x.Id == Track.ArtistId)) ModelState.AddModelError("Track.ArtistId", "Выберите существующего исполнителя.");
        if (!await _db.Albums.AnyAsync(x => x.Id == Track.AlbumId)) ModelState.AddModelError("Track.AlbumId", "Выберите существующий альбом.");
        if (!ModelState.IsValid) { await LoadOptionsAsync(); return Page(); }
        var existing=await _db.Tracks.FindAsync(Track.Id); if(existing is null) return NotFound();
        existing.Title=Track.Title; existing.DurationSeconds=Track.DurationSeconds; existing.Genre=Track.Genre; existing.ReleaseYear=Track.ReleaseYear; existing.ArtistId=Track.ArtistId; existing.AlbumId=Track.AlbumId; existing.IsExplicit=Track.IsExplicit; existing.BitrateKbps=Track.BitrateKbps; existing.Description=Track.Description;
        await _db.SaveChangesAsync(); return RedirectToPage("./Details",new{id=Track.Id});
    }
    private async Task LoadOptionsAsync(){Artists=await _db.Artists.AsNoTracking().OrderBy(x=>x.Name).Select(x=>new SelectListItem(x.Name,x.Id.ToString())).ToListAsync();Albums=await _db.Albums.AsNoTracking().OrderBy(x=>x.Title).Select(x=>new SelectListItem(x.Title,x.Id.ToString())).ToListAsync();}
}
