using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Lab3.Classes
{
    /// <summary>
    /// Class that contains information about the car
    /// </summary>
    public class Car : IEquatable<Car>, IComparable<Car>
    {
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public DateTime Age { get; set; }
        public string CarNumber { get; set; }
        public int Mileage { get; set; }

        public Car(string manufacturer, string model, DateTime age, string carNumber, int mileage)
        {
            Manufacturer = manufacturer;
            Model = model;
            Age = age;
            CarNumber = carNumber;
            Mileage = mileage;
        }

        public bool Equals(Car other)
        {
            return this.CarNumber == other.CarNumber;
        }
        public override int GetHashCode()
        {
            return CarNumber.GetHashCode();
        }
        public int CompareTo(Car other)
        {
            return this.Mileage.CompareTo(other.Mileage);
        }

        public override string ToString()
        {
            return $"| {Manufacturer, -15} | {Model, -15} | {CarNumber, -10} | {Age.ToString("yyyy-MM-dd"), -12} | {Mileage, 10} |";
        }
    }
}