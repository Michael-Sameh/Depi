using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_musicana_withRelations.Migrations
{
    /// <inheritdoc />
    public partial class initfixdelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "instrument",
                columns: table => new
                {
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_instrument", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "musicians",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Street = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_musicians", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "album",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "GetDate()"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MusicianId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_album", x => x.Id);
                    table.ForeignKey(
                        name: "FK_album_musicians_MusicianId",
                        column: x => x.MusicianId,
                        principalTable: "musicians",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "instrumentmusician",
                columns: table => new
                {
                    InstrumentsName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MusiciansId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_instrumentmusician", x => new { x.InstrumentsName, x.MusiciansId });
                    table.ForeignKey(
                        name: "FK_instrumentmusician_instrument_InstrumentsName",
                        column: x => x.InstrumentsName,
                        principalTable: "instrument",
                        principalColumn: "Name",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_instrumentmusician_musicians_MusiciansId",
                        column: x => x.MusiciansId,
                        principalTable: "musicians",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "song",
                columns: table => new
                {
                    Title = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AlbumId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_song", x => x.Title);
                    table.ForeignKey(
                        name: "FK_song_album_AlbumId",
                        column: x => x.AlbumId,
                        principalTable: "album",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MusicianSongs",
                columns: table => new
                {
                    MusicianId = table.Column<int>(type: "int", nullable: false),
                    SongTitle = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusicianSongs", x => new { x.MusicianId, x.SongTitle });
                    table.ForeignKey(
                        name: "FK_MusicianSongs_musicians_MusicianId",
                        column: x => x.MusicianId,
                        principalTable: "musicians",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MusicianSongs_song_SongTitle",
                        column: x => x.SongTitle,
                        principalTable: "song",
                        principalColumn: "Title");
                });

            migrationBuilder.CreateIndex(
                name: "IX_album_MusicianId",
                table: "album",
                column: "MusicianId");

            migrationBuilder.CreateIndex(
                name: "IX_instrumentmusician_MusiciansId",
                table: "instrumentmusician",
                column: "MusiciansId");

            migrationBuilder.CreateIndex(
                name: "IX_MusicianSongs_SongTitle",
                table: "MusicianSongs",
                column: "SongTitle");

            migrationBuilder.CreateIndex(
                name: "IX_song_AlbumId",
                table: "song",
                column: "AlbumId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "instrumentmusician");

            migrationBuilder.DropTable(
                name: "MusicianSongs");

            migrationBuilder.DropTable(
                name: "instrument");

            migrationBuilder.DropTable(
                name: "song");

            migrationBuilder.DropTable(
                name: "album");

            migrationBuilder.DropTable(
                name: "musicians");
        }
    }
}
