using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab5.Classes
{
    /// <summary>
    /// Represents a server/day combination with a list of inactive hours.
    /// </summary>
    public class InactiveStatus
    {
        public string ServerName { get; set; }
        public DateTime Date { get; set; }
        private List<int> InactiveHours;

        public InactiveStatus(string serverName, DateTime date, List<int> inactiveHours)
        {
            ServerName = serverName;
            Date = date;
            InactiveHours = inactiveHours;
        }
        /// <summary>
        /// Gets all inactive hours.
        /// </summary>
        /// <returns>Inactive hours list</returns>
        public List<int> GetInactiveHours()
        {
            return new List<int>(InactiveHours);
        }
        /// <summary>
        /// Gets a combined string of inactive hours, seperated by ', '.
        /// </summary>
        /// <returns>string</returns>
        public string GetHoursString()
        {
            return string.Join(", ", InactiveHours.Select(h => $"{h:D2}:00"));
        }
        public override string ToString()
        {
            return $"{ServerName}{Date}{GetHoursString()}";
        }
    }
}
