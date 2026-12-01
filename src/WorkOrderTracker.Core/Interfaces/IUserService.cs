using WorkOrderTracker.Core.Entities;

namespace WorkOrderTracker.Core.Interfaces;

public interface IUserService
{
    Task<User?> FindByEmailAsync(string email, CancellationToken ct = default);
    Task<User> CreateAsync(string email, string displayName, string passwordHash, CancellationToken ct = default);
}
