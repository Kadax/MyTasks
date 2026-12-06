using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyTaskAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddTemplateNavigationToMyTask : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "taskTemplateId",
                table: "Tasks",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_taskTemplateId",
                table: "Tasks",
                column: "taskTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Template_taskTemplateId",
                table: "Tasks",
                column: "taskTemplateId",
                principalTable: "Template",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Template_taskTemplateId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_taskTemplateId",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "taskTemplateId",
                table: "Tasks");
        }
    }
}
