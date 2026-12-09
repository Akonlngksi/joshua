using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Cyberwise.Data;
using Cyberwise.Models;

namespace Cyberwise.Services;

public class CyberwiseService
{
    private readonly CyberwiseDbContext db;
    public int? CurrentUserId { get; private set; }
    public CyberwiseService(CyberwiseDbContext db) => this.db = db;

    public static string Hash(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes);
    }

    public async Task<string?> Register(string name, string email, string password)
    {
        if (await db.Users.AnyAsync(x => x.Email == email.Trim().ToLower())) return "An account with this email already exists.";
        var user = new User { Name = name.Trim(), Email = email.Trim().ToLower(), PasswordHash = Hash(password) };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        CurrentUserId = user.Id;
        return null;
    }

    public async Task<string?> Login(string email, string password)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == email.Trim().ToLower());
        if (user is null || user.PasswordHash != Hash(password)) return "Invalid email or password.";
        CurrentUserId = user.Id;
        return null;
    }

    public void Logout() => CurrentUserId = null;

    public async Task<User?> GetCurrentUser() => CurrentUserId is null ? null : await db.Users.FindAsync(CurrentUserId.Value);

    private async Task<int> EnsureUser()
    {
        if (CurrentUserId is not null) return CurrentUserId.Value;
        var user = await db.Users.FirstOrDefaultAsync();
        if (user is null)
        {
            user = new User { Name = "Cyber Learner", Email = "learner@cyberwise.local", PasswordHash = Hash("password") };
            db.Users.Add(user); await db.SaveChangesAsync();
        }
        CurrentUserId = user.Id;
        return user.Id;
    }

    public async Task SetModuleStatus(int moduleId, bool completed)
    {
        var uid = await EnsureUser();
        var progress = await db.ModuleProgress.FirstOrDefaultAsync(x => x.UserId == uid && x.ModuleId == moduleId);
        if (progress is null) { progress = new ModuleProgress { UserId = uid, ModuleId = moduleId }; db.ModuleProgress.Add(progress); }
        progress.IsCompleted = completed;
        await db.SaveChangesAsync();
    }

    public async Task<bool[]> GetModules()
    {
        var uid = await EnsureUser();
        var completed = await db.ModuleProgress.Where(x => x.UserId == uid && x.IsCompleted).Select(x => x.ModuleId).ToListAsync();
        return Enumerable.Range(1, 5).Select(x => completed.Contains(x)).ToArray();
    }

    public async Task SaveAssessment(string type, int score)
    {
        var uid = await EnsureUser();
        db.AssessmentResults.Add(new AssessmentResult { UserId = uid, AssessmentType = type, Score = score });
        await db.SaveChangesAsync();
    }

    public async Task<AssessmentResult?> GetLatestAssessment(string type)
    {
        var uid = await EnsureUser();
        return await db.AssessmentResults.Where(x => x.UserId == uid && x.AssessmentType == type).OrderByDescending(x => x.CompletedAt).FirstOrDefaultAsync();
    }
}
