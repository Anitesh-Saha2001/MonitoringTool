using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonitoringTool.Migrations
{
    public partial class TaskAlignmentExecutionDateTime : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add FrequencyType (new column)
            migrationBuilder.AddColumn<int>(
                name: "FrequencyType",
                table: "TErpTaskAlignments",
                type: "int",
                nullable: true);

            // Add ExecutionTime (new column)
            migrationBuilder.AddColumn<TimeSpan>(
                name: "ExecutionTime",
                table: "TErpTaskAlignments",
                type: "time",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FrequencyType",
                table: "TErpTaskAlignments");

            migrationBuilder.DropColumn(
                name: "ExecutionTime",
                table: "TErpTaskAlignments");
        }
    }
}
