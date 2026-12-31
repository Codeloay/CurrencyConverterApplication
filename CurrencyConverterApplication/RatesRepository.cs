using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace CurrencyConverterApp
{
    public class RatesRepository
    {
        private static readonly HashSet<string> IgnoredFileNames =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "favorites.json"
            };

        private readonly Dictionary<string, CurrencyRateFile> _archiveByDate =
            new Dictionary<string, CurrencyRateFile>();

        private static readonly Dictionary<string, string> ArabicNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["USD"] = "دولار أمريكي",
                ["ILS"] = "شيكل",
                ["JOD"] = "دينار أردني",
                ["EGP"] = "جنيه مصري",
                ["SAR"] = "ريال سعودي",
                ["AED"] = "درهم إماراتي",
                ["KWD"] = "دينار كويتي",
                ["QAR"] = "ريال قطري",
                ["BHD"] = "دينار بحريني",
                ["OMR"] = "ريال عماني",
                ["TRY"] = "ليرة تركية"
            };

        public IReadOnlyList<DateTime> AvailableDates
        {
            get
            {
                return _archiveByDate.Keys
                    .Select(d => DateTime.ParseExact(d, "yyyy-MM-dd", CultureInfo.InvariantCulture))
                    .OrderByDescending(d => d)
                    .ToList();
            }
        }

        public bool TryGetByDate(DateTime date, out CurrencyRateFile file)
        {
            string key = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return _archiveByDate.TryGetValue(key, out file);
        }

        public static string GetArabicName(string code)
        {
            string name;
            return ArabicNames.TryGetValue(code, out name) ? name : code;
        }

        public int LoadFolder(string folderPath, out List<string> errors)
        {
            errors = new List<string>();
            if (!Directory.Exists(folderPath))
            {
                errors.Add("مجلد البيانات غير موجود: " + folderPath);
                return 0;
            }

            string[] files = Directory.GetFiles(folderPath, "*.json", SearchOption.TopDirectoryOnly)
                .Where(path => !IgnoredFileNames.Contains(Path.GetFileName(path)))
                .ToArray();

            return LoadFiles(files, errors);
        }

        public int LoadFiles(IEnumerable<string> filePaths, List<string> errors)
        {
            int loadedCount = 0;

            foreach (string path in filePaths)
            {
                string fileName = Path.GetFileName(path);

                if (IgnoredFileNames.Contains(fileName))
                    continue;

                try
                {
                    string json = File.ReadAllText(path);
                    CurrencyRateFile data = JsonConvert.DeserializeObject<CurrencyRateFile>(json);

                    string validationError;
                    if (!Validate(data, out validationError))
                    {
                        errors.Add("الملف \"" + fileName + "\": " + validationError);
                        continue;
                    }

                    string normalizedDate = DateTime
                        .ParseExact(data.Date.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture)
                        .ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                    _archiveByDate[normalizedDate] = data;
                    loadedCount++;
                }
                catch (JsonException)
                {
                    errors.Add("الملف \"" + fileName + "\" غير صالح (تنسيق JSON خاطئ).");
                }
                catch (IOException)
                {
                    errors.Add("تعذر فتح الملف \"" + fileName + "\" لأنه قيد الاستخدام أو غير متاح.");
                }
                catch (Exception)
                {
                    errors.Add("تعذر قراءة ملف الأسعار \"" + fileName + "\".");
                }
            }

            return loadedCount;
        }

        private static bool Validate(CurrencyRateFile data, out string error)
        {
            error = string.Empty;
            if (data == null)
            {
                error = "الملف فارغ أو لا يحتوي على بيانات أسعار.";
                return false;
            }

            DateTime parsedDate;
            if (!DateTime.TryParseExact(
                    data.Date != null ? data.Date.Trim() : null,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate))
            {
                error = "صيغة التاريخ غير صحيحة (المطلوب yyyy-MM-dd).";
                return false;
            }

            if (!string.Equals(data.Base != null ? data.Base.Trim() : null, "USD", StringComparison.OrdinalIgnoreCase))
            {
                error = "يجب أن تكون العملة المرجعية (base) هي USD.";
                return false;
            }

            if (data.Rates == null || data.Rates.Count == 0)
            {
                error = "قائمة الأسعار (rates) فارغة.";
                return false;
            }

            decimal usdRate;
            if (!data.Rates.TryGetValue("USD", out usdRate) || Math.Abs(usdRate - 1m) > 0.0001m)
            {
                error = "يجب أن يتضمن الملف سعر الدولار USD بقيمة 1.";
                return false;
            }

            if (data.Rates.Any(kvp => string.IsNullOrWhiteSpace(kvp.Key) || kvp.Value <= 0m))
            {
                error = "يجب أن تكون جميع أسعار العملات أعداداً موجبة.";
                return false;
            }

            return true;
        }
    }
}