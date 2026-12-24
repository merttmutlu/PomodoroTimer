using System.Diagnostics;

namespace Notifications
{
    class MacOSNotifier
    {
        public static void ShowCompletionAlert()
        {
            Process notificationProcess = new Process();

            notificationProcess.StartInfo.UseShellExecute = false;
            notificationProcess.StartInfo.FileName = "osascript";
            notificationProcess.StartInfo.CreateNoWindow = true;

            notificationProcess.StartInfo.ArgumentList.Add("-e");
            notificationProcess.StartInfo.ArgumentList.Add("activate");
            notificationProcess.StartInfo.ArgumentList.Add("-e");
            notificationProcess.StartInfo.ArgumentList.Add("display alert \"Pomodoro Finished!\" message \"Time for a break.\"");

            notificationProcess.Start();
        }
    }
    // TO DO class WindowsNotifier
}
