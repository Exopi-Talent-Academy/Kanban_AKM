using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kanban_AKM.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixBoardOwnerForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Boards_Users_UserEntityId",
                table: "Boards");

            migrationBuilder.DropIndex(
                name: "IX_Boards_UserEntityId",
                table: "Boards");

            migrationBuilder.DropColumn(
                name: "UserEntityId",
                table: "Boards");

            migrationBuilder.AddForeignKey(
                name: "FK_Boards_Users_OwnerId",
                table: "Boards",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Boards_Users_OwnerId",
                table: "Boards");

            migrationBuilder.AddColumn<long>(
                name: "UserEntityId",
                table: "Boards",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Boards_UserEntityId",
                table: "Boards",
                column: "UserEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Boards_Users_UserEntityId",
                table: "Boards",
                column: "UserEntityId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
