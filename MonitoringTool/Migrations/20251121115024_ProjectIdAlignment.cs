using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonitoringTool.Migrations
{
    /// <inheritdoc />
    public partial class ProjectIdAlignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IProjectId",
                table: "TErpTaskAlignments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "TErpTaskAlignments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TErpTaskAlignments_ProjectId",
                table: "TErpTaskAlignments",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_TErpTaskAlignments_Projects_ProjectId",
                table: "TErpTaskAlignments",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "ProjectId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TErpTaskAlignments_Projects_ProjectId",
                table: "TErpTaskAlignments");

            migrationBuilder.DropIndex(
                name: "IX_TErpTaskAlignments_ProjectId",
                table: "TErpTaskAlignments");

            migrationBuilder.DropColumn(
                name: "IProjectId",
                table: "TErpTaskAlignments");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "TErpTaskAlignments");
        }
    }
}
