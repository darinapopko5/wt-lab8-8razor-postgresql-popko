using Microsoft.EntityFrameworkCore;
using MusicLibrary.Domain;
namespace MusicLibrary.Persistence;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Album> Albums => Set<Album>();
    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<Playlist> Playlists => Set<Playlist>();
    public DbSet<PlaylistTrack> PlaylistTracks => Set<PlaylistTrack>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Artist>(e => { e.ToTable("Artists"); e.HasKey(x => x.Id); e.Property(x => x.Name).HasMaxLength(120).IsRequired(); e.Property(x => x.Country).HasMaxLength(80); e.Property(x => x.Biography).HasMaxLength(1000); });
        modelBuilder.Entity<Album>(e => { e.ToTable("Albums"); e.HasKey(x => x.Id); e.Property(x => x.Title).HasMaxLength(160).IsRequired(); e.Property(x => x.Genre).HasMaxLength(60); e.HasOne<Artist>().WithMany().HasForeignKey(x => x.ArtistId).OnDelete(DeleteBehavior.Restrict); e.HasIndex(x => x.ArtistId); });
        modelBuilder.Entity<Track>(e => { e.ToTable("Tracks"); e.HasKey(x => x.Id); e.Property(x => x.Title).HasMaxLength(160).IsRequired(); e.Property(x => x.Genre).HasMaxLength(60).IsRequired(); e.Property(x => x.BitrateKbps).HasDefaultValue(320); e.Property(x => x.Description).HasMaxLength(1200).HasDefaultValue(""); e.HasOne<Artist>().WithMany().HasForeignKey(x => x.ArtistId).OnDelete(DeleteBehavior.Restrict); e.HasOne<Album>().WithMany().HasForeignKey(x => x.AlbumId).OnDelete(DeleteBehavior.Restrict); e.HasIndex(x => x.ArtistId); e.HasIndex(x => x.AlbumId); e.HasIndex(x => x.Title); });
        modelBuilder.Entity<Playlist>(e => { e.ToTable("Playlists"); e.HasKey(x => x.Id); e.Property(x => x.Name).HasMaxLength(120).IsRequired(); e.Property(x => x.Description).HasMaxLength(500); });
        modelBuilder.Entity<PlaylistTrack>(e => { e.ToTable("PlaylistTracks"); e.HasKey(x => new { x.PlaylistId, x.TrackId }); e.HasOne<Playlist>().WithMany().HasForeignKey(x => x.PlaylistId).OnDelete(DeleteBehavior.Cascade); e.HasOne<Track>().WithMany().HasForeignKey(x => x.TrackId).OnDelete(DeleteBehavior.Cascade); });
    }
}
