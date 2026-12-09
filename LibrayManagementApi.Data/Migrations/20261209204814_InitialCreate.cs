using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibrayManagementApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ANOMALY",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DETECTEDAT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RULENAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SEVERITY = table.Column<int>(type: "int", nullable: false),
                    DESCRIPTION = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    LOGCOUNT = table.Column<int>(type: "int", nullable: false),
                    FIRSTLOGDATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LASTLOGDATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ANOMALY", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "AUTHOR",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AGE = table.Column<int>(type: "int", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AUTHOR", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "BOOK",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NUMBEROFPAGES = table.Column<int>(type: "int", nullable: false),
                    PUBLISHERID = table.Column<int>(type: "int", nullable: false),
                    CATEGORYID = table.Column<int>(type: "int", nullable: false),
                    AUTHORID = table.Column<int>(type: "int", nullable: false),
                    DATEOFPUBLICATIONS = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BOOK", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CATEGORY",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CATEGORY", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "IMPORT_HISTORY",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FILENAME = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    FORMAT = table.Column<int>(type: "int", nullable: false),
                    TOTALLINES = table.Column<int>(type: "int", nullable: false),
                    IMPORTEDCOUNT = table.Column<int>(type: "int", nullable: false),
                    FAILEDCOUNT = table.Column<int>(type: "int", nullable: false),
                    IMPORTEDBY = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IMPORT_HISTORY", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PUBLISHER",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PUBLISHER", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "USERS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    USERNAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PASSWORD = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EMAIL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PHONE = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AGE = table.Column<int>(type: "int", nullable: false),
                    ROLE = table.Column<int>(type: "int", nullable: false),
                    CREATEDAT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USERS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "LOG_ENTRY",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LOGDATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LEVEL = table.Column<int>(type: "int", nullable: false),
                    SOURCE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EVENTTYPE = table.Column<int>(type: "int", nullable: false),
                    MESSAGE = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    USERNAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ORIGIN = table.Column<int>(type: "int", nullable: false),
                    HTTPMETHOD = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    REQUESTPATH = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    STATUSCODE = table.Column<int>(type: "int", nullable: true),
                    DURATIONMS = table.Column<int>(type: "int", nullable: true),
                    IMPORTID = table.Column<int>(type: "int", nullable: true),
                    CREATEDAT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LOG_ENTRY", x => x.ID);
                    table.ForeignKey(
                        name: "FK_LOG_ENTRY_IMPORT_HISTORY_IMPORTID",
                        column: x => x.IMPORTID,
                        principalTable: "IMPORT_HISTORY",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ANOMALY_LOG",
                columns: table => new
                {
                    ANOMALYID = table.Column<int>(type: "int", nullable: false),
                    LOGENTRYID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ANOMALY_LOG", x => new { x.ANOMALYID, x.LOGENTRYID });
                    table.ForeignKey(
                        name: "FK_ANOMALY_LOG_ANOMALY_ANOMALYID",
                        column: x => x.ANOMALYID,
                        principalTable: "ANOMALY",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ANOMALY_LOG_LOG_ENTRY_LOGENTRYID",
                        column: x => x.LOGENTRYID,
                        principalTable: "LOG_ENTRY",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ANOMALY_LOG_LOGENTRYID",
                table: "ANOMALY_LOG",
                column: "LOGENTRYID");

            migrationBuilder.CreateIndex(
                name: "IX_LOG_ENTRY_IMPORTID",
                table: "LOG_ENTRY",
                column: "IMPORTID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ANOMALY_LOG");

            migrationBuilder.DropTable(
                name: "AUTHOR");

            migrationBuilder.DropTable(
                name: "BOOK");

            migrationBuilder.DropTable(
                name: "CATEGORY");

            migrationBuilder.DropTable(
                name: "PUBLISHER");

            migrationBuilder.DropTable(
                name: "USERS");

            migrationBuilder.DropTable(
                name: "ANOMALY");

            migrationBuilder.DropTable(
                name: "LOG_ENTRY");

            migrationBuilder.DropTable(
                name: "IMPORT_HISTORY");
        }
    }
}
