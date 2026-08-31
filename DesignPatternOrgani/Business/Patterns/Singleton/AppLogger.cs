using System.Collections.Concurrent;
using DesignPatternOrgani.Entities.Enums;

namespace DesignPatternOrgani.Business.Patterns.Singleton;

public sealed class AppLogger
{
    private static readonly Lazy<AppLogger> _instance = new(() => new AppLogger());

    public static AppLogger Instance => _instance.Value;

    private readonly object _fileLock = new();
    private readonly string _logDirectory;
    private readonly ConcurrentQueue<string> _recent = new();

    private const int RecentCapacity = 200;

    private AppLogger()
    {
        _logDirectory = Path.Combine(AppContext.BaseDirectory, "App_Data", "logs");
        Directory.CreateDirectory(_logDirectory);

        Write(AppLogLevel.Info, "AppLogger başlatıldı.", nameof(AppLogger));
    }

    public void Write(AppLogLevel level, string message, string? source = null)
    {
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {source ?? "-"} :: {message}";

        _recent.Enqueue(line);
        while (_recent.Count > RecentCapacity)
            _recent.TryDequeue(out _);

        var path = Path.Combine(_logDirectory, $"log-{DateTime.Now:yyyyMMdd}.txt");

        lock (_fileLock)
        {
            try
            {
                File.AppendAllText(path, line + Environment.NewLine);
            }
            catch
            {

            }
        }
    }

    public void Info(string message, string? source = null) => Write(AppLogLevel.Info, message, source);
    public void Warning(string message, string? source = null) => Write(AppLogLevel.Warning, message, source);
    public void Error(string message, string? source = null) => Write(AppLogLevel.Error, message, source);

    public IReadOnlyList<string> GetRecent(int take = 50)
        => _recent.Reverse().Take(take).ToList();
}