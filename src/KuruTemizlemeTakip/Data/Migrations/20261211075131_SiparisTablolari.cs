using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KuruTemizlemeTakip.Data.Migrations
{
    /// <inheritdoc />
    public partial class SiparisTablolari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Siparisler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MusteriId = table.Column<int>(type: "INTEGER", nullable: false),
                    AlinmaTarihi = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    TeslimTarihi = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Not = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Siparisler", x => x.Id);
                    table.CheckConstraint("CK_Siparisler_Durum", "Durum BETWEEN 1 AND 4");
                    table.ForeignKey(
                        name: "FK_Siparisler_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SiparisKalemleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SiparisId = table.Column<int>(type: "INTEGER", nullable: false),
                    HizmetId = table.Column<int>(type: "INTEGER", nullable: false),
                    HizmetAdi = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Birim = table.Column<int>(type: "INTEGER", nullable: false),
                    BirimFiyatKurus = table.Column<long>(type: "INTEGER", nullable: false),
                    MiktarBinde = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiparisKalemleri", x => x.Id);
                    table.CheckConstraint("CK_SiparisKalemleri_Birim", "Birim = 2 OR (Birim = 1 AND MiktarBinde % 1000 = 0)");
                    table.CheckConstraint("CK_SiparisKalemleri_Fiyat", "BirimFiyatKurus BETWEEN 1 AND 99999999");
                    table.CheckConstraint("CK_SiparisKalemleri_Miktar", "MiktarBinde BETWEEN 1 AND 9999000");
                    table.ForeignKey(
                        name: "FK_SiparisKalemleri_Hizmetler_HizmetId",
                        column: x => x.HizmetId,
                        principalTable: "Hizmetler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SiparisKalemleri_Siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "Siparisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SiparisKalemleri_HizmetId",
                table: "SiparisKalemleri",
                column: "HizmetId");

            migrationBuilder.CreateIndex(
                name: "IX_SiparisKalemleri_SiparisId",
                table: "SiparisKalemleri",
                column: "SiparisId");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_MusteriId",
                table: "Siparisler",
                column: "MusteriId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiparisKalemleri");

            migrationBuilder.DropTable(
                name: "Siparisler");
        }
    }
}
