using Microsoft.Extensions.Configuration;
using RTX5090StockWatcher;
using RTX5090StockWatcher.Models;
using RTX5090StockWatcher.Services;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var stockWatcherOptions = configuration
    .GetSection("StockWatcher")
    .Get<StockWatcherOptions>()
    ?? throw new InvalidOperationException("StockWatcher configuration missing.");

var emailOptions = configuration
    .GetSection("Email")
    .Get<EmailOptions>()
    ?? throw new InvalidOperationException("Email configuration missing.");

Console.WriteLine($"{DateTime.UtcNow:u} Stock watcher started.");

try
{
    using var httpClient = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(30)
    };

    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/137.0.0.0 Safari/537.36");

    var checker = new StockChecker(httpClient);

    var stateService = new StateService();

    var previousState = stateService.GetState();

    var currentStockStatus = await checker.IsInStockAsync(stockWatcherOptions.ProductUrl);

    Console.WriteLine(
        $"{DateTime.UtcNow:u} " +
        $"Product={stockWatcherOptions.ProductName}, " +
        $"Previous={previousState.IsInStock}, " +
        $"Current={currentStockStatus}");

    var stockJustBecameAvailable = !previousState.IsInStock && currentStockStatus;

    if (stockJustBecameAvailable)
    {
        Console.WriteLine($"{DateTime.UtcNow:u} Stock became available.");

        var emailService = new EmailService(emailOptions);

        await emailService.SendAsync(
            $"{stockWatcherOptions.ProductName} Available!",
            $"""
            Product: {stockWatcherOptions.ProductName}

            URL:
            {stockWatcherOptions.ProductUrl}

            Detected At:
            {DateTime.UtcNow:u}
            """);

        Console.WriteLine($"{DateTime.UtcNow:u} Notification sent.");
    }

    stateService.SaveState(new StockState
    {
        IsInStock = currentStockStatus,
        LastCheckedUtc = DateTime.UtcNow,
        LastUpdatedUtc =
        previousState.IsInStock != currentStockStatus ? DateTime.UtcNow : previousState.LastUpdatedUtc
    });

    Console.WriteLine($"{DateTime.UtcNow:u} State saved.");
}
catch (Exception ex)
{
    Console.WriteLine($"{DateTime.UtcNow:u} Error occurred.");

    Console.WriteLine(ex.Message);
}

Console.WriteLine($"{DateTime.UtcNow:u} Stock watcher completed.");