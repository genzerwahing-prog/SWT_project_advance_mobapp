using Supabase;

namespace Services;

public class SupabaseClientProvider
{
    
    private static SupabaseClientProvider? instance ;
    private readonly string? _key;
    private readonly string? _url;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private Task<Client>? _initializationTask;

    public Client client;
    public static SupabaseClientProvider Instance
    {
        get
        {
             if (instance == null)
        {
            instance = new SupabaseClientProvider();
            instance.client = instance.GetClientAsync().Result;
        }
             return instance;
        }
       
    }
    public SupabaseClientProvider()
    {
        _url = Environment.GetEnvironmentVariable("SUPABASE_URL");
        _key = Environment.GetEnvironmentVariable("SUPABASE_KEY");

        client = Instance.GetClientAsync().Result;

    }

    public async Task<Client> GetClientAsync()
    {
        await _lock.WaitAsync();

        try
        {
            _initializationTask ??= InitializeAsync();

            return await _initializationTask;
        }
        catch
        {
            _initializationTask = null;
            throw;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<Client> InitializeAsync()
    {
        var options = new SupabaseOptions
        {
            AutoRefreshToken = true
        };

        var client = new Client(_url, _key, options);

        await client.InitializeAsync();

        return client;
    }
}