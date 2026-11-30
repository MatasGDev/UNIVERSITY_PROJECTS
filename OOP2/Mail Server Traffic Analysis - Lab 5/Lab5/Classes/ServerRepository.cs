using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Lab5.Classes
{
    /// <summary>
    /// A collection of ServerLog entries.
    /// </summary>
    public class ServerRepository : IEnumerable<ServerLog>
    {
        private List<ServerLog> Logs;

        public ServerRepository()
        {
            Logs = new List<ServerLog>();
        }
        /// <summary>
        /// Adds a ServerLog ot the repository.
        /// </summary>
        /// <param name="log"></param>
        public void Add(ServerLog log)
        {
            Logs.Add(log);
        }
        /// <summary>
        /// Gets a ServerLog from the repository.
        /// </summary>
        /// <param name="index"></param>
        /// <returns>ServerLog</returns>
        public ServerLog Get(int index)
        {
            return new ServerLog(Logs[index].DateTime, Logs[index].Server, Logs[index].GetMails());
        }
        /// <summary>
        /// Returns all distinct dates from the repository.
        /// </summary>
        /// <returns></returns>
        public List<DateTime> GetAllDates()
        {
            return Logs
                .Select(log => log.DateTime.Date)
                .Distinct()
                .ToList();
        }
        /// <summary>
        /// Implements IEnumerator.
        /// </summary>
        /// <returns></returns>
        public IEnumerator<ServerLog> GetEnumerator()
        {
            return Logs.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}