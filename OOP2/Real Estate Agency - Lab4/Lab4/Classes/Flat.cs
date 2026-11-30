using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace Lab4.Classes
{
    /// <summary>
    /// Represents a flat real estate object.
    /// </summary>
    public class Flat : RealEstate, IEquatable<Flat>, IComparable<Flat>
    {
        public int Floor { get; set; }
       
        public Flat()
        {
        }
        public Flat(string data, int dataCount, string fileName) : base(data, dataCount, fileName)
        {
        }
        /// <summary>
        /// Parses flat data from input string.
        /// </summary>
        /// <param name="data"></param>
        public override void SetData(string data, int dataCount, string fileName)
        {
            if (string.IsNullOrWhiteSpace(data))
            {
                throw new Exception($"Input data line is null or empty. In file ( {fileName} ). In line ( {dataCount} ) ");
            }

            string[] parts = Regex.Split(data, ";");

            if (parts.Length < 10)
            {
                throw new Exception($"Data row is incomplete. Expected 10 fields, but found {parts.Length}. In file ( {fileName} ). In line ( {dataCount} )");
            }

            City = parts[1];
            if (string.IsNullOrEmpty(City))
            {
                throw new Exception($"City field is missing. In file ( {fileName} ). In line ( {dataCount} )");
            }

            District = parts[2];
            if (string.IsNullOrEmpty(District))
            {
                throw new Exception($"District field is missing. In file ( {fileName} ). In line ( {dataCount} )");
            }

            Street = parts[3];
            if (string.IsNullOrEmpty(Street))
            {
                throw new Exception($"Street field is missing. In file ( {fileName} ). In line ( {dataCount} )");
            }

            if (!int.TryParse(parts[4], out int houseNo))
            {
                throw new Exception($"Invalid house number: '{parts[4]}'. In file ( {fileName} ). In line ( {dataCount} )");
            }
            HouseNumber = houseNo;

            Type = parts[5];
            if (string.IsNullOrEmpty(Type))
            {
                throw new Exception($"Building type field is missing. In file ( {fileName} ). In line ( {dataCount} )");
            }

            if (!int.TryParse(parts[6], out int year))
            {
                throw new Exception($"Invalid year format: '{parts[6]}'. In file ( {fileName} ). In line ( {dataCount} )");
            }
            YearBuilt = year;

            if (!double.TryParse(parts[7], out double area))
            {
                throw new Exception($"Invalid area format: '{parts[7]}'. In file ( {fileName} ). In line ( {dataCount} )");
            }
            if (area <= 0)
            {
                throw new Exception($"Property area must be a positive number. In file ( {fileName} ). In line ( {dataCount} )");
            }
            Area = area;

            if (!int.TryParse(parts[8], out int rooms))
            {
                throw new Exception($"Invalid number of rooms: '{parts[8]}'. In file ( {fileName} ). In line ( {dataCount} )");
            }
            NumberOfRooms = rooms;

            if (!int.TryParse(parts[9], out int floor))
            {
                throw new Exception($"Invalid floor format: '{parts[9]}'. In file (  {fileName}  ). In line (  {dataCount}  )");
            }
            Floor = floor;
        }
        /// <summary>
        /// Compares flats by area, then floor.
        /// </summary>
        /// <param name="other"></param>
        /// <returns>Result</returns>
        public int CompareTo(Flat other)
        {
            int compare = this.Area.CompareTo(other.Area);

            if (compare != 0)
            {
                return compare;
            }

            return this.Floor.CompareTo(other.Floor);
        }
        public override bool Equals(object obj)
        {
            return Equals(obj as Flat);
        }
        public bool Equals(Flat other)
        {
            if (other == null)
                return false;

            if (this.GetType() != other.GetType())
            {
                return false;
            }
            
            return this.City == other.City &&
            this.Street == other.Street &&
            this.HouseNumber == other.HouseNumber &&
            this.Area == other.Area &&
            this.Floor == other.Floor;
        }
        public override int GetHashCode()
        {
            return (City, Street, HouseNumber, Area, Floor).GetHashCode();
        }
        /// <summary>
        /// Returns formatted string representation.
        /// </summary>
        /// <returns>Formated string</returns>
        public override string ToString()
        {
            return $"| {"Butas",-8}{base.ToString()} {Floor,16} |";
        }
        /// <summary>
        /// Returns CSV formatted row.
        /// </summary>
        /// <returns>Formated string</returns>
        public override string ToCsvRow()
        {
            return base.ToCsvRow() + $",{Floor}";
        }
    }
}