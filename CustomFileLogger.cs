namespace HKRLEnvNamespace
{
    public static class CustomFileLogger
    {
        private static readonly string logFilePath;
        private static readonly string backupFolderPath;
        private static int logCount = 0;

        static CustomFileLogger()
        {
            string folderPath = UnityEngine.Application.persistentDataPath;

            logFilePath = System.IO.Path.Combine(folderPath, "custom_log.log");
            backupFolderPath = System.IO.Path.Combine(folderPath, "old_custom_log");

            // Ensure backup directory exists
            System.IO.Directory.CreateDirectory(backupFolderPath);

            // Backup the existing log file with a timestamp
            BackupLogFile();
        }

        private static void BackupLogFile()
        {
            if (System.IO.File.Exists(logFilePath))
            {
                string backupFileName = $"log_{System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss", System.Globalization.CultureInfo.InvariantCulture)}.log";
                string backupFilePath = System.IO.Path.Combine(backupFolderPath, backupFileName);

                System.IO.File.Move(logFilePath, backupFilePath);
            }
        }

        public static void Log(string message)
        {
            // Append text to the log file and automatically add a newline
            using (System.IO.StreamWriter sw = System.IO.File.AppendText(logFilePath))
            {
                logCount++;
                sw.WriteLine($"{logCount}: {message}");
            }
        }

        public static void DualLog(string message)
        {
            // fast log
            Log(message);
            // Mod log
            Modding.Logger.LogDebug(message);
        }
    }
}
