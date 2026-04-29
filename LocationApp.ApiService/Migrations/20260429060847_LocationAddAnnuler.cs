using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocationApp.ApiService.Migrations
{
    /// <inheritdoc />
    public partial class LocationAddAnnuler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "loc_annuler",
                table: "t_j_location_loc",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "loc_annuler",
                table: "t_j_location_loc");
        }
    }
}
