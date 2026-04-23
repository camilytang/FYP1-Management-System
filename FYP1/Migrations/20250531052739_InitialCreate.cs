using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FYP1.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AcadPrograms",
                columns: table => new
                {
                    AcadProgramId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AcadProgramCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcadProgramName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcadProgramIsEnabled = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcadPrograms", x => x.AcadProgramId);
                });

            migrationBuilder.CreateTable(
                name: "Domains",
                columns: table => new
                {
                    DomainId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DomainName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DomainIsEnabled = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Domains", x => x.DomainId);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentIcNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentTelNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentPassword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentMatricsNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentCurrentYear = table.Column<int>(type: "int", nullable: false),
                    StudentCurrentSemester = table.Column<int>(type: "int", nullable: false),
                    StudentCourse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentApproveStatus = table.Column<int>(type: "int", nullable: false),
                    StudentIsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentId);
                });

            migrationBuilder.CreateTable(
                name: "Staffs",
                columns: table => new
                {
                    StaffId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StaffIcNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StaffEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StaffTelNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StaffPassword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StaffNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StaffIsLecturer = table.Column<bool>(type: "bit", nullable: false),
                    LecturerIsCommittee = table.Column<bool>(type: "bit", nullable: false),
                    StaffApproveStatus = table.Column<int>(type: "int", nullable: false),
                    StaffIsActive = table.Column<bool>(type: "bit", nullable: false),
                    AcadProgramId = table.Column<int>(type: "int", nullable: true),
                    DomainId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staffs", x => x.StaffId);
                    table.ForeignKey(
                        name: "FK_Staffs_AcadPrograms_AcadProgramId",
                        column: x => x.AcadProgramId,
                        principalTable: "AcadPrograms",
                        principalColumn: "AcadProgramId");
                    table.ForeignKey(
                        name: "FK_Staffs_Domains_DomainId",
                        column: x => x.DomainId,
                        principalTable: "Domains",
                        principalColumn: "DomainId");
                });

            migrationBuilder.CreateTable(
                name: "ExamSlips",
                columns: table => new
                {
                    SlipId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SlipYear = table.Column<int>(type: "int", nullable: false),
                    SlipSemester = table.Column<int>(type: "int", nullable: false),
                    SlipPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamSlips", x => x.SlipId);
                    table.ForeignKey(
                        name: "FK_ExamSlips_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Agreements",
                columns: table => new
                {
                    AgtId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AgtStudSignDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AgtStudSignPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AgtSvSignDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AgtSvSignPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AgtIsSubmitted = table.Column<bool>(type: "bit", nullable: false),
                    AgtApproveStatus = table.Column<int>(type: "int", nullable: false),
                    AgtCommitteeComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SupervisorId = table.Column<int>(type: "int", nullable: false),
                    CommitteeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agreements", x => x.AgtId);
                    table.ForeignKey(
                        name: "FK_Agreements_Staffs_CommitteeId",
                        column: x => x.CommitteeId,
                        principalTable: "Staffs",
                        principalColumn: "StaffId");
                    table.ForeignKey(
                        name: "FK_Agreements_Staffs_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Staffs",
                        principalColumn: "StaffId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Agreements_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Proposals",
                columns: table => new
                {
                    ProposalId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProposalTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalIdea = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalProbBg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalObjectives = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalScopes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalSoftware = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalHardware = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalTechnology = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalNetwork = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalSecurity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalProjArea = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalSvComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SupervisorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proposals", x => x.ProposalId);
                    table.ForeignKey(
                        name: "FK_Proposals_Staffs_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Staffs",
                        principalColumn: "StaffId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Proposals_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SelectingSupervisors",
                columns: table => new
                {
                    SelectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SelectionDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SelectionApproveStatus = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SupervisorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SelectingSupervisors", x => x.SelectionId);
                    table.ForeignKey(
                        name: "FK_SelectingSupervisors_Staffs_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Staffs",
                        principalColumn: "StaffId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SelectingSupervisors_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssigningEvaluators",
                columns: table => new
                {
                    AssignmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignmentDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProposalId = table.Column<int>(type: "int", nullable: false),
                    EvaluatorId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssigningEvaluators", x => x.AssignmentId);
                    table.ForeignKey(
                        name: "FK_AssigningEvaluators_Proposals_ProposalId",
                        column: x => x.ProposalId,
                        principalTable: "Proposals",
                        principalColumn: "ProposalId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssigningEvaluators_Staffs_EvaluatorId",
                        column: x => x.EvaluatorId,
                        principalTable: "Staffs",
                        principalColumn: "StaffId");
                });

            migrationBuilder.CreateTable(
                name: "EvaluatingProposals",
                columns: table => new
                {
                    EvaluationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EvaluatorComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EvaluatorDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EvaluationApproveStatus = table.Column<int>(type: "int", nullable: false),
                    ProposalId = table.Column<int>(type: "int", nullable: false),
                    EvaluatorId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaluatingProposals", x => x.EvaluationId);
                    table.ForeignKey(
                        name: "FK_EvaluatingProposals_Proposals_ProposalId",
                        column: x => x.ProposalId,
                        principalTable: "Proposals",
                        principalColumn: "ProposalId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EvaluatingProposals_Staffs_EvaluatorId",
                        column: x => x.EvaluatorId,
                        principalTable: "Staffs",
                        principalColumn: "StaffId");
                });

            migrationBuilder.InsertData(
                table: "Staffs",
                columns: new[] { "StaffId", "AcadProgramId", "DomainId", "LecturerIsCommittee", "StaffApproveStatus", "StaffEmail", "StaffIcNo", "StaffIsActive", "StaffIsLecturer", "StaffName", "StaffNo", "StaffPassword", "StaffTelNo" },
                values: new object[] { 1, null, null, false, 1, "admin@utm.my", "010203040506", true, false, "Admin", "12345", "AQAAAAIAAYagAAAAEJoHegfMUUQG7WQIjCtNZo+RmOq5aSfx9PQbU0nPlI5c9O1vSHbOp7orQIMupkPq0A==", "0123456789" });

            migrationBuilder.CreateIndex(
                name: "IX_Agreements_CommitteeId",
                table: "Agreements",
                column: "CommitteeId");

            migrationBuilder.CreateIndex(
                name: "IX_Agreements_StudentId",
                table: "Agreements",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Agreements_SupervisorId",
                table: "Agreements",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_AssigningEvaluators_EvaluatorId",
                table: "AssigningEvaluators",
                column: "EvaluatorId");

            migrationBuilder.CreateIndex(
                name: "IX_AssigningEvaluators_ProposalId",
                table: "AssigningEvaluators",
                column: "ProposalId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluatingProposals_EvaluatorId",
                table: "EvaluatingProposals",
                column: "EvaluatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluatingProposals_ProposalId",
                table: "EvaluatingProposals",
                column: "ProposalId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamSlips_StudentId",
                table: "ExamSlips",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Proposals_StudentId",
                table: "Proposals",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Proposals_SupervisorId",
                table: "Proposals",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_SelectingSupervisors_StudentId",
                table: "SelectingSupervisors",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SelectingSupervisors_SupervisorId",
                table: "SelectingSupervisors",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_AcadProgramId",
                table: "Staffs",
                column: "AcadProgramId");

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_DomainId",
                table: "Staffs",
                column: "DomainId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Agreements");

            migrationBuilder.DropTable(
                name: "AssigningEvaluators");

            migrationBuilder.DropTable(
                name: "EvaluatingProposals");

            migrationBuilder.DropTable(
                name: "ExamSlips");

            migrationBuilder.DropTable(
                name: "SelectingSupervisors");

            migrationBuilder.DropTable(
                name: "Proposals");

            migrationBuilder.DropTable(
                name: "Staffs");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "AcadPrograms");

            migrationBuilder.DropTable(
                name: "Domains");
        }
    }
}
