using Lab5.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Lab5
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        /// <summary>
        /// Loads and validates servers and log repository from dataPath.
        /// </summary>
        /// <param name="servers"></param>
        /// <param name="repository"></param>
        /// <exception cref="Exception"></exception>
        private void LoadData(out List<Server> servers, out ServerRepository repository)
        {

            string serverFilePath = GetServerFilePath(dataPath);
            servers = InOutUtils.ReadServers(serverFilePath);

            if (!servers.Any())
            {
                throw new Exception("Server file (servers.txt) is empty.");
            }

            string[] logFilePaths = GetLogFilePaths(dataPath);

            if (!logFilePaths.Any())
            {
                throw new Exception($"No log files found in the catalog: {dataPath}");
            }

            repository = InOutUtils.ReadDays(logFilePaths);

            var knownNames = new HashSet<string>(servers.Select(s => s.ServerName));
            var unknownServers = repository
                .Select(log => log.Server)
                .Where(name => !knownNames.Contains(name))
                .Distinct()
                .ToList();

            if (unknownServers.Any())
            {
                throw new Exception($"These servers are found in the log files, but are not found in servers.txt: " + string.Join(", ", unknownServers));
            }

        }
        /// <summary>
        /// Computes and renders inactive hours table.
        /// </summary>
        private void ExecuteInactiveHours()
        {
            LoadData(out List<Server> servers, out ServerRepository repository);

            string resultsPath = Server.MapPath("~/Results/Results.txt");
            InOutUtils.PrintInitialDataServers(servers, resultsPath);
            InOutUtils.PrintInitialDataDays(repository, resultsPath);

            List<InactiveStatus> statuses = TaskUtils.GetInactiveStatuses(servers, repository);
            statuses = TaskUtils.SortInactiveByServerAndDate(statuses);

            InOutUtils.PrintInactiveStatuses(statuses, resultsPath);
            RenderInactiveTable(statuses);
        }


        /// <summary>
        /// Finds and renders least active senders for selected date.
        /// </summary>
        /// <param name="selectedDate"></param>
        private void ExecuteLeastActiveSenders(DateTime selectedDate)
        {
            LoadData(out List<Server> servers, out ServerRepository repository);

            string resultsPath = Server.MapPath("~/Results/Results.txt");
            InOutUtils.PrintInitialDataServers(servers, resultsPath);
            InOutUtils.PrintInitialDataDays(repository, resultsPath);

            var senders = TaskUtils.GetLeastActiveSenders(repository, selectedDate);
            senders = TaskUtils.SortSendersByName(senders);

            InOutUtils.PrintLeastActiveSenders(senders, selectedDate, resultsPath);
            RenderSendersTable(senders, selectedDate);
        }

        /// <summary>
        /// Returns full path of servers.txt using DirectoryInfo.
        /// </summary>
        /// <param name="dataPath"></param>
        /// <returns></returns>
        /// <exception cref="FileNotFoundException"></exception>
        private string GetServerFilePath(string dataPath)
        {
            DirectoryInfo dir = new DirectoryInfo(dataPath);
            FileInfo serverFile = dir.GetFiles("*.txt").FirstOrDefault(f => f.Name.ToLower() == "servers.txt");

            if (serverFile == null)
            {
                throw new FileNotFoundException($"Server file 'servers.txt' not found in the catalog: {dataPath}");
            }

            return serverFile.FullName;
        }

        /// <summary>
        /// Returns all log file paths except servers.txt using DirectoryInfo.
        /// </summary>
        /// <param name="dataPath"></param>
        /// <returns></returns>
        private string[] GetLogFilePaths(string dataPath)
        {
            DirectoryInfo dir = new DirectoryInfo(dataPath);
            return dir.GetFiles("*.txt")
                .Where(f => f.Name
                .ToLower() != "servers.txt")
                .Select(f => f.FullName)
                .ToArray();
        }

        /// <summary>
        /// Fills date dropdown with all dates found in log files.
        /// </summary>
        private void PopulateDateDropDown()
        {
            try
            {
                string[] logFilePaths = GetLogFilePaths(dataPath);

                if (!logFilePaths.Any())
                {
                    DropDownListDates.Items.Add(new ListItem("(no data)", ""));
                    return;
                }

                ServerRepository repository = InOutUtils.ReadDays(logFilePaths);
                List<DateTime> dates = repository.GetAllDates();
                dates = TaskUtils.SortDateAscending(dates);

                DropDownListDates.Items.Clear();
                foreach (DateTime d in dates)
                {
                    DropDownListDates.Items.Add(new ListItem(d.ToString("yyyy-MM-dd"), d.ToString("yyyy-MM-dd")));
                }
            }
            catch (Exception ex)
            {
                DropDownListDates.Items.Add(new ListItem($"Error: {ex.Message}", ""));
            }
        }


        /// <summary>
        /// Renders and computes the Inactive table.
        /// </summary>
        /// <param name="statuses"></param>
        private void RenderInactiveTable(List<InactiveStatus> statuses)
        {
            ResultsPanel1.Visible = true;
            ResultsPanel2.Visible = false;

            Table1.Rows.Clear();

            if (!statuses.Any())
            {
                LabelResult1.Text = "Visi serveriai visomis valandomis perdavinėjo duomenis.";
                Table1.Visible = false;
                return;
            }
            Table1.GridLines = GridLines.Both;

            LabelResult1.Text = $"Rasta {statuses.Count} serverio/dienos kombinacijų su neaktyviomis valandomis:";
            Table1.Visible = true;


            TableRow headerRow = new TableRow();
            headerRow.TableSection = TableRowSection.TableHeader;

            TableHeaderCell headerCell1 = new TableHeaderCell { Text = "Serveris" };
            TableHeaderCell headerCell2 = new TableHeaderCell { Text = "Diena" };
            TableHeaderCell headerCell3 = new TableHeaderCell { Text = "Valandos" };

            headerRow.Cells.Add(headerCell1);
            headerRow.Cells.Add(headerCell2);
            headerRow.Cells.Add(headerCell3);

            Table1.Rows.Add(headerRow);

            foreach (var s in statuses)
            {
                TableRow dataRow = new TableRow();

                TableCell cellServer = new TableCell { Text = Server.HtmlEncode(s.ServerName) };
                TableCell cellDate = new TableCell { Text = s.Date.ToString("yyyy-MM-dd") };
                TableCell cellHours = new TableCell { Text = Server.HtmlEncode(s.GetHoursString()) };

                dataRow.Cells.Add(cellServer);
                dataRow.Cells.Add(cellDate);
                dataRow.Cells.Add(cellHours);

                Table1.Rows.Add(dataRow);
            }
        }
        /// <summary>
        /// Renders a table of least active senders with their mail count.
        /// </summary>
        /// <param name="senders"></param>
        /// <param name="date"></param>
        private void RenderSendersTable(List<(string Sender, int Count)> senders, DateTime date)
        {
            ResultsPanel2.Visible = true;
            ResultsPanel1.Visible = false;
            Table2.Rows.Clear();

            if (!senders.Any())
            {
                LabelResult2.Text = $"Pasirinktą dieną ({date:yyyy-MM-dd}) laiškų nerasta.";
                Table2.Visible = false;
                return;
            }

            LabelResult2.Text = $"Mažiausiai laiškų ({senders.First().Count} vnt.) " + $"{date:yyyy-MM-dd} dieną siuntę siuntėjai:";

            Table2.Visible = true;
            Table2.GridLines = GridLines.Both;

            TableRow headerRow = new TableRow();
            headerRow.TableSection = TableRowSection.TableHeader;

            TableHeaderCell headerCell1 = new TableHeaderCell { Text = "Siuntėjas" };
            TableHeaderCell headerCell2 = new TableHeaderCell { Text = "Skaičius" };

            headerRow.Cells.Add(headerCell1);
            headerRow.Cells.Add(headerCell2);


            Table2.Rows.Add(headerRow);

            foreach (var s in senders)
            {
                TableRow dataRow = new TableRow();

                TableCell cellSender = new TableCell { Text = s.Sender };
                TableCell cellCount = new TableCell { Text = s.Count.ToString() };

                dataRow.Cells.Add(cellSender);
                dataRow.Cells.Add(cellCount);

                Table2.Rows.Add(dataRow);
            }
        }
        /// <summary>
        /// Displays an error message on screen.
        /// </summary>
        /// <param name="message"></param>
        private void ShowError(string message)
        {
            string safeMessage = message.Replace("'", "\\'");
            string script = $"Swal.fire('Error', '{safeMessage}', 'error');";

            ScriptManager.RegisterStartupScript(this, this.GetType(), "Popup", script, true);

            LabelError.Text = message;
            LabelError.Visible = true;
        }
        /// <summary>
        /// Clears the error message from screen.
        /// </summary>
        private void ClearError()
        {
            LabelError.Text = string.Empty;
            LabelError.Visible = false;
        }
        /// <summary>
        /// Renders initial servers and mail log data tables on page load.
        /// </summary>
        private void RenderInitialDataServers()
        {
            try
            {
                string serverFilePath = GetServerFilePath(dataPath);
                List<Server> servers = InOutUtils.ReadServers(serverFilePath);

                TableServers.Rows.Clear();
                TableServers.GridLines = GridLines.Both;

                TableRow hdr = new TableRow { TableSection = TableRowSection.TableHeader };
                hdr.Cells.Add(new TableHeaderCell { Text = "Serverio pavadinimas" });
                hdr.Cells.Add(new TableHeaderCell { Text = "Greitis (B/s)" });
                TableServers.Rows.Add(hdr);

                foreach (Server s in servers)
                {
                    TableRow row = new TableRow();
                    row.Cells.Add(new TableCell { Text = s.ServerName });
                    row.Cells.Add(new TableCell { Text = s.Speed.ToString() });
                    TableServers.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                LabelServersInfo.Text = "Error reading servers: " + ex.Message;
                LabelServersInfo.Visible = true;
            }
        }
        private void RenderInitialDataLogs()
        {
            try
            {
                string[] logFilePaths = GetLogFilePaths(dataPath);
                ServerRepository repository = InOutUtils.ReadDays(logFilePaths);

                PlaceHolderLogs.Controls.Clear();

                foreach (ServerLog log in repository)
                {

                    Label title = new Label();
                    title.Text = $"<b>{log.DateTime:yyyy-MM-dd}, {log.Server}</b><br/>";

                    PlaceHolderLogs.Controls.Add(title);

                    Table table = new Table();
                    table.GridLines = GridLines.Both;


                    TableRow hdr = new TableRow { TableSection = TableRowSection.TableHeader };
                    hdr.Cells.Add(new TableHeaderCell { Text = "Data" });
                    hdr.Cells.Add(new TableHeaderCell { Text = "Serveris" });
                    hdr.Cells.Add(new TableHeaderCell { Text = "Laikas" });
                    hdr.Cells.Add(new TableHeaderCell { Text = "Siuntėjas" });
                    hdr.Cells.Add(new TableHeaderCell { Text = "Gavėjas" });
                    hdr.Cells.Add(new TableHeaderCell { Text = "Dydis (B)" });
                    table.Rows.Add(hdr);


                    foreach (Mail mail in log.GetMails())
                    {
                        TableRow row = new TableRow();
                        row.Cells.Add(new TableCell { Text = log.DateTime.ToString("yyyy-MM-dd") });
                        row.Cells.Add(new TableCell { Text = log.Server });
                        row.Cells.Add(new TableCell { Text = mail.Time.ToString("HH:mm:ss") });
                        row.Cells.Add(new TableCell { Text = mail.SenderAddress });
                        row.Cells.Add(new TableCell { Text = mail.ReceiverAddress });
                        row.Cells.Add(new TableCell { Text = mail.Size.ToString() });
                        table.Rows.Add(row);
                    }

                    PlaceHolderLogs.Controls.Add(table);
                    PlaceHolderLogs.Controls.Add(new LiteralControl("<br/>"));
                }

            }
            catch (Exception ex)
            {
                LabelLogsInfo.Text = "Error reading logs: " + ex.Message;
                LabelLogsInfo.Visible = true;
            }
            
        }
        
    }
}
