namespace PersonalVault.Api.Data;

public sealed class DatabaseStartup(IServiceProvider services, ILogger<DatabaseStartup> logger) : BackgroundService
{
    private volatile bool ready;
    public bool IsReady => ready;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Defer even MongoClient construction (SRV resolution can block startup).
        await Task.Yield();
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var db = services.GetRequiredService<ApplicationDbContext>();
                await db.EnsureIndexesAsync(stoppingToken);
                ready = true;
                logger.LogInformation("Vault database indexes ready");
                return;
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError("Vault database initialization failed ({ErrorType}). Retrying in 5 seconds.", ex.GetType().Name);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
