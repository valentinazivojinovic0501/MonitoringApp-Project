using System;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        int totalRequests = args.Length > 0 ? int.Parse(args[0]) : 50;
        int slowThreshold = args.Length > 1 ? int.Parse(args[1]) : 150;
        double errorRate = args.Length > 2 ? double.Parse(args[2]) : 0.1;

        Console.WriteLine($"🚀 Monitoring app started with {totalRequests} requests, slowThreshold={slowThreshold}ms, errorRate={errorRate * 100}%");

        var random = new Random();
        var types = Enum.GetValues(typeof(RequestType));

        Metrics.SetSlowThreshold(slowThreshold);

        Task[] tasks = new Task[totalRequests];
        for (int i = 0; i < totalRequests; i++)
        {
            int requestNumber = i + 1;
            tasks[i] = Task.Run(async () =>
            {
                var type = (RequestType)types.GetValue(random.Next(types.Length))!;
                var sw = Stopwatch.StartNew();
                bool isError = random.NextDouble() < errorRate;

                await Task.Delay(random.Next(50, 250));
                sw.Stop();

                Metrics.Record(type, sw.ElapsedMilliseconds, isError, requestNumber);
            });
        }

        await Task.WhenAll(tasks);

        Metrics.PrintLiveGraph(20);

        Console.WriteLine("\n=== Final Metrics ===");
        Console.WriteLine($"Total Requests: {Metrics.TotalRequests}");
        Console.WriteLine($"Error Requests: {Metrics.ErrorRequests}");
        Console.WriteLine($"Slow Requests (> {slowThreshold}ms): {Metrics.SlowRequests}");
        Console.WriteLine($"P50: {Metrics.P50():F1}ms, P95: {Metrics.P95():F1}ms, P99: {Metrics.P99():F1}ms");

        Metrics.ExportToCsv();
        Metrics.ExportByTypeCsv();

        Console.WriteLine("\n✅ Monitoring finished.");
    }
}