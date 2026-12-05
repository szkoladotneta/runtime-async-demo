using System.Diagnostics;

static class StackDemo
{
    public static async Task RunAsync()
    {
        try
        {
            await ReservationsEndpoint.RunAsync();
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine("=== Exception stack trace ===");
            Console.WriteLine(exception.StackTrace);
        }
    }
}

static class ReservationsEndpoint
{
    public static async Task RunAsync()
    {
        await ReservationService.FindAsync();
    }
}

static class ReservationService
{
    public static async Task FindAsync()
    {
        await ReservationRepository.LoadAsync();
    }
}

static class ReservationRepository
{
    public static async Task LoadAsync()
    {
        await Task.CompletedTask;

        Console.WriteLine("=== Current stack trace ===");
        Console.WriteLine(new StackTrace(fNeedFileInfo: true));
        throw new InvalidOperationException("Demo: rezerwacja niedostępna.");
    }
}
