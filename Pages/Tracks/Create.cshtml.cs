using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MusicLibrary.Domain;
using MusicLibrary.Persistence;
namespace WtLab8Music.Pages.Tracks;
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db=db;
    [BindProperty] public Track Track { get; set; } = new();
    public List<SelectListItem> Artists { get; private set; } = new();
    public List<SelectListItem> Albums { get; private set; } = new();
    public async Task OnGetAsync() => await LoadOptionsAsync();
    public async Task<IActionResult> OnPostAsync()
    {
        if (!await _db.Artists.AnyAsync(x=>x.Id==Track.ArtistId)) ModelState.AddModelError("Track.ArtistId","Выберите существующего исполнителя.");
        if (!await _db.Albums.AnyAsync(x=>x.Id==Track.AlbumId)) ModelState.AddModelError("Track.AlbumId","Выберите существующий альбом.");
        if (!ModelState.IsValid) { await LoadOptionsAsync(); return Page(); }
        Track.Id=0; _db.Tracks.Add(Track); await _db.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
    private async Task LoadOptionsAsync()
    {
        Artists=await _db.Artists.AsNoTracking().OrderBy(x=>x.Name).Select(x=>new SelectListItem(x.Name,x.Id.ToString())).ToListAsync();
        Albums=await _db.Albums.AsNoTracking().OrderBy(x=>x.Title).Select(x=>new SelectListItem(x.Title,x.Id.ToString())).ToListAsync();
    }
}
