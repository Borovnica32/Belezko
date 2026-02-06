using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Vaja12_MarkoZver
{
    internal class logDokument
    {
        // Define directories and file paths for two log files
        private static readonly string logDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "BelezkoLogs");
        private static readonly string regularLogFilePath = Path.Combine(logDirectory, "programLog.txt");
        private static readonly string fileLogFilePath = Path.Combine(logDirectory, "historyLog.txt");

        // Ensure the log directory exists
        private static void EnsureLogDirectory()
        {
            try
            {
                if (!Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to create log directory: {ex.Message}");
            }
        }

        #region Regular Log
        // Write a regular log message
        public static void pisiLog(string message, EventLogEntryType entryType)
        {
            try
            {
                EnsureLogDirectory();

                // Append log entry to the regular log file
                using (StreamWriter writer = new StreamWriter(regularLogFilePath, true, Encoding.UTF8))
                {
                    writer.WriteLine($"{DateTime.Now:G} | {entryType} | {message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write to regular log: {ex.Message}");
            }
        }

        // Read regular logs from the regular log file
        public static List<LogEntry> beriLoge()
        {
            List<LogEntry> logs = new List<LogEntry>();

            try
            {
                if (File.Exists(regularLogFilePath))
                {
                    foreach (string line in File.ReadAllLines(regularLogFilePath, Encoding.UTF8))
                    {
                        string[] parts = line.Split(new[] { " | " }, StringSplitOptions.None);

                        if (parts.Length == 3 &&
                            Enum.TryParse(parts[1], out EventLogEntryType entryType))
                        {
                            logs.Add(new LogEntry
                            {
                                CasUstvarjanja = parts[0].Trim(),
                                TipInformacije = entryType.ToString(),
                                Sporocilo = parts[2].Trim()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to read regular log: {ex.Message}");
            }

            return logs;
        }

        public struct LogEntry
        {
            public string CasUstvarjanja { get; set; }
            public string TipInformacije { get; set; }
            public string Sporocilo { get; set; }
        }
        #endregion

        #region File Log
        // Write a structured log entry to the file log
        public static void pisiLogZgo(string fileName, string filePath, string fileType, string fileSize, int charCount, int wordCount, DateTime cas)
        {
            if (filePath!="")
            {
                try
                {
                    EnsureLogDirectory();

                    string structuredMessage = $"{fileName} | {filePath} | {fileType} | {fileSize} | {charCount} | {wordCount} | {cas:G}";
                    using (StreamWriter writer = new StreamWriter(fileLogFilePath, true, Encoding.UTF8))
                    {
                        writer.WriteLine(structuredMessage);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\"Ni možno pisati v log: {ex.Message}");
                }
            }
        }

        // Read structured logs from the file log
        public static List<LogEntryZgo> beriLogeZgo()
        {
            List<LogEntryZgo> logs = new List<LogEntryZgo>();

            try
            {
                if (File.Exists(fileLogFilePath))
                {
                    foreach (string line in File.ReadAllLines(fileLogFilePath, Encoding.UTF8))
                    {
                        string[] parts = line.Split(new[] { " | " }, StringSplitOptions.None);

                        if (parts.Length == 7 &&
                            int.TryParse(parts[4], out int charCount) &&
                            int.TryParse(parts[5], out int wordCount) &&
                            DateTime.TryParse(parts[6], out DateTime casShranjevanja))
                        {
                            logs.Add(new LogEntryZgo
                            {
                                fileName = parts[0].Trim(),
                                filePath = parts[1].Trim(),
                                fileType = parts[2].Trim(),
                                fileSize = parts[3].Trim(),
                                charCount = charCount,
                                wordCount = wordCount,
                                casShranjevanja = casShranjevanja
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ni možno brati z loga: {ex.Message}");
            }

            return logs;
        }

        public struct LogEntryZgo
        {
            public string fileName { get; set; }
            public string filePath { get; set; }
            public string fileType { get; set; }
            public string fileSize { get; set; }
            public int charCount { get; set; }
            public int wordCount { get; set; }
            public DateTime casShranjevanja { get; set; }
        }
        #endregion
    }
}
