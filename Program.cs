using Notifications;

int pomodoroLenghtMinutes = 1;

for (int remaining = pomodoroLenghtMinutes * 60; remaining > 0; remaining--)
{
    Console.Clear();
    int minutes = remaining / 60;
    int seconds = remaining % 60;
    Console.WriteLine("Welcome the pomodoro timer! (press 's' to stop)");

    if (Console.KeyAvailable)
    {
        var key = Console.ReadKey(intercept: true);

        if (key.Key == ConsoleKey.S)
        {
            Console.WriteLine("\nTimer stopped.");
            return;
        }
    }

    Console.Write($"Keep going {minutes:D2}:{seconds:D2}");
    await Task.Delay(1000);
}


if (OperatingSystem.IsMacOS())
{
    MacOSNotifier.ShowCompletionAlert();
}
else if(OperatingSystem.IsWindows())
{
    WindowsNotifier.ShowCompletionAlert();
}
else if (OperatingSystem.IsLinux())
{
    //LinuxNotifier.ShowCompletionAlert();
}
else
{
    Console.WriteLine("Operating system is not supported!");
}
