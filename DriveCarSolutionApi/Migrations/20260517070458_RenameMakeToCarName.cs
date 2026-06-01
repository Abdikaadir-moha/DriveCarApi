using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DriveCarSolutionApi.Migrations
{
    /// <inheritdoc />
    public partial class RenameMakeToCarName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE `Vehicles` CHANGE `Make` `CarName` VARCHAR(255) NOT NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE `Vehicles` CHANGE `CarName` `Make` VARCHAR(255) NOT NULL;");
        }
    }
}
