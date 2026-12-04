namespace Gateway.Models;

public class Submission
{
    public int Id { get; set; }

    public string StudentName { get; set; }

    public string AssignmentId { get; set; }

    public DateTime SubmittedAt { get; set; }

    public string FileId { get; set; }

    public Submission(
        int id,
        string studentName,
        string assignmentId,
        string fileId)
    {
        Id = id;
        StudentName = studentName;
        AssignmentId = assignmentId;
        FileId = fileId;
        SubmittedAt = DateTime.Now;
    }
}
