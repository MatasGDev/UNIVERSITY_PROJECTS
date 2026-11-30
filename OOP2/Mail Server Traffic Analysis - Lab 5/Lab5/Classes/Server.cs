using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace Lab5.Classes
{
    /// <summary>
    /// Represents a mail server with a name and connection speed.
    /// </summary>
    public class Server
    {
        public string ServerName { get; set; }
        public int Speed { get; set; }

        public Server(string serverName, int speed)
        {
            ServerName = serverName;
            Speed = speed;
        }
        public override string ToString()
        {
            return $"|{ServerName,-15} | {Speed,15}|";
        }

    }
}