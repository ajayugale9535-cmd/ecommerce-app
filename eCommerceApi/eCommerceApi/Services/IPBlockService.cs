using eCommerceApi.Data;
using Microsoft.EntityFrameworkCore;

namespace eCommerceApi.Services;

/// <summary>
/// Tracks failed login attempts per IP.
/// Blocks the IP for 1 minute after 3 consecutive failures.
/// </summary>
public class IPBlockService
{
    private readonly AppDbContext _db;
    private const int MaxAttempts = 3;
    private const int BlockMinutes = 1;

    public IPBlockService(AppDbContext db) => _db = db;

    /// <summary>Returns true if the IP is currently blocked.</summary>
    public async Task<bool> IsBlockedAsync(string ip)
    {
        var block = await _db.BlockedIPs
            .FirstOrDefaultAsync(b => b.IPAddress == ip && b.UnblockAt > DateTime.UtcNow);
        return block != null;
    }

    /// <summary>Records a failed attempt; blocks IP if threshold is reached.</summary>
    public async Task RecordFailedAttemptAsync(string ip)
    {
        _db.LoginAttempts.Add(new Models.LoginAttempt
        {
            IPAddress = ip,
            IsSuccess = false
        });
        await _db.SaveChangesAsync();

        // Count recent failed attempts (within last 5 minutes window)
        var since = DateTime.UtcNow.AddMinutes(-5);
        var failCount = await _db.LoginAttempts
            .CountAsync(a => a.IPAddress == ip && !a.IsSuccess && a.AttemptTime >= since);

        if (failCount >= MaxAttempts)
        {
            _db.BlockedIPs.Add(new Models.BlockedIP
            {
                IPAddress = ip,
                UnblockAt = DateTime.UtcNow.AddMinutes(BlockMinutes)
            });
            await _db.SaveChangesAsync();
        }
    }

    /// <summary>Records a successful login attempt.</summary>
    public async Task RecordSuccessAsync(string ip)
    {
        _db.LoginAttempts.Add(new Models.LoginAttempt
        {
            IPAddress = ip,
            IsSuccess = true
        });
        await _db.SaveChangesAsync();
    }
}