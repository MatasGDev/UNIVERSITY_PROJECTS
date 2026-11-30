using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Lab5.Classes
{
    /// <summary>
    /// Static utility class for all calculations and sorting logic.
    /// </summary>
    public static class TaskUtils
    {
        /// <summary>
        /// Calculates transfer end time from start time, speed and size.
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="speed"></param>
        /// <param name="size"></param>
        /// <returns>DateTime</returns>
        public static DateTime GetEndTime(DateTime startTime, int speed, int size)
        {
            double durationSeconds = (double)size / speed;
            return startTime.AddSeconds(durationSeconds);
        }

        /// <summary>
        /// Returns all hours a mail transfer was active.
        /// </summary>
        /// <param name="mail"></param>
        /// <param name="speed"></param>
        /// <returns></returns>
        public static List<int> GetBusyHours(Mail mail, int speed)
        {
            DateTime endTime = GetEndTime(mail.Time, speed, mail.Size);
            List<int> hours = new List<int>();

            for (int h = mail.Time.Hour; h <= endTime.Hour; h++)
            {
                hours.Add(h);
            }

            return hours;
        }

        /// <summary>
        /// Returns all hours in a day with no bytes transferred.
        /// </summary>
        /// <param name="log"></param>
        /// <param name="speed"></param>
        /// <returns></returns>
        public static List<int> GetInactiveHours(ServerLog log, int speed)
        {
            var busyHours = log.GetMails()
                .SelectMany(m => GetBusyHours(m, speed))
                .Distinct();

            return Enumerable.Range(0, 24)
                .Except(busyHours)
                .OrderBy(h => h)
                .ToList();
        }

        /// <summary>
        /// Returns a list of server/day combinations with inactive hours.
        /// </summary>
        /// <param name="servers"></param>
        /// <param name="repository"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="Exception"></exception>
        public static List<InactiveStatus> GetInactiveStatuses(List<Server> servers, ServerRepository repository)
        {
            if (servers == null || !servers.Any())
            {
                throw new ArgumentException("Server list was empty or null.");
            }

            if (repository == null)
            {
                throw new ArgumentNullException(nameof(repository));
            }

            var speedLookup = servers.ToDictionary(s => s.ServerName, s => s.Speed);

            var result = repository
                .Select(log =>
                {
                    if (!speedLookup.TryGetValue(log.Server, out int speed))
                    {
                        throw new Exception($"Server '{log.Server}' not found in (servers.txt).");
                    }
                        
                    var inactiveHours = GetInactiveHours(log, speed);

                    return inactiveHours.Any() ? new InactiveStatus(log.Server, log.DateTime, inactiveHours) : null;
                })
                .Where(s => s != null)
                .ToList();

            return result;
        }

        /// <summary>
        /// Sorts inactive statuses by server name then by date.
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static List<InactiveStatus> SortInactiveByServerAndDate(List<InactiveStatus> list)
        {
            if (list == null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            return list
                .OrderBy(r => r.ServerName)
                .ThenBy(r => r.Date)
                .ToList();
        }

        /// <summary>
        /// Sorts inactive statuses by number of inactive hours descending.
        /// </summary>
        public static List<InactiveStatus> SortInactiveByHoursDesc(List<InactiveStatus> list)
        {
            if (list == null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            return list
                .OrderByDescending(r => r.GetInactiveHours().Count)
                .ToList();
        }

        /// <summary>
        /// Returns senders who sent the fewest emails on a given date.
        /// </summary>
        /// <param name="repository"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static List<(string Sender, int Count)> GetLeastActiveSenders(ServerRepository repository, DateTime date)
        {
            if (repository == null)
            {
                throw new ArgumentNullException(nameof(repository));
            }

            var grouped = repository
                .Where(log => log.DateTime.Date == date.Date)
                .SelectMany(log => log.GetMails())
                .GroupBy(m => m.SenderAddress)
                .Select(g => (Sender: g.Key, Count: g.Count()))
                .ToList();

            if (!grouped.Any())
            {
                return new List<(string, int)>();
            }
            int minCount = grouped.Min(g => g.Count);

            return grouped
                .Where(g => g.Count == minCount)
                .ToList();
        }

        /// <summary>
        /// Sorts senders alphabetically.
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static List<(string Sender, int Count)> SortSendersByName(List<(string Sender, int Count)> list)
        {
            if (list == null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            return list.OrderBy(s => s.Sender).ToList();
        }

        /// <summary>
        /// Sorts senders by count descending
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static List<(string Sender, int Count)> SortSendersByCountDesc(List<(string Sender, int Count)> list)
        {
            if (list == null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            return list.OrderByDescending(s => s.Count).ToList();
        }
        /// <summary>
        /// Sorts all dates by an ascending order
        /// </summary>
        /// <param name="dateTimes"></param>
        /// <returns></returns>
        public static List<DateTime> SortDateAscending(List<DateTime> dateTimes)
        {
            return dateTimes.OrderBy(d => d).ToList();
        }
    }
}
