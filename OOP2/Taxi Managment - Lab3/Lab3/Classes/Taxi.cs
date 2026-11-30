using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;

namespace Lab3.Classes
{
    /// <summary>
    /// A class that contains driver information and car information
    /// </summary>
    public class Taxi : IEquatable<Taxi>, IComparable<Taxi>, ICloneable
    {
        private Car car;
        private Driver driver;
     
        public Taxi(Car Car, Driver Driver)
        {
            car = Car;
            driver = Driver;
        }
        /// <summary>
        /// Returns a copy of the driver's info
        /// </summary>
        /// <returns>Driver object</returns>
        public Driver DriverInfo()
        {
            return new Driver(this.driver.Name, this.driver.LastName, this.driver.CarNumber);
        }
        /// <summary>
        /// ICloneable
        /// </summary>
        /// <returns>Deep copy</returns>
        public object Clone()
        {
            return new Taxi(this.car, this.driver);
        }
        /// <summary>
        /// Returns a copy of the car's info
        /// </summary>
        /// <returns>Car information</returns>
        public Car CarInfo()
        {
            return new Car(this.car.Manufacturer, this.car.Model, this.car.Age, this.car.CarNumber, this.car.Mileage);
        }
        public override string ToString()
        {
            return $"| {car.Manufacturer,-20} | {car.Model, -20} | {car.CarNumber, -10} | {driver.Name, -15} | {driver.LastName, -20} |";
        }
        /// <summary>
        /// Equals method to check if taxies have the same manufacturer
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(Taxi other)
        {
            return car.Manufacturer == other.car.Manufacturer;
        }
        /// <summary>
        /// Compares manufacturers and models
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public int CompareTo(Taxi other)
        {
            int compare = car.Manufacturer.CompareTo(other.car.Manufacturer);
            if(compare != 0)
            {
                return compare;
            }
            return car.Model.CompareTo(other.car.Model);

        }

        public override int GetHashCode()
        {
            return car.CarNumber.GetHashCode();
        }
    }
}