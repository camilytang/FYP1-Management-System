using Microsoft.EntityFrameworkCore;
using FYP1.Models;
using Microsoft.AspNetCore.Identity;
using FYP1.Models.Enums;

namespace FYP1.Data
{
  public class FYP1DbContext : DbContext
  {
    public FYP1DbContext(DbContextOptions<FYP1DbContext> options) : base(options) { }

    public DbSet<Student> Students { get; set; }
    public DbSet<ExamSlip> ExamSlips { get; set; }
    public DbSet<Staff> Staffs { get; set; }
    public DbSet<AcadProgram> AcadPrograms { get; set; }
    public DbSet<Domain> Domains { get; set; }
    public DbSet<SelectingSupervisor> SelectingSupervisors { get; set; }
    public DbSet<Agreement> Agreements { get; set; }
    public DbSet<Proposal> Proposals { get; set; }
    public DbSet<AssigningEvaluator> AssigningEvaluators { get; set; }
    public DbSet<EvaluatingProposal> EvaluatingProposals { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      var staff = new Staff
      {
        StaffId = 1,
        StaffName = "Admin",
        StaffIcNo = "010203040506",
        StaffEmail = "admin@utm.my",
        StaffTelNo = "0123456789",
        StaffPassword = "AQAAAAIAAYagAAAAEJoHegfMUUQG7WQIjCtNZo+RmOq5aSfx9PQbU0nPlI5c9O1vSHbOp7orQIMupkPq0A==",
        StaffNo = "12345",
        StaffIsLecturer = false,
        StaffApproveStatus = ApprovalStatus.Approved,
        StaffIsActive = true,
      };

      modelBuilder.Entity<Staff>().HasData(staff);

      base.OnModelCreating(modelBuilder);
    }
  }
}
