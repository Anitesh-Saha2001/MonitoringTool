using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonitoringTool.Migrations
{
    /// <inheritdoc />
    public partial class PostStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SRemarks",
                table: "TErpTaskLogs",
                newName: "SPostStatus");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SPostStatus",
                table: "TErpTaskLogs",
                newName: "SRemarks");
        }
    }
}
