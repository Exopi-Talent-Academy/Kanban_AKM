using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kanban_AKM.Web.Migrations
{
    /// <inheritdoc />
    public partial class cascadingDeletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Columns_Boards_BoardEntityId",
                table: "Columns");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Columns_ColumnEntityId",
                table: "Tasks");

            migrationBuilder.AddForeignKey(
                name: "FK_Columns_Boards_BoardEntityId",
                table: "Columns",
                column: "BoardEntityId",
                principalTable: "Boards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Columns_ColumnEntityId",
                table: "Tasks",
                column: "ColumnEntityId",
                principalTable: "Columns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Columns_Boards_BoardEntityId",
                table: "Columns");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Columns_ColumnEntityId",
                table: "Tasks");

            migrationBuilder.AddForeignKey(
                name: "FK_Columns_Boards_BoardEntityId",
                table: "Columns",
                column: "BoardEntityId",
                principalTable: "Boards",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Columns_ColumnEntityId",
                table: "Tasks",
                column: "ColumnEntityId",
                principalTable: "Columns",
                principalColumn: "Id");
        }
    }
}
