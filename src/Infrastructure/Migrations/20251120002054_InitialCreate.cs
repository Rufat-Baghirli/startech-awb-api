using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "clientapps",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    clientid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    clientsecrethash = table.Column<string>(type: "text", nullable: false),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientapps", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "manifests",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    manifestnumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    flightnumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    departureairport = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    arrivalairport = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    departuredate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    totalweight = table.Column<decimal>(type: "numeric", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdbyclientid = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_manifests", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "packages",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    weight = table.Column<decimal>(type: "numeric", nullable: false),
                    length = table.Column<decimal>(type: "numeric", nullable: false),
                    width = table.Column<decimal>(type: "numeric", nullable: false),
                    height = table.Column<decimal>(type: "numeric", nullable: false),
                    sendername = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    receivername = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    receiveraddress = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    trackingnumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    createdbyclientid = table.Column<Guid>(type: "uuid", nullable: false),
                    manifestid = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_packages", x => x.id);
                    table.ForeignKey(
                        name: "FK_packages_manifests_manifestid",
                        column: x => x.manifestid,
                        principalTable: "manifests",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_clientapps_clientid",
                table: "clientapps",
                column: "clientid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_packages_manifestid",
                table: "packages",
                column: "manifestid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "clientapps");

            migrationBuilder.DropTable(
                name: "packages");

            migrationBuilder.DropTable(
                name: "manifests");
        }
    }
}
