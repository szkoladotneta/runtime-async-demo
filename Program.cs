switch (args.FirstOrDefault())
{
    case null:
    case "--await":
        var pending = new TaskCompletionSource<decimal>(TaskCreationOptions.RunContinuationsAsynchronously);
        var call = EndpointAsync(pending.Task);
        Console.WriteLine($"Przed zakończeniem zadania: IsCompleted = {call.IsCompleted}");
        pending.SetResult(125.50m);
        Console.WriteLine($"Po wznowieniu: wynik = {await call}");
        Console.WriteLine($"Po zakończeniu zadania: IsCompleted = {call.IsCompleted}");
        break;
    case "--stack":
        await StackDemo.RunAsync();
        break;
    case "--allocations":
        MeasureCompletedPath();
        break;
    default:
        Console.Error.WriteLine("Użycie: Demo [--await | --stack | --allocations]");
        Environment.ExitCode = 1;
        break;
}

static async Task<decimal> EndpointAsync(Task<decimal> data) => await ServiceAsync(data);
static async Task<decimal> ServiceAsync(Task<decimal> data) => await RepositoryAsync(data);
static async Task<decimal> RepositoryAsync(Task<decimal> data)
{
    decimal total = await data;
    return total + 1m;
}

static void MeasureCompletedPath()
{
    const int iterations = 200_000;
    var data = Task.FromResult(125.50m);
    for (int i = 0; i < 50_000; i++)
        EndpointAsync(data).GetAwaiter().GetResult();

    for (int sample = 0; sample < 3; sample++)
    {
        decimal checksum = 0m;
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < iterations; i++)
            checksum += EndpointAsync(data).GetAwaiter().GetResult();
        long bytes = GC.GetAllocatedBytesForCurrentThread() - before;

            Console.WriteLine($"{bytes / (double)iterations:F1} B/op");


        if (checksum != 25_300_000m) throw new InvalidOperationException("Zły wynik");
    }
}
