using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYP1.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProposalModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProposalType",
                table: "Proposals");

            migrationBuilder.AddColumn<int>(
                name: "DomainId",
                table: "Proposals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Proposals_DomainId",
                table: "Proposals",
                column: "DomainId");

            migrationBuilder.AddForeignKey(
                name: "FK_Proposals_Domains_DomainId",
                table: "Proposals",
                column: "DomainId",
                principalTable: "Domains",
                principalColumn: "DomainId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Proposals_Domains_DomainId",
                table: "Proposals");

            migrationBuilder.DropIndex(
                name: "IX_Proposals_DomainId",
                table: "Proposals");

            migrationBuilder.DropColumn(
                name: "DomainId",
                table: "Proposals");

            migrationBuilder.AddColumn<string>(
                name: "ProposalType",
                table: "Proposals",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
