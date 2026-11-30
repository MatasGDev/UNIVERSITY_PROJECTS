using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Lab5.Classes
{
    /// <summary>
    /// Represents one day of mail transfers for a specific server.
    /// </summary>
    public class ServerLog
    {
        public DateTime DateTime { get; private set; }
        public string Server { get ; private set; }
        private List<Mail> Mails;

        public ServerLog(DateTime dateTime, string server, List<Mail> mails)
        {
            DateTime = dateTime;
            Server = server;
            Mails = mails;
        }
        /// <summary>
        /// Gets all mails from the day.
        /// </summary>
        /// <returns>A list of mails</returns>
        public List<Mail> GetMails()
        {
            return new List<Mail>(Mails);
        }
        public override string ToString()
        {
            string allMails = string.Join(", ", Mails);
            return $"{DateTime}{Server}{allMails}";
        }
    }
}