using System.Net.Sockets;

namespace WebApplication2.Infrastructure;

// Detects whether the Vite dev server is actually listening, so Development
// can fall back to the built assets in wwwroot/react-dist when it isn't
// running (e.g. launching from Visual Studio without `npm run dev`).
// The result is cached briefly so this doesn't hit the network on every request.
public static class ViteDevServerStatus
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(2);
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static DateTime _lastCheckUtc = DateTime.MinValue;
    private static bool _lastResult;

    public static async Task<bool> IsRunningAsync(string host, int port)
    {
        if (DateTime.UtcNow - _lastCheckUtc < CacheDuration)
            return _lastResult;

        await Gate.WaitAsync();
        try
        {
            if (DateTime.UtcNow - _lastCheckUtc < CacheDuration)
                return _lastResult;

            _lastResult = await TryConnectAsync(host, port);
            _lastCheckUtc = DateTime.UtcNow;
            return _lastResult;
        }
        finally
        {
            Gate.Release();
        }
    }

    private static async Task<bool> TryConnectAsync(string host, int port)
    {
        try
        {
            using var client = new TcpClient();
            using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));
            await client.ConnectAsync(host, port, cts.Token);
            return client.Connected;
        }
        catch
        {
            return false;
        }
    }
}
