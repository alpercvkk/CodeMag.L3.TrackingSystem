using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeMag.L3.Data.Migrations
{
    public partial class FinalFixOnWorkOrderId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WorkerOrderId",
                table: "SerialNumbers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WorkerOrderId",
                table: "SerialNumbers",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
