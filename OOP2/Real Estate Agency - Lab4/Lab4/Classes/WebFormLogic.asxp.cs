using Lab4.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Lab4
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        /// <summary>
        /// The main method that handles everything
        /// </summary>
        /// <param name="FileLocations"></param>
        private void ExecuteTask(List<string> FileLocations)
        {
            try
            {
                
                if (FileLocations == null || FileLocations.Count == 0)
                {
                    throw new Exception("No data file were found in the App_Data directory.");
                }
                AgenciesContainer agencies = InOutUtils.ReadAgencies(ResultsPath, FileLocations.ToArray());

                if (agencies.GetAllAgencies().Count == 0)
                {
                    throw new Exception("The data container is empty.");
                }

                foreach (Agency agency in agencies)
                {
                    InOutUtils.PrintToTxt(agency.GetProperties(), agency.ToString(), ResultsPath, true);
                }

                string[] popular = FindMostPopularOffer(agencies);

                InOutUtils.PrintMostPopular(agencies, popular, ResultsPath);

                List<Flat> BigFlats = TaskUtils.GetBigProperties<Flat>(agencies.RemoveDuplicates(), 90);
                TaskUtils.SortProperties(BigFlats);

                List<House> BigHouses = TaskUtils.GetBigProperties<House>(agencies.RemoveDuplicates(), 200);
                TaskUtils.SortProperties(BigHouses);

                InOutUtils.PrintToCsv(agencies.GetDuplicates(), "Dublikatai:", KartojasiPath);
                InOutUtils.PrintToCsv(BigFlats, "Butai:", DidziausiPath, true);
                InOutUtils.PrintToCsv(BigHouses, "Namai:", DidziausiPath, true);

                InOutUtils.PrintAllDistricts(agencies.GetUniqueDistricts(), MikrorajonaiPath);

                BuildAgenciesTables(agencies);
                BuildResults(agencies, BigFlats, BigHouses);
            }
            catch (Exception ex)
            {
                string cleanMessage = ex.Message.Replace("'", "").Replace("\r", "").Replace("\n", " ");

                ErrorLabel.Text = "Error occurred: " + ex.Message;
                ErrorLabel.Visible = true;

                HttpContext.Current.Response.Write($"<script>alert('Klaida: {cleanMessage}');</script>");

            }
        }
        /// <summary>
        /// Saves selected files from the file browser
        /// </summary>
        /// <param name="PostedFiles"></param>
        /// <param name="SelectedFiles"></param>
        private void PostedFileSave(List<HttpPostedFile> PostedFiles, ref List<string> SelectedFiles)
        {
            foreach (HttpPostedFile file in PostedFiles)
            {
                string fileName = Path.GetFileName(file.FileName);
                string savePath = Path.Combine(DataPath, fileName);

                file.SaveAs(savePath);
                SelectedFiles.Add(savePath);
            }
        }
        /// <summary>
        /// Deletes old csv files, and results.txt
        /// </summary>
        private void DeleteOldFiles()
        {
            string[] seniFailai = Directory.GetFiles(DataPath, "*.csv");

            foreach (string f in seniFailai)
            {
                File.Delete(f);
            }
            if (File.Exists(ResultsPath))
            {
                File.Delete(ResultsPath);
            }
        }
        /// <summary>
        /// Finds the most popular offers from agencies
        /// </summary>
        /// <param name="agencies"></param>
        /// <returns>An array of strings that </returns>
        private string[] FindMostPopularOffer(AgenciesContainer agencies)
        {
            string[] popular = new string[agencies.GetAllAgencies().Count];

            for (int i = 0; i < agencies.GetAllAgencies().Count; i++)
            {
                popular[i] = TaskUtils.GetAgencyMostPopularType(agencies.GetAllAgencies()[i]);
            }

            return popular;
        }
        /// <summary>
        /// Builds agency tables and adds them to the left panel.
        /// </summary>
        /// <param name="agencies"></param>
        private void BuildAgenciesTables(AgenciesContainer agencies)
        {
            Panel1.Controls.Clear();

            foreach (Agency agency in agencies)
            {
                Table table = new Table();
                table.GridLines = GridLines.Both;
                table.CssClass = "results-table";

                AddAgencySection(table, agency);

                Panel1.Controls.Add(table);
            }
        }
        /// <summary>
        /// Builds a single agency section (agency info, header, and data rows).
        /// </summary>
        /// <param name="table"></param>
        /// <param name="agency"></param>
        private void AddAgencySection(Table table, Agency agency)
        {
            AddAgencyRow(table, agency);
            table.Rows.Add(CreateFullHeaderRow());
            AddDataRows(table, agency.GetProperties());
        }
        /// <summary>
        /// Adds agency information row to the table.
        /// </summary>
        /// <param name="table"></param>
        /// <param name="agency"></param>
        private void AddAgencyRow(Table table, Agency agency)
        {
            TableRow row = new TableRow();
            TableCell cell = new TableCell
            {
                ColumnSpan = 10,
                Text = agency.ToString()
            };
            row.Cells.Add(cell);
            table.Rows.Add(row);
        }
        /// <summary>
        /// Creates a full table header row.
        /// </summary>
        /// <returns>Formatted header row</returns>
        private TableRow CreateFullHeaderRow()
        {
            TableRow row = new TableRow();
            row.CssClass = "col-header-row";

            string[] headers ={"Tipas","Miestas","Mikrorajonas","Gatvė","Nr.","Statyba","Metai","Plotas","Kamb","Aukštas / Šildymas"};

            foreach (string h in headers)
            {
                row.Cells.Add(new TableCell { Text = h });
            }

            return row;
        }
        /// <summary>
        /// Adds all property rows to a table.
        /// </summary>
        /// <param name="table"></param>
        /// <param name="properties"></param>
        private void AddDataRows(Table table, List<RealEstate> properties)
        {
            foreach (RealEstate re in properties)
            {
                TableRow row = BuildDataRow(re);
                if (row != null)
                    table.Rows.Add(row);
            }
        }
        /// <summary>
        /// Builds a single table row from a property object.
        /// </summary>
        /// <param name="re"></param>
        /// <returns>Table row with property data</returns>
        private TableRow BuildDataRow(RealEstate re)
        {
            List<string> values = GetValues(re);

            TableRow row = new TableRow();

            foreach (string v in values)
            {
                row.Cells.Add(new TableCell { Text = v });
            }

            return row;
        }
        /// <summary>
        /// Extracts display values from a real estate object.
        /// </summary>
        
        /// <returns>List of string values for UI display</returns>
        private List<string> GetValues(RealEstate re)
        {
            List<string> values = new List<string>();

            if (re is Flat f)
            {
                values.Add("Butas");
                values.Add(f.City);
                values.Add(f.District);
                values.Add(f.Street);
                values.Add(f.HouseNumber.ToString());
                values.Add(f.Type);
                values.Add(f.YearBuilt.ToString());
                values.Add(f.Area.ToString());
                values.Add(f.NumberOfRooms.ToString());
                values.Add(f.Floor.ToString());
            }
            else if (re is House h)
            {
                values.Add("Namas");
                values.Add(h.City);
                values.Add(h.District);
                values.Add(h.Street);
                values.Add(h.HouseNumber.ToString());
                values.Add(h.Type);
                values.Add(h.YearBuilt.ToString());
                values.Add(h.Area.ToString());
                values.Add(h.NumberOfRooms.ToString());
                values.Add(h.HeatingType);
            }

            return values;
        }
        /// <summary>
        /// Builds all result tables and adds them to the right panel.
        /// <param name="agencies"></param>
        /// <param name="flats"></param>
        /// <param name="houses"></param>
        /// </summary>
        private void BuildResults(AgenciesContainer agencies, List<Flat> flats, List<House> houses)
        {
            Panel2.Controls.Clear();

            Panel2.Controls.Add(CreateSubtitle("Populiariausias turto statybos tipas kiekvienoje agentūroje:"));
            Panel2.Controls.Add(BuildPopularTable(agencies));

            Panel2.Controls.Add(CreateSubtitle("Visi mikrorajonai:"));
            Panel2.Controls.Add(BuildDistrictTable(agencies));

            Panel2.Controls.Add(CreateSubtitle("Pasikartojantys skelbimai:"));
            Panel2.Controls.Add(BuildDuplicatesTable(agencies));

            Panel2.Controls.Add(CreateSubtitle("Didžiausi objektai:"));

            Panel2.Controls.Add(CreateSubtitle("Namai:"));
            Panel2.Controls.Add(BuildBigTable(houses));

            Panel2.Controls.Add(CreateSubtitle("Butai:"));
            Panel2.Controls.Add(BuildBigTable(flats));
        }
        /// <summary>
        /// Creates a styled subtitle label.
        /// </summary>
        /// <param name="text"></param>
        /// <returns>Label control</returns>
        private Label CreateSubtitle(string text)
        {
            return new Label
            {
                Text = text,
                CssClass = "section-subtitle"
            };
        }
        /// <summary>
        /// Builds table showing most popular property types per agency.
        /// </summary>
        /// <param name="agencies"></param>
        /// <returns>Formatted table</returns>
        private Table BuildPopularTable(AgenciesContainer agencies)
        {

            Table table = new Table();
            table.GridLines = GridLines.Both;
            table.CssClass = "results-table";

            TableRow header = new TableRow();
            header.CssClass = "col-header-row";

            header.Cells.Add(new TableCell { Text = "Agentūra" });
            header.Cells.Add(new TableCell { Text = "Tipas" });
            header.Cells.Add(new TableCell { Text = "Kiekis" });

            table.Rows.Add(header);

            string[] popular = FindMostPopularOffer(agencies);

            if (popular == null || popular.Count() == 0)
            {
                TableRow row = new TableRow();
                row.Cells.Add(new TableCell { Text = "Nera duomenu"});

                table.Rows.Add(row);
            }
            else
            {
                List<Agency> all = agencies.GetAllAgencies();

                for (int i = 0; i < all.Count; i++)
                {
                    string[] parts = popular[i].Split(';');

                    TableRow row = new TableRow();
                    row.Cells.Add(new TableCell { Text = all[i].AgencyName });
                    row.Cells.Add(new TableCell { Text = parts[0] });
                    row.Cells.Add(new TableCell { Text = parts[1] });

                    table.Rows.Add(row);
                }
            }
            return table;
        }
        /// <summary>
        /// Builds table of unique districts.
        /// </summary>
        /// <param name="agencies"></param>
        /// <returns>District table</returns>
        private Table BuildDistrictTable(AgenciesContainer agencies)
        {
            Table table = new Table();

            table.GridLines = GridLines.Both;
            table.CssClass = "results-table";
            table.Rows.Add(new TableRow
            {
                CssClass = "col-header-row",
                Cells =
                {
                new TableCell { Text = "Mikrorajonas" }
                }
            });

            foreach (string d in agencies.GetUniqueDistricts())
            {
                TableRow row = new TableRow();
                row.Cells.Add(new TableCell { Text = d });
                table.Rows.Add(row);
            }

            return table;
        }
        /// <summary>
        /// Builds table of duplicate properties.
        /// </summary>
        /// <param name="agencies"></param>
        /// <returns>Duplicates table</returns>
        private Table BuildDuplicatesTable(AgenciesContainer agencies)
        {
            Table table = new Table();
            table.GridLines = GridLines.Both;
            table.CssClass = "results-table";

            table.Rows.Add(CreateFullHeaderRow());

            List<RealEstate> duplicates = agencies.GetDuplicates();

            if (duplicates == null || duplicates.Count == 0)
            {
                TableRow row = new TableRow();
                row.Cells.Add(new TableCell { Text = "Nera duomenu" });

                table.Rows.Add(row);
            }
            else
            {
                for (int i = 0; i < duplicates.Count; i++)
                {
                    TableRow row = BuildDataRow(duplicates[i]);
                    if (row != null)
                    {
                        table.Rows.Add(row);
                    }
                }
            }
            return table;
        }
        /// <summary>
        /// Builds table of biggest properties (generic type).
        /// </summary>
        /// <param name="data"></param>
        /// <returns>Sorted table</returns>
        private Table BuildBigTable<T>(List<T> data) where T : RealEstate
        {
            Table table = new Table();
            table.GridLines = GridLines.Both;
            table.CssClass = "results-table";

            table.Rows.Add(CreateFullHeaderRow());

            if (data == null || data.Count == 0)
            {
                TableRow row = new TableRow();
                row.Cells.Add(new TableCell { Text = "Nera duomenu" });

                table.Rows.Add(row);
            }
            else
            {
                foreach (T item in data)
                {
                    TableRow row = BuildDataRow(item);
                    if (row != null)
                        table.Rows.Add(row);
                }
            }
            return table;
        }
    }
}