using System.Threading.Tasks.Dataflow;

namespace InternalLogger;

public class InternalLogger
{
    public static class ErrorLoger
    {
        private static readonly object _lock = new object();
        private static string _logPath = "logs/logs.txt";

        public static void Configure(string logFilePath)
        {
            _logPath = logFilePath;
        }

        public static void Log(string message)
        {
            Write("INFO", message);
        }
        public static void LogError(string message, Exception? exception = null)
        {
            string fullMessage = exception == null ? message : $"{message} | EX : {exception.Message}";
            Write(fullMessage, message);
        }
        private static void Write(string level, string message)
        {
            try
            {
                lock (_lock)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(_logPath));
                    string line =  $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {level} | {message}{Environment.NewLine}";
                    File.AppendAllText(_logPath, line);
                }
            }
            catch
            {
                
                // Last layer, the app must never explote (it shouldn't)
            }
        }
    }
}
