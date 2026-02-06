using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Vaja12_MarkoZver
{
    internal class zgodovinaLog
    {
        private static readonly string vir = "NotepadClone";
        private static readonly string imeLoga = "logDogodkov";

        // Zapiše dogodek v dnevnik
        public static void pisiLogZgo(string fileName, string filePath, string fileType, string fileSize, EventLogEntryType entryType)
        {
            // Prepričajte se, da vir obstaja
            if (!EventLog.SourceExists(vir))
            {
                EventLog.CreateEventSource(vir, imeLoga);
            }

            // Create a formatted message with the file details
            string logMessage = $"FileName: {fileName}\nFilePath: {filePath}\nFileType: {fileType}\nFileSize: {fileSize} bytes";

            // Write the log entry
            EventLog.WriteEntry(vir, logMessage, entryType);
        }


        // Struktura, ki predstavlja vnos v dnevnik
        public struct LogEntry
        {
            public string FileName { get; set; }
            public string FilePath { get; set; }
            public string FileType { get; set; }
            public long FileSize { get; set; }
            public string ModifiedDate { get; set; }
            public string TipInformacije { get; set; }
        }

        // Prebere vnose dnevnika iz navedenega dnevnika in jih vrne kot seznam
        public static List<LogEntry> beriLogeZgo()
        {
            List<LogEntry> logEntries = new List<LogEntry>();

            EventLog eventLog = new EventLog(imeLoga);
            foreach (EventLogEntry entry in eventLog.Entries)
            {
                logEntries.Add(new LogEntry
                {
                    FileName = "Unknown", // Set default or extract based on your needs
                    FilePath = "Unknown", // You can customize this based on the event message
                    FileType = "Unknown", // As above, customize based on event data
                    FileSize = 0, // Can be added if relevant information is available
                    ModifiedDate = DateTime.Now.ToString(), // You can replace this with actual data if needed
                    TipInformacije = entry.EntryType.ToString()
                });
            }

            return logEntries;
        }
    }
}
