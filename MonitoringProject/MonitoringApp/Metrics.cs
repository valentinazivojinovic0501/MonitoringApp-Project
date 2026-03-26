using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public enum RequestType
{
    GET,
    POST,
    DBQuery,
    ExternalAPI
}

public class RequestMetric
{
    public double Latency { get; set; }
    public bool IsError { get; set; }
    public RequestType Type { get; set; }
    public DateTime Timestamp { get; set; }
    public int RequestNumber { get; set; }
}

public static class Metrics
{
    private static List<RequestMetric> requests = new List<RequestMetric>();
    private static int slowThreshold = 150;

    public static void SetSlowThreshold(int threshold)
    {
        slowThreshold = threshold;
    }

    public static void Record(RequestType type, double latency, bool isError = false, int requestNumber = 0)
    {
        var metric = new RequestMetric
        {
            Type = type,
            Latency = latency,
            IsError = isError,
            Timestamp = DateTime.Now,
            RequestNumber = requestNumber
        };

        lock (requests)
        {
            requests.Add(metric);
        }

        if (isError)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ {type} request #{requestNumber} failed!");
        }
        else if (latency > slowThreshold)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"⚠️ ALERT! Slow {type} request #{requestNumber}: {latency}ms");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✅ {type} request #{requestNumber}: {latency}ms");
        }
        Console.ResetColor();

        int count = requests.Count;
        int startIndex = Math.Max(count - 10, 0);
        double sum = 0;
        int validCount = 0;
        for (int i = startIndex; i < count; i++)
        {
            if (!requests[i].IsError)
            {
                sum += requests[i].Latency;
                validCount++;
            }
        }

        if (validCount > 0)
        {
            double avgLast10 = sum / validCount;
            if (avgLast10 > slowThreshold)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"⚠️ High latency trend detected! Avg last 10: {avgLast10:F1}ms");
                Console.ResetColor();
            }
        }
    }

    public static void PrintLiveGraph(int lastN = 20)
    {
        Console.WriteLine("\n📊 Last {0} requests latency graph:", lastN);
        int startIndex = Math.Max(requests.Count - lastN, 0);

        for (int i = startIndex; i < requests.Count; i++)
        {
            var r = requests[i];
            int blocks = (int)(r.Latency / 5);
            if (blocks > 50) blocks = 50;

            string bar = new string('█', blocks);
            if (r.IsError) Console.ForegroundColor = ConsoleColor.Red;
            else if (r.Latency > slowThreshold) Console.ForegroundColor = ConsoleColor.Yellow;
            else Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine($"#{r.RequestNumber,2} [{r.Type,-10}] {bar} {r.Latency,4:F0}ms");
            Console.ResetColor();
        }

        int count = Math.Min(10, requests.Count);
        double sumAvg = 0;
        int validCountAvg = 0;
        for (int i = requests.Count - count; i < requests.Count; i++)
        {
            if (i >= 0 && !requests[i].IsError)
            {
                sumAvg += requests[i].Latency;
                validCountAvg++;
            }
        }
        if (validCountAvg > 0)
        {
            double avg = sumAvg / validCountAvg;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"\n⚡ Moving average last {validCountAvg} requests: {avg:F1}ms\n");
            Console.ResetColor();
        }
    }

    public static void ExportToCsv()
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        string fileName = $"metrics_{timestamp}.csv";

        using (var writer = new StreamWriter(fileName))
        {
            writer.WriteLine("RequestNumber,RequestType,LatencyMs,Status,Timestamp");
            foreach (var r in requests)
            {
                string status = r.IsError ? "Error" : "Success";
                writer.WriteLine($"{r.RequestNumber},{r.Type},{r.Latency},{status},{r.Timestamp:yyyy-MM-dd HH:mm:ss}");
            }
        }

        Console.WriteLine($"📁 Metrics exported to {fileName}");
    }

    public static void ExportByTypeCsv()
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        string fileName = $"metrics_by_type_{timestamp}.csv";

        using (var writer = new StreamWriter(fileName))
        {
            writer.WriteLine("RequestType,TotalRequests,ErrorRequests,SlowRequests,P50,P95,P99");

            foreach (RequestType type in Enum.GetValues(typeof(RequestType)))
            {
                var latencies = requests.Where(r => r.Type == type && !r.IsError).Select(r => r.Latency).ToList();
                int total = requests.Count(r => r.Type == type);
                int error = requests.Count(r => r.Type == type && r.IsError);
                int slow = latencies.Count(l => l > slowThreshold);

                latencies.Sort();
                double p50 = latencies.Count > 0 ? latencies[(int)(0.5 * latencies.Count) - 1 < 0 ? 0 : (int)(0.5 * latencies.Count) - 1] : 0;
                double p95 = latencies.Count > 0 ? latencies[(int)(0.95 * latencies.Count) - 1 < 0 ? 0 : (int)(0.95 * latencies.Count) - 1] : 0;
                double p99 = latencies.Count > 0 ? latencies[(int)(0.99 * latencies.Count) - 1 < 0 ? 0 : (int)(0.99 * latencies.Count) - 1] : 0;

                writer.WriteLine($"{type},{total},{error},{slow},{p50:F1},{p95:F1},{p99:F1}");
            }
        }

        Console.WriteLine($"📁 Metrics by type exported to {fileName}");
    }

    public static double P50() => GetPercentile(0.5);
    public static double P95() => GetPercentile(0.95);
    public static double P99() => GetPercentile(0.99);

    private static double GetPercentile(double percentile)
    {
        var latencies = requests.Where(r => !r.IsError).Select(r => r.Latency).ToList();
        if (latencies.Count == 0) return 0;
        latencies.Sort();
        int index = (int)(percentile * latencies.Count) - 1;
        if (index < 0) index = 0;
        return latencies[index];
    }

    public static int TotalRequests => requests.Count;
    public static int ErrorRequests => requests.Count(r => r.IsError);
    public static int SlowRequests => requests.Count(r => !r.IsError && r.Latency > slowThreshold);

    public static void PrintAdvancedSummary()
    {
        Console.WriteLine("\n📌 Advanced Monitoring Summary");

        var topSlow = requests
            .Where(r => !r.IsError)
            .OrderByDescending(r => r.Latency)
            .Take(5)
            .ToList();

        Console.WriteLine("\n🔥 Top 5 slowest requests:");
        foreach (var r in topSlow)
        {
            Console.ForegroundColor = r.Latency > slowThreshold ? ConsoleColor.Yellow : ConsoleColor.Green;
            Console.WriteLine($"#{r.RequestNumber,2} [{r.Type,-10}] {r.Latency,4:F0}ms");
        }
        Console.ResetColor();

        Console.WriteLine("\n❌ Errors per request type:");
        foreach (RequestType type in Enum.GetValues(typeof(RequestType)))
        {
            int errors = requests.Count(r => r.Type == type && r.IsError);
            Console.ForegroundColor = errors > 0 ? ConsoleColor.Red : ConsoleColor.Green;
            Console.WriteLine($"{type,-10}: {errors} errors");
        }
        Console.ResetColor();

        Console.WriteLine("\n⚡ Average latency per request type (P50/P95/P99):");
        foreach (RequestType type in Enum.GetValues(typeof(RequestType)))
        {
            var lat = requests.Where(r => r.Type == type && !r.IsError).Select(r => r.Latency).ToList();
            if (lat.Count == 0)
            {
                Console.WriteLine($"{type,-10}: no data");
                continue;
            }

            lat.Sort();
            double p50 = lat[(int)(0.5 * lat.Count) - 1 < 0 ? 0 : (int)(0.5 * lat.Count) - 1];
            double p95 = lat[(int)(0.95 * lat.Count) - 1 < 0 ? 0 : (int)(0.95 * lat.Count) - 1];
            double p99 = lat[(int)(0.99 * lat.Count) - 1 < 0 ? 0 : (int)(0.99 * lat.Count) - 1];

            Console.ForegroundColor = (p95 > slowThreshold || p99 > slowThreshold) ? ConsoleColor.Yellow : ConsoleColor.Green;
            Console.WriteLine($"{type,-10}: P50={p50:F0}ms, P95={p95:F0}ms, P99={p99:F0}ms");
        }
        Console.ResetColor();
    }
}