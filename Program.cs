using System;
using System.Diagnostics;
using System.Threading.Tasks;

try
{
    await ReservationsEndpoint.RunAsync();
}
catch (InvalidOperationException exception)
{
    Console.WriteLine("=== Exception stack trace ===");
    Console.WriteLine(exception.StackTrace);
}

static class ReservationsEndpoint
{
    public static async Task RunAsync()
    {
        await Task.CompletedTask;
        await ReservationService.FindAsync();
    }
}

static class ReservationService
{
    public static async Task FindAsync()
    {
        await Task.CompletedTask;
        await ReservationRepository.LoadAsync();
    }
}

static class ReservationRepository
{
    public static async Task LoadAsync()
    {
        await Task.CompletedTask;

        Console.WriteLine("=== Live stack ===");
        Console.WriteLine(new StackTrace(fNeedFileInfo: true));
        throw new InvalidOperationException("Demo: rezerwacja niedostępna.");
    }
}
