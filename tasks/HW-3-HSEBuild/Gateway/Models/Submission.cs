namespace Gateway.Models;
public class Submission
{
    public Submission()
    {
        StudentName = string.Empty;
        AssignmentId = string.Empty;
        FileId = string.Empty;
    }

    public int Id { get; set; }
    public string StudentName { get; set; }
    public string AssignmentId { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.Now;
    public string FileId { get; set; }
    public Submission(string studentName, string assignmentId, string fileId)
    {
        StudentName = studentName;
        AssignmentId = assignmentId;
        FileId = fileId;
        SubmittedAt = DateTime.Now;
    }
}