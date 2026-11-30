using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Lab3.Classes
{
    /// <summary>
    /// Class that contains information about the driver
    /// </summary>
    public class Driver : IEquatable<Driver>, IComparable<Driver>
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string CarNumber { get; set; }

        public Driver(string name, string lastName, string carNumber = null)
        {
            Name = name;
            LastName = lastName;
            CarNumber = carNumber;
        }
        public bool Equals(Driver other)
        {
            return this.CarNumber == other.CarNumber;
        }
        public override int GetHashCode()
        {
            return CarNumber.GetHashCode();
        }
        public int CompareTo(Driver other)
        {
            return this.LastName.CompareTo(other.LastName);
        }
        public override string ToString()
        {
            return $"| {Name, -20} | {LastName, -20} | {CarNumber, -10} |";
        }
    }
}