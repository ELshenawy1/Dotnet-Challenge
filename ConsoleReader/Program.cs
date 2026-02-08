using System.Collections.Concurrent;

string filePath = @"D:\Task\LogGenerator\bin\Debug\net10.0\server_logs.txt";
object lockObj = new object();

var logCounts = new ConcurrentDictionary<string, int>();


Parallel.ForEach(File.ReadLines(filePath), line =>
{
    var parts = line.Split(';');

    foreach (var part in parts)
    {
        if (part.StartsWith("ip="))
        {
            var ip = part.Split('=')[1];

            logCounts.AddOrUpdate(ip,1,(key, oldValue) => oldValue + 1);                
        }
    }
});
var res = logCounts.OrderByDescending(logCounts => logCounts.Value).ToDictionary(x => x.Key, x => x.Value).Take(5);
foreach (var item in res)
{
    Console.WriteLine($"{item.Key} : {item.Value}");
}
