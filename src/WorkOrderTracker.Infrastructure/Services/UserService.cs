using Microsoft.EntityFrameworkCore;
using WorkOrderTracker.Core.Entities;
using WorkOrderTracker.Core.Interfaces;
using WorkOrderTracker.Infrastructure.Data;

namespace WorkOrderTracker.Infrastructure.Services;

public class UserService(AppDbContext db, TimeProvider clock) : IUserService
{
    public Task<User?> FindByEmailAsync(string email, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<User> CreateAsync(
        string email, string displayName, string passwordHash, CancellationToken ct = default)
    {
        var user = new User
        {
            Email = email,
            DisplayName = displayName,
            PasswordHash = passwordHash,
            CreatedAtUtc = clock.GetUtcNow().UtcDateTime
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        return user;
    }
}
