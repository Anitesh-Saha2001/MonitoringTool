using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonitoringTool.Migrations
{
    /// <inheritdoc />
    public partial class LogPreStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SPreStatus",
                table: "TErpTaskLogs",
                type: "nvarchar(555)",
                maxLength: 555,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SPreStatus",
                table: "TErpTaskLogs");
        }
    }
}
