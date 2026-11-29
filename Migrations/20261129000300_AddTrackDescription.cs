using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using MusicLibrary.Persistence;
namespace MusicLibrary.Persistence.Migrations;
[DbContext(typeof(AppDbContext))]
    [Migration("20261129000300_AddTrackDescription")]
    public partial class AddTrackDescription : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.AddColumn<string>(name: "Description", table: "Tracks", type: "character varying(1200)", maxLength: 1200, nullable: false, defaultValue: "");
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropColumn(name: "Description", table: "Tracks");
}
