using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace quizplay3.Migrations
{
    /// <inheritdoc />
    public partial class AddDebuggingCodeColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodeWithErrors",
                table: "DebuggingChallenges");

            migrationBuilder.RenameColumn(
                name: "Hint",
                table: "DebuggingChallenges",
                newName: "CorrectedCode");

            migrationBuilder.RenameColumn(
                name: "CorrectedCode",
                table: "DebuggingChallenges",
                newName: "CodeWithErrors");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CorrectedCode",
                table: "DebuggingChallenges",
                newName: "Hint");

            migrationBuilder.RenameColumn(
                name: "CodeWithErrors",
                table: "DebuggingChallenges",
                newName: "CorrectedCode");

            migrationBuilder.AddColumn<string>(
                name: "CodeWithErrors",
                table: "DebuggingChallenges",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
