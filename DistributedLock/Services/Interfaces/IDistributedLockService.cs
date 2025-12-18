namespace DistributedLock.Services.Interfaces;
using RedLockNet;

public interface IDistributedLockService
{
    Task<IRedLock> LockAsync(string keyPrefix, string keyId, TimeSpan lockDuration);
}