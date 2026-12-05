using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MyTaskAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Template",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    title = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    deadlineDays = table.Column<int>(type: "integer", nullable: true),
                    plannedTime = table.Column<int>(type: "integer", nullable: false),
                    isArchive = table.Column<bool>(type: "boolean", nullable: true),
                    statusId = table.Column<int>(type: "integer", nullable: false),
                    executorId = table.Column<int>(type: "integer", nullable: true),
                    taskTypesId = table.Column<int>(type: "integer", nullable: true),
                    isFixed = table.Column<bool>(type: "boolean", nullable: true),
                    autorId = table.Column<string>(type: "text", nullable: true),
                    modifiedId = table.Column<string>(type: "text", nullable: true),
                    createAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updateAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Template", x => x.id);
                    table.ForeignKey(
                        name: "FK_Template_AspNetUsers_autorId",
                        column: x => x.autorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Template_AspNetUsers_modifiedId",
                        column: x => x.modifiedId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Template_Executors_executorId",
                        column: x => x.executorId,
                        principalTable: "Executors",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_Template_TaskStatuses_statusId",
                        column: x => x.statusId,
                        principalTable: "TaskStatuses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Template_TypeTasks_taskTypesId",
                        column: x => x.taskTypesId,
                        principalTable: "TypeTasks",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Template_autorId",
                table: "Template",
                column: "autorId");

            migrationBuilder.CreateIndex(
                name: "IX_Template_executorId",
                table: "Template",
                column: "executorId");

            migrationBuilder.CreateIndex(
                name: "IX_Template_modifiedId",
                table: "Template",
                column: "modifiedId");

            migrationBuilder.CreateIndex(
                name: "IX_Template_statusId",
                table: "Template",
                column: "statusId");

            migrationBuilder.CreateIndex(
                name: "IX_Template_taskTypesId",
                table: "Template",
                column: "taskTypesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Template");
        }
    }
}
