using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibrayManagementApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class ImportHashAndIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FILEHASH",
                table: "IMPORT_HISTORY",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LOG_ENTRY_LEVEL",
                table: "LOG_ENTRY",
                column: "LEVEL");

            migrationBuilder.CreateIndex(
                name: "IX_LOG_ENTRY_LOGDATE",
                table: "LOG_ENTRY",
                column: "LOGDATE");

            migrationBuilder.CreateIndex(
                name: "IX_LOG_ENTRY_SOURCE",
                table: "LOG_ENTRY",
                column: "SOURCE");

            migrationBuilder.CreateIndex(
                name: "IX_IMPORT_HISTORY_FILEHASH",
                table: "IMPORT_HISTORY",
                column: "FILEHASH");

            migrationBuilder.CreateIndex(
                name: "IX_ANOMALY_DETECTEDAT",
                table: "ANOMALY",
                column: "DETECTEDAT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LOG_ENTRY_LEVEL",
                table: "LOG_ENTRY");

            migrationBuilder.DropIndex(
                name: "IX_LOG_ENTRY_LOGDATE",
                table: "LOG_ENTRY");

            migrationBuilder.DropIndex(
                name: "IX_LOG_ENTRY_SOURCE",
                table: "LOG_ENTRY");

            migrationBuilder.DropIndex(
                name: "IX_IMPORT_HISTORY_FILEHASH",
                table: "IMPORT_HISTORY");

            migrationBuilder.DropIndex(
                name: "IX_ANOMALY_DETECTEDAT",
                table: "ANOMALY");

            migrationBuilder.DropColumn(
                name: "FILEHASH",
                table: "IMPORT_HISTORY");
        }
    }
}
