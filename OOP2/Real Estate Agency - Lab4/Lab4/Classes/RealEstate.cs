using System;
using System.Collections.Generic;
using System.Diagnostics.PerformanceData;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services.Description;
namespace Lab4.Classes
{
    /// <summary>
    /// Base abstract class for real estate objects.
    /// Implements printing and comparison functionality.
    /// </summary>
    public abstract class RealEstate : IPrintable, IComparable<RealEstate>
    {
        public string City { get; set; }
        public string District { get; set; }
        public string Street { get; set; }
        public int HouseNumber { get; set; }
        public string Type { get; set; }
        public int YearBuilt { get; set; }
        public double Area { get; set; }
        public int NumberOfRooms { get; set; }

        public RealEstate() { }

        public RealEstate(string data, int dataCount, string fileName)
        {
            SetData(data, dataCount, fileName);
        }
        /// <summary>
        /// Parses input string and sets property values.
        /// </summary>
        public abstract void SetData(string data, int dataCount, string fileName);

        /// <summary>
        /// Returns formatted string representation of object.
        /// </summary>
        /// <returns>Formatted row string.</returns>
        public override string ToString()
        {
            return $"| {City,-12} | {District,-12} | {Street,-15} | {HouseNumber,4} | {Type,-8} | {YearBuilt,5} | {Area,8} | {NumberOfRooms,9} |";
        }
        /// <summary>
        /// Returns printable row format.
        /// </summary>
        /// <returns>Row string.</returns>
        public virtual string ToRow()
        {
            return ToString();
        }
        /// <summary>
        /// Converts object to CSV format row.
        /// </summary>
        /// <returns>CSV formatted string.</returns>
        public virtual string ToCsvRow()
        {
            return $"{GetType().Name},{City},{District},{Street},{HouseNumber},{Type},{YearBuilt},{Area:F2},{NumberOfRooms}";
        }
        /// <summary>
        /// Compares real estate objects by area.
        /// </summary>
        /// <returns>Comparison result.</returns>
        public int CompareTo(RealEstate other)
        {
            return Area.CompareTo(other.Area);
        }

    }
}