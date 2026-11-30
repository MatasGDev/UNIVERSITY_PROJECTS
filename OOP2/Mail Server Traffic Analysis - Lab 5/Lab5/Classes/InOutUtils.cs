using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace Lab5.Classes
{
    /// <summary>
    /// Static utility class for reading and writing data files.
    /// </summary>
    public static class InOutUtils
    {
        /// <summary>
        /// Reads and returns server list from a text file.
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static List<Server> ReadServers(string fileName)
        {
            using (StreamReader reader = new StreamReader(fileName))
            {
                List<Server> servers = new List<Server>();

                string line;
                int lineCount = 1;

                while((line = reader.ReadLine()) != null)
                {
                    string[] parts = Regex.Split(line, " ");

                    if (parts.Length != 2)
                    {
                        throw new Exception($"Invalid format in file ( {fileName} ), line ( {lineCount} ). Line must have 2 objects ( Server name, Speed )");
                    }
                    string serverName = parts[0];
                    if(!int.TryParse(parts[1], out int Speed))
                    {
                        throw new Exception($"Cannot parse integer in file ( {fileName} ), line ( {lineCount} ). Trying to parse '{parts[0]}')");
                    }
                    if(Speed <= 0)
                    {
                        throw new Exception($"Integer '( {parts[0]} )' in file ( {fileName} ), line ( {lineCount} ) cannot be <= 0");
                    }

                    servers.Add(new Server(serverName, Speed));
                    lineCount++;
                }

                return servers;
            }
        }
        /// <summary>
        /// Reads and returns mail logs from multiple text files.
        /// </summary>
        /// <param name="fileNames"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static ServerRepository ReadDays(string[] fileNames)
        {
            ServerRepository daysContainer = new ServerRepository();

            foreach (string fileName in fileNames)
            {
                using (StreamReader reader = new StreamReader(fileName))
                {
                    List<Mail> Mails = new List<Mail>();
                    string line;

                    line = reader.ReadLine();

                    string[] temp = Regex.Split(line, " ");

                    if (!DateTime.TryParse(temp[0], out DateTime log))
                    {
                        throw new Exception();
                    }

                    string serverName = temp[1];
                    int lineCount = 1;

                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = Regex.Split(line, " ");

                        if (parts.Length != 4)
                        {
                            throw new Exception($"Invalid format in file ( {fileName} ), line ( {lineCount} ). Line must have 4 objects ( DateTime, Messenger, Receiver, Size )");
                        }
                        
                        if (!DateTime.TryParse(parts[0], out DateTime date))
                        {
                            throw new Exception($"Cannot parse DateTime in file ( {fileName} ), line ( {lineCount} ). Trying to parse '{parts[0]}')");
                        }

                        string messenger = parts[1];
                        string receiver = parts[2];
                        
                        if (!int.TryParse(parts[3], out int size))
                        {
                            throw new Exception($"Cannot parse integer in file ( {fileName} ), line ( {lineCount} ). Trying to parse '{parts[3]}')");
                        }
                        if (size <= 0)
                        {
                            throw new Exception($"Integer '( {parts[3]} )' in file ( {fileName} ), line ( {lineCount} ) cannot be <= 0");
                        }

                        Mail newMail = new Mail(date, messenger, receiver, size);
                        Mails.Add(newMail);


                        lineCount++;
                    }

                    ServerLog newLog = new ServerLog(log, serverName, Mails);
                    daysContainer.Add(newLog);
                }
            }

            return daysContainer;
        }
        /// <summary>
        /// Writes server list to results text file.
        /// </summary>
        /// <param name="servers"></param>
        /// <param name="fileName"></param>
        public static void PrintInitialDataServers(List<Server> servers, string fileName)
        {
            using (StreamWriter writer = new StreamWriter(fileName, true))
            {
                writer.WriteLine("=== SERVERIAI ===");
                writer.WriteLine(new string('-', 35));
                writer.WriteLine($"|{"Serveris",-15} | {"Greitis (B/s)",-15}|");
                writer.WriteLine(new string('-', 35));

                foreach (Server server in servers)
                {
                    writer.WriteLine(server.ToString());
                }

                writer.WriteLine(new string('-', 35));
                writer.WriteLine();
            }
        }
        /// <summary>
        /// Writes all mail log data to results text file.
        /// </summary>
        /// <param name="repository"></param>
        /// <param name="fileName"></param>
        public static void PrintInitialDataDays(ServerRepository repository, string fileName)
        {
            using (StreamWriter writer = new StreamWriter(fileName, true))
            {
                writer.WriteLine("=== DIENŲ DUOMENYS ===");
                writer.WriteLine();

                foreach (ServerLog log in repository)
                {
                    writer.WriteLine($"Data: {log.DateTime:yyyy-MM-dd}");
                    writer.WriteLine($"Serveris: {log.Server}");

                    writer.WriteLine(new string('-', 86));

                    writer.WriteLine($"|{"Laikas",-15} | {"Siuntėjas",-25} | {"Gavėjas",-25} | {"Dydis",10}|");

                    writer.WriteLine(new string('-', 86));

                    foreach (Mail mail in log.GetMails())
                    {
                        writer.WriteLine(mail.ToString());
                    }     
              
                    writer.WriteLine(new string('-', 86));
                    writer.WriteLine();
                }
            }
        }
        /// <summary>
        /// Prints inactive statuses to results file.
        /// </summary>
        /// <param name="statuses"></param>
        /// <param name="fileName"></param>
        public static void PrintInactiveStatuses(List<InactiveStatus> statuses, string fileName)
        {
            using (StreamWriter writer = new StreamWriter(fileName, true))
            {
                writer.WriteLine("=== NEAKTYVIOS VALANDOS ===");
                writer.WriteLine(new string('-', 243));
                writer.WriteLine($"|{"Serveris",-20} | {"Diena",-15} | {"Valandos", -200}|");
                writer.WriteLine(new string('-', 243));

                if(!statuses.Any())
                {
                    writer.WriteLine($"Visomis valdandomis buvo issiusti laiskai");
                }

                foreach (InactiveStatus s in statuses)
                {
                    writer.WriteLine($"|{s.ServerName,-20} | {s.Date.ToString("yyyy/MM/dd"),-15} | {s.GetHoursString(), -200}|");
                }

                writer.WriteLine(new string('-', 243));
                writer.WriteLine();
            }
        }

        /// <summary>
        /// Prints least active senders to results file.
        /// </summary>
        /// <param name="senders"></param>
        /// <param name="date"></param>
        /// <param name="fileName"></param>
        public static void PrintLeastActiveSenders(List<(string Sender, int Count)> senders, DateTime date, string fileName)
        {
            using (StreamWriter writer = new StreamWriter(fileName, true))
            {
                writer.WriteLine($"=== MAŽIAUSIAI SIUNTĘ SIUNTĖJAI ({date:yyyy-MM-dd}) ===");
                writer.WriteLine(new string('-', 40));
                writer.WriteLine($"|{"Siuntėjas",-25} | {"Kiekis",10}|");
                writer.WriteLine(new string('-', 40));

                if (!senders.Any())
                {
                    writer.WriteLine($"Nera siunteju kurie maziausiai siunte");
                }
                foreach (var s in senders)
                {
                    writer.WriteLine($"|{s.Sender,-25} | {s.Count,10}|");
                }

                writer.WriteLine(new string('-', 40));
                writer.WriteLine();
            }
        }
    }
}