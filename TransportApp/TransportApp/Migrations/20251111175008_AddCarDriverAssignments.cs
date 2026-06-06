using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransportApp.Migrations
{
    /// <inheritdoc />
    public partial class AddCarDriverAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CarDriverAssignments",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    carid = table.Column<int>(type: "integer", nullable: false),
                    driverid = table.Column<int>(type: "integer", nullable: false),
                    route = table.Column<string>(type: "text", nullable: true),
                    schedule = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarDriverAssignments", x => x.id);
                    table.ForeignKey(
                        name: "FK_CarDriverAssignments_cars_carid",
                        column: x => x.carid,
                        principalTable: "cars",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CarDriverAssignments_drivers_driverid",
                        column: x => x.driverid,
                        principalTable: "drivers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarDriverAssignments_carid",
                table: "CarDriverAssignments",
                column: "carid",
                unique: true);
        }
    }
}
