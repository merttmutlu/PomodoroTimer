using System.Diagnostics;

namespace Notifications
{
    class MacOSNotifier
    {
        public static void ShowCompletionAlert()
        {
            Process notificationProcess = new Process();
            var startInfo = notificationProcess.StartInfo;

            startInfo.FileName = "osascript";
            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;

            startInfo.ArgumentList.Add("-e");
            startInfo.ArgumentList.Add("activate");
            startInfo.ArgumentList.Add("-e");
            startInfo.ArgumentList.Add("display alert \"Pomodoro Finished!\" message \"Time for a break.\"");

            notificationProcess.Start();
        }
    }

    class WindowsNotifier
    {
        public static void ShowCompletionAlert()
        {
            Process notificationProcess = new Process();
            var startInfo = notificationProcess.StartInfo;

            startInfo.FileName = "powershell.exe";
            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;

            string script = """
    Add-Type -AssemblyName System.Windows.Forms
    [void][System.Windows.Forms.MessageBox]::Show(
        "Pomodoro Finished!`nTime for break.",
        "Pomodoro Timer",
        [System.Windows.Forms.MessageBoxButtons]::OK,
        [System.Windows.Forms.MessageBoxIcon]::Information,
        [System.Windows.Forms.MessageBoxDefaultButton]::Button1,
        [System.Windows.Forms.MessageBoxOptions]::ServiceNotification
    )
    """;

            startInfo.ArgumentList.Add("-NoProfile");
            startInfo.ArgumentList.Add("-Command");
            startInfo.ArgumentList.Add(script);

            notificationProcess.Start();
        }
    }


    // TO DO class LinuxNotifier

}
