using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cronos;
using System.Text.Json;

namespace MonitoringTool.Services
{
    public static class CronHumanizer
    {
        /// <summary>
        /// Generate a short human-friendly description for one or multiple cron lines.
        /// For multiple lines (e.g. specific dates) returns a compact description or list.
        /// This is intentionally simple and deterministic - extend if you need more natural language.
        /// </summary>
        public static string Humanize(string? cronExpression, int? frequencyType = null, string? extraConfigJson = null, TimeSpan? executionTime = null)
        {
            if (string.IsNullOrWhiteSpace(cronExpression))
            {
                // fallback: use frequencyType if present
                return FrequencyTypeToLabel(frequencyType);
            }

            var lines = cronExpression
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim()).Where(l => l.Length > 0).ToList();

            if (lines.Count == 0) return FrequencyTypeToLabel(frequencyType);

            // If multiple lines -> likely specific dates
            if (lines.Count > 1)
            {
                // try parse as specific-date lines (dom+mon)
                var parsedDates = new List<string>();
                foreach (var line in lines)
                {
                    var h = TryHumanizeSingle(line);
                    if (!string.IsNullOrEmpty(h)) parsedDates.Add(h);
                }

                if (parsedDates.Count > 0)
                {
                    // if many lines, summarize
                    if (parsedDates.Count > 4)
                        return $"{parsedDates.Count} specific schedules";
                    return string.Join("; ", parsedDates);
                }

                return $"{lines.Count} cron entries";
            }

            // single line - try to convert
            var single = TryHumanizeSingle(lines[0]);
            if (!string.IsNullOrEmpty(single)) return single;

            // fallback: return cron expression truncated
            return lines[0];
        }

        private static string FrequencyTypeToLabel(int? frequencyType)
        {
            return frequencyType switch
            {
                1 => "Every N Minutes",
                2 => "Every N Hours",
                3 => "Daily",
                4 => "Weekly",
                5 => "Monthly",
                6 => "Specific Dates",
                7 => "Custom Cron",
                _ => "Schedule"
            };
        }

        private static string? TryHumanizeSingle(string cron)
        {
            // Validate cron first
            try
            {
                // allow Cronos to validate
                CronExpression.Parse(cron, CronFormat.Standard);
            }
            catch
            {
                return null;
            }

            // split into 5 fields
            var parts = cron.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 5) return null;

            var minute = parts[0];
            var hour = parts[1];
            var dom = parts[2];
            var month = parts[3];
            var dow = parts[4];

            // Every N minutes -> minute is like "*/N", others are "*"
            if (minute.StartsWith("*/") && hour == "*" && dom == "*" && month == "*" && (dow == "*" || string.IsNullOrEmpty(dow)))
            {
                if (int.TryParse(minute.Substring(2), out var n))
                    return $"Every {n} minutes";
            }

            // Every N hours at minute M -> minute numeric, hour is "*/N"
            if (IsNumber(minute) && hour.StartsWith("*/") && dom == "*" && month == "*" && (dow == "*" || string.IsNullOrEmpty(dow)))
            {
                if (int.TryParse(hour.Substring(2), out var n) && int.TryParse(minute, out var m))
                    return $"Every {n} hours at :{m:D2}";
            }

            // Daily at time -> dom="*", month="*" dow="*"
            if (IsNumber(minute) && IsNumber(hour) && dom == "*" && month == "*" && (dow == "*" || string.IsNullOrEmpty(dow)))
            {
                if (int.TryParse(hour, out var hh) && int.TryParse(minute, out var mm))
                    return $"Daily at {hh:D2}:{mm:D2}";
            }

            // Weekly -> dow contains names or numbers (MON or 1-7) and dom == "*"
            if (IsNumber(minute) && IsNumber(hour) && dom == "*" && month == "*" && dow != "*")
            {
                var days = ParseDayOfWeekList(dow);
                return $"Weekly on {string.Join(", ", days)} at {int.Parse(hour):D2}:{int.Parse(minute):D2}";
            }

            // Monthly on days -> dom contains digits or comma list, month="*"
            if (IsNumber(minute) && IsNumber(hour) && dom != "*" && month == "*")
            {
                return $"Monthly on {dom} at {int.Parse(hour):D2}:{int.Parse(minute):D2}";
            }

            // Specific single date in cron form: check if dom+month are numeric constants
            if (IsNumber(minute) && IsNumber(hour) && IsNumber(dom) && IsNumber(month))
            {
                // create date text (no year)
                if (int.TryParse(hour, out var hh) && int.TryParse(minute, out var mm) &&
                    int.TryParse(dom, out var d) && int.TryParse(month, out var M))
                {
                    var dtText = $"{d:D2}-{CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedMonthName(M)} {hh:D2}:{mm:D2}";
                    return $"On {dtText}";
                }
            }

            // nothing matched -> return null to use fallback
            return null;
        }

        private static bool IsNumber(string s)
        {
            return int.TryParse(s, out _);
        }

        private static IEnumerable<string> ParseDayOfWeekList(string dow)
        {
            // Normalize MON,TUE,... or numbers
            var tokens = dow.Split(',');
            var res = new List<string>();
            foreach (var t in tokens)
            {
                var u = t.Trim().ToUpperInvariant();
                if (u == "*") continue;

                // try name mapping
                switch (u)
                {
                    case "MON": res.Add("Mon"); break;
                    case "TUE": res.Add("Tue"); break;
                    case "WED": res.Add("Wed"); break;
                    case "THU": res.Add("Thu"); break;
                    case "FRI": res.Add("Fri"); break;
                    case "SAT": res.Add("Sat"); break;
                    case "SUN": res.Add("Sun"); break;
                    default:
                        // maybe numeric 0-6 or 1-7
                        if (int.TryParse(u, out var n))
                        {
                            // Cron uses 0-6 (Sun-Sat) or 1-7 maybe; map roughly
                            var idx = (n % 7);
                            var name = CultureInfo.InvariantCulture.DateTimeFormat.AbbreviatedDayNames[idx];
                            res.Add(name);
                        }
                        else res.Add(u);
                        break;
                }
            }
            return res;
        }
    }
}
