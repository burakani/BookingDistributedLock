using DistributedLock.Services.Interfaces;
using RedLockNet;
using RedLockNet.SERedis;
using RedLockNet.SERedis.Configuration;
using StackExchange.Redis;

namespace DistributedLock.Services;

public class DistributedLockService : IDistributedLockService
{
    private readonly RedLockFactory _redLockFactory;
    
    public DistributedLockService(string connectionString)
    {
        var config = ConfigurationOptions.Parse(connectionString);
        config.AbortOnConnectFail = false;
        config.Ssl = true;
        
        var multiplexer = ConnectionMultiplexer.Connect(config);
        _redLockFactory = RedLockFactory.Create(new List<RedLockMultiplexer> { multiplexer });
    }
    
    /// <summary>
    /// Lock Async
    /// </summary>
    public async Task<IRedLock> LockAsync(string keyPrefix, string keyId, TimeSpan lockDuration)
    {
        string finalKey = $"lock:{keyPrefix}:{keyId}"; 

        var wait = TimeSpan.FromSeconds(5);
        var retry = TimeSpan.FromMilliseconds(200);

        return await _redLockFactory.CreateLockAsync(finalKey, lockDuration, wait, retry);
    }
}
