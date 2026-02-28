using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonitoringTool.Migrations
{
    /// <inheritdoc />
    public partial class TaskAlignmentExtraConfigJson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExtraConfigJson",
                table: "TErpTaskAlignments",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExtraConfigJson",
                table: "TErpTaskAlignments");
        }
    }
}
