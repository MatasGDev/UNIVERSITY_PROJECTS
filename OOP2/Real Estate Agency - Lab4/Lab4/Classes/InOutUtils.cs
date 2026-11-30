using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Lab4.Classes
{
    /// <summary>
    /// Handles file input/output operations for agencies and real estate data.
    /// </summary>
    public static class InOutUtils
    {
        /// <summary>
        /// Reads all agencies from given file paths.
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="filePaths"></param>
        /// <returns></returns>
        public static AgenciesContainer ReadAgencies(string fileName, string[] filePaths)
        {
            AgenciesContainer agencies = new AgenciesContainer();

            foreach (string file in filePaths)
            {
                if (Path.GetFileName(file).Equals("Results.txt", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                Agency newAgency = ReadAgency(file);
                agencies.Add(newAgency);
          
            }
            return agencies;
        }
        /// <summary>
        /// Reads a single agency from file.
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        private static Agency ReadAgency(string fileName)
        {
            if (!File.Exists(fileName))
            {
                throw new Exception("File not found");
            }

            using (StreamReader reader  = new StreamReader(fileName))
            {
                
                string AgencyName = reader.ReadLine();
                string Address = reader.ReadLine();
                string Phone = reader.ReadLine();

                if (string.IsNullOrWhiteSpace(AgencyName) || string.IsNullOrWhiteSpace(Address) || string.IsNullOrWhiteSpace(Phone))
                {
                    throw new FormatException($"File {Path.GetFileName(fileName)} is empty.");
                }

                string line;
                List<RealEstate> properties = new List<RealEstate>();

                int lineCount = 1;

                while((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(';');

                    string type = parts[0].Trim().ToLower();

                   
                    if (type == "butas")
                    {
                        properties.Add(new Flat(line, lineCount, fileName));
                        lineCount++;
                    }
                    else if (type == "namas")
                    {
                        properties.Add(new House(line, lineCount, fileName));
                        lineCount++;
                    }
                    else
                    {
                        throw new FormatException($"Invalid property type: {parts[0]}, in file({fileName}), in line ({lineCount}) ");
                    }
                        
                }
                return new Agency(AgencyName, Address, Phone, properties);
            }

        }
        /// <summary>
        /// Writes data to text file.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="title"></param>
        /// <param name="filePath"></param>
        /// <param name="append"></param>
        public static void PrintToTxt<T>(IEnumerable<T> source, string title, string filePath, bool append = true) where T : IPrintable
        {
            using (StreamWriter writer = new StreamWriter(filePath, append, Encoding.UTF8))
            {
                writer.WriteLine(title);

                string separator = new string('-', 127);
                bool headersWritten = false;

                foreach (T item in source)
                {
                    if (!headersWritten)
                    {
                        writer.WriteLine(separator);
                        writer.WriteLine($"| {"Tipas",-7} | {"Miestas",-12} | {"Mikrorajonas",-12} | {"Gatvė",-15} | {"Nr",4} | {"Statyba",-8} | {"Metai",5} | {"Plotas",8} | {"Kambariai",9} | {"Šildymas/Aukštas",-15} |");
                        writer.WriteLine(separator);
                        headersWritten = true;
                    }
                    writer.WriteLine(item.ToRow());
                }

                if (headersWritten)
                    writer.WriteLine(separator);

                writer.WriteLine();
            }
        }
        /// <summary>
        /// Writes objects to CSV file.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="title"></param>
        /// <param name="filePath"></param>
        /// <param name="append"></param>
        public static void PrintToCsv<T>(IEnumerable<T> source, string title, string filePath, bool append = false) where T : RealEstate
        {
            using (StreamWriter writer = new StreamWriter(filePath, append, Encoding.UTF8))
            {
                writer.WriteLine(title);

                writer.WriteLine($"{"Tipas"},{"Miestas"},{"Mikrorajonas"},{"Gatve"},{"NamoNr"},{"Statyba"},{"Metai"},{"Plotas"},{"Kambariai"},{"Sildymas_Aukstas"}");

                if(source == null || source.Count() == 0)
                {
                    writer.WriteLine("Nera duomenu");
                }
                foreach (T item in source)
                {
                    writer.WriteLine(item.ToCsvRow());
                }
            }
        }
        /// <summary>
        /// Writes all districts to file.
        /// </summary>
        /// <param name="districts"></param>
        /// <param name="filePath"></param>
        public static void PrintAllDistricts(List<string> districts, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.WriteLine("Visi mikrorajonai:");

                foreach (string district in districts)
                {
                    writer.WriteLine(district);
                }
                
                writer.WriteLine();
            }
        }
        /// <summary>
        /// Writes most popular property types.
        /// </summary>
        /// <param name="agencies"></param>
        /// <param name="popular"></param>
        /// <param name="filePath"></param>
        public static void PrintMostPopular(AgenciesContainer agencies, string[] popular, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, true, Encoding.UTF8))
            {
                string separator = new string('-', 50);
                writer.WriteLine("Populiariausias turto statybos tipas kiekvienoje agentūroje:");
                writer.WriteLine(separator);
                writer.WriteLine($"| {"Agentūra",-25} | {"Statyba",-8} | {"Kiekis",6} |");
                writer.WriteLine(separator);

                List<Agency> all = agencies.GetAllAgencies();
                for (int i = 0; i < all.Count; i++)
                {
                    string[] parts = popular[i].Split(';');
                    writer.WriteLine($"| {all[i].AgencyName,-25} | {parts[0],-8} | {parts[1],6} |");
                }

                writer.WriteLine(separator);
                writer.WriteLine();
            }
        }

    }
}