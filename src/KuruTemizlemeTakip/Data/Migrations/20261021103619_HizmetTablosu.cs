using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KuruTemizlemeTakip.Data.Migrations
{
    /// <inheritdoc />
    public partial class HizmetTablosu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hizmetler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    NormalizeAd = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Birim = table.Column<int>(type: "INTEGER", nullable: false),
                    BirimFiyatKurus = table.Column<long>(type: "INTEGER", nullable: false),
                    AktifMi = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hizmetler", x => x.Id);
                    table.CheckConstraint("CK_Hizmetler_Birim", "Birim IN (1, 2)");
                    table.CheckConstraint("CK_Hizmetler_Fiyat", "BirimFiyatKurus > 0 AND BirimFiyatKurus <= 99999999");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hizmetler_NormalizeAd_Birim",
                table: "Hizmetler",
                columns: new[] { "NormalizeAd", "Birim" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hizmetler");
        }
    }
}
