namespace FYP1.ViewModels
{
  public class StudentProfileViewModel
  {
    public int StudentId { get; set; }
    public string StudentName { get; set; }
    public string StudentIcNo { get; set; }
    public string StudentEmail { get; set; }
    public string StudentTelNo { get; set; }
    public string? StudentMatricsNo { get; set; }
    public int? StudentCurrentYear { get; set; }
    public int? StudentCurrentSemester { get; set; }
    public string? NewPassword { get; set; } // New password (if any)
  }
}

