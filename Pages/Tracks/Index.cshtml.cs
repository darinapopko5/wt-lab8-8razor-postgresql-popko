using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicLibrary.Domain;
using MusicLibrary.Persistence;
namespace WtLab8Music.Pages.Tracks;
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;
    public List<Track> Tracks { get; private set; } = new();
    public Dictionary<int,string> ArtistNames { get; private set; } = new();
    public Dictionary<int,string> AlbumTitles { get; private set; } = new();
    public string? Search { get; private set; }
    public async Task OnGetAsync(string? search)
    {
        Search=search;
        var query=_db.Tracks.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) query=query.Where(x => EF.Functions.ILike(x.Title, $"%{search}%"));
        Tracks=await query.OrderBy(x=>x.Title).ToListAsync();
        ArtistNames=await _db.Artists.AsNoTracking().ToDictionaryAsync(x=>x.Id,x=>x.Name);
        AlbumTitles=await _db.Albums.AsNoTracking().ToDictionaryAsync(x=>x.Id,x=>x.Title);
    }
}
