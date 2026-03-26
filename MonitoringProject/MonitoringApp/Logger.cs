using Microsoft.Extensions.Logging;

public static class Logger
{
    private static ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
    {
        builder.AddConsole();
        builder.AddDebug();
    });

    public static ILogger CreateLogger<T>() =>
        loggerFactory.CreateLogger<T>();
}
