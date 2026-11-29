using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicLibrary.Domain;
using MusicLibrary.Persistence;
namespace WtLab8Music.Pages.Playlists;
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db)=>_db=db;
    public List<Playlist> Items { get; private set; } = new();
    public async Task OnGetAsync()=>Items=await _db.Playlists.AsNoTracking().OrderBy(x=>x.Id).ToListAsync();
}
