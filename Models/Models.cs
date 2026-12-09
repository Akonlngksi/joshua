namespace Cyberwise.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}

public class ModuleProgress
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ModuleId { get; set; }
    public bool IsCompleted { get; set; }
}

public class AssessmentResult
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string AssessmentType { get; set; } = "";
    public int Score { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
}
