using Microsoft.EntityFrameworkCore;
using MusicLibrary.Domain;
namespace MusicLibrary.Persistence;
public static class MusicDataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Artists.AnyAsync()) return;
        var artists = new List<Artist>
        {
            new() { Name = "Aurora Lane", Country = "Беларусь", Biography = "Независимый поп-исполнитель." },
            new() { Name = "Neon Harbor", Country = "Польша", Biography = "Электронный музыкальный проект." },
            new() { Name = "North Echo", Country = "Литва", Biography = "Инди-рок группа." }
        };
        db.Artists.AddRange(artists);
        await db.SaveChangesAsync();
        var albums = new List<Album>
        {
            new() { Title = "Тихий город", ReleaseYear = 2023, Genre = "Pop", ArtistId = artists[0].Id },
            new() { Title = "Afterglow", ReleaseYear = 2024, Genre = "Electronic", ArtistId = artists[1].Id },
            new() { Title = "Северный ветер", ReleaseYear = 2022, Genre = "Indie Rock", ArtistId = artists[2].Id }
        };
        db.Albums.AddRange(albums);
        await db.SaveChangesAsync();
        var tracks = new List<Track>
        {
            new() { Title = "Огни на воде", DurationSeconds = 214, Genre = "Pop", ReleaseYear = 2023, ArtistId = artists[0].Id, AlbumId = albums[0].Id, BitrateKbps = 320 },
            new() { Title = "Ночной маршрут", DurationSeconds = 198, Genre = "Pop", ReleaseYear = 2023, ArtistId = artists[0].Id, AlbumId = albums[0].Id, BitrateKbps = 320 },
            new() { Title = "Blue Signal", DurationSeconds = 245, Genre = "Electronic", ReleaseYear = 2024, ArtistId = artists[1].Id, AlbumId = albums[1].Id, BitrateKbps = 256 },
            new() { Title = "Midnight Circuit", DurationSeconds = 231, Genre = "Electronic", ReleaseYear = 2024, ArtistId = artists[1].Id, AlbumId = albums[1].Id, BitrateKbps = 320 },
            new() { Title = "Снег в июле", DurationSeconds = 267, Genre = "Indie Rock", ReleaseYear = 2022, ArtistId = artists[2].Id, AlbumId = albums[2].Id, BitrateKbps = 320 }
        };
        db.Tracks.AddRange(tracks);
        db.Playlists.AddRange(new Playlist { Name = "Вечерний плейлист", Description = "Спокойная музыка для вечера." }, new Playlist { Name = "Электронная энергия", Description = "Ритмы для концентрации и движения." });
        await db.SaveChangesAsync();
        var playlists = await db.Playlists.OrderBy(x => x.Id).ToListAsync();
        db.PlaylistTracks.AddRange(
            new PlaylistTrack { PlaylistId = playlists[0].Id, TrackId = tracks[0].Id, Position = 1 },
            new PlaylistTrack { PlaylistId = playlists[0].Id, TrackId = tracks[4].Id, Position = 2 },
            new PlaylistTrack { PlaylistId = playlists[1].Id, TrackId = tracks[2].Id, Position = 1 },
            new PlaylistTrack { PlaylistId = playlists[1].Id, TrackId = tracks[3].Id, Position = 2 });
        await db.SaveChangesAsync();
    }
}
