
using System.Runtime.CompilerServices;
using Serilog;

public class LoggerHelper
{
    public static void LogInformation(string message, [CallerMemberName] string methodName = "", [CallerFilePath] string filePath = "")
    {
        var className = Path.GetFileNameWithoutExtension(filePath);
        Log.Information("[{Class} | {Method}] : {Message}", className, methodName, message);
    }

    public static void LogError(string message, [CallerMemberName] string methodName = "", [CallerFilePath] string filePath = "")
    {
        var className = Path.GetFileNameWithoutExtension(filePath);
        Log.Information("[{Class} | {Method}] : {Message}", methodName, message);
    }
}