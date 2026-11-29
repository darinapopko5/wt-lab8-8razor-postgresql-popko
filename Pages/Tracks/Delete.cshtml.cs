using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicLibrary.Domain;
using MusicLibrary.Persistence;
namespace WtLab8Music.Pages.Tracks;
public class DeleteModel : PageModel
{
    private readonly AppDbContext _db;
    public DeleteModel(AppDbContext db)=>_db=db;
    public Track? Track { get; private set; }
    public async Task<IActionResult> OnGetAsync(int id){Track=await _db.Tracks.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);return Track is null?NotFound():Page();}
    public async Task<IActionResult> OnPostAsync(int id){var track=await _db.Tracks.FindAsync(id);if(track is null)return NotFound();_db.Tracks.Remove(track);await _db.SaveChangesAsync();return RedirectToPage("./Index");}
}
