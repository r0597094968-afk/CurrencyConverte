using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CurrencyConverter.Domain;

namespace CurrencyConverter.Services
{
    internal sealed class ImportReport
    {
        public int ImportedCount { get; set; }
        public List<string> Errors { get; } = new List<string>();
    }

    internal sealed class RateArchive
    {
        private const int MaxFileSize = 1024 * 1024;
        private readonly IRateFileReader reader;
        private readonly string importDirectory;
        private readonly SortedList<DateTime, DailyRates> days = new SortedList<DateTime, DailyRates>();

        public RateArchive(IRateFileReader reader, string importDirectory)
        {
            this.reader = reader;
            this.importDirectory = importDirectory;
        }

        public List<string> StartupErrors { get; } = new List<string>();
        public IList<DateTime> Dates => days.Keys;
        public IEnumerable<DailyRates> Days => days.Values;
        public DailyRates Latest => days.Count == 0 ? null : days.Values[days.Count - 1];

        public DailyRates ForDate(DateTime date)
        {
            return days.TryGetValue(date.Date, out var day) ? day : null;
        }

        public void LoadDirectory(string path, bool optional)
        {
            try
            {
                foreach (var file in Directory.GetFiles(path, "*.json").OrderBy(x => x, StringComparer.Ordinal))
                    LoadFile(file, persist: false, StartupErrors);
            }
            catch (DirectoryNotFoundException) when (optional)
            {
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                StartupErrors.Add("تعذر قراءة مجلد الأسعار " + Path.GetFileName(path) + ".");
            }
        }

        public ImportReport Import(IEnumerable<string> files)
        {
            var report = new ImportReport();
            foreach (var file in files)
            {
                if (LoadFile(file, persist: true, report.Errors))
                    report.ImportedCount++;
            }

            return report;
        }

        private bool LoadFile(string file, bool persist, List<string> errors)
        {
            try
            {
                byte[] bytes;
                using (var stream = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    if (stream.Length == 0 || stream.Length > MaxFileSize)
                        throw new InvalidDataException("حجم الملف يجب أن يكون بين بايت واحد و1 ميغابايت.");
                    bytes = new byte[(int)stream.Length];
                    using (var binary = new BinaryReader(stream))
                    {
                        if (binary.Read(bytes, 0, bytes.Length) != bytes.Length)
                            throw new InvalidDataException("تعذرت قراءة محتوى الملف كاملاً.");
                    }
                }

                var day = reader.Read(bytes);
                if (persist)
                    SaveImport(day.Date, bytes);
                days[day.Date] = day;
                return true;
            }
            catch (InvalidDataException ex)
            {
                errors.Add(Path.GetFileName(file) + " — " + ex.Message);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                errors.Add(Path.GetFileName(file) + " — تعذرت قراءة الملف أو حفظه.");
            }
            return false;
        }

        private void SaveImport(DateTime date, byte[] bytes)
        {
            Directory.CreateDirectory(importDirectory);
            var destination = Path.Combine(importDirectory, date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".json");
            var temporary = Path.Combine(importDirectory, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                File.WriteAllBytes(temporary, bytes);
                if (File.Exists(destination))
                    File.Replace(temporary, destination, null);
                else
                    File.Move(temporary, destination);
            }
            finally
            {
                if (File.Exists(temporary))
                    File.Delete(temporary);
            }
        }
    }
}
