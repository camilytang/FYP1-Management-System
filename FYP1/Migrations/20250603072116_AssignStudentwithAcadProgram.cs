using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYP1.Migrations
{
    /// <inheritdoc />
    public partial class AssignStudentwithAcadProgram : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudentCourse",
                table: "Students");

            migrationBuilder.AddColumn<int>(
                name: "AcadProgramId",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_AcadProgramId",
                table: "Students",
                column: "AcadProgramId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_AcadPrograms_AcadProgramId",
                table: "Students",
                column: "AcadProgramId",
                principalTable: "AcadPrograms",
                principalColumn: "AcadProgramId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_AcadPrograms_AcadProgramId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_AcadProgramId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "AcadProgramId",
                table: "Students");

            migrationBuilder.AddColumn<string>(
                name: "StudentCourse",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
