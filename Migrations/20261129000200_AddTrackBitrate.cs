using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using MusicLibrary.Persistence;
namespace MusicLibrary.Persistence.Migrations;
[DbContext(typeof(AppDbContext))]
    [Migration("20261129000200_AddTrackBitrate")]
    public partial class AddTrackBitrate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.AddColumn<int>(name: "BitrateKbps", table: "Tracks", type: "integer", nullable: false, defaultValue: 320);
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropColumn(name: "BitrateKbps", table: "Tracks");
}
