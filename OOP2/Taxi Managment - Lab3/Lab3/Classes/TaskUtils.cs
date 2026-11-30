using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

namespace Lab3.Classes
{
    /// <summary>
    /// Static utility class
    /// </summary>
    public static class TaskUtils
    {
        /// <summary>
        /// Validates if the age is between the given parameters (inclusive).
        /// </summary>
        public static bool ValidateAge(DateTime date, int m1, int m2)
        {
            DateTime currentTime = DateTime.Now;

            int age = currentTime.Year - date.Year;
            if (currentTime.Date < date.AddYears(age))
            {
                age--;
            }

            return age >= m1 && age <= m2;
        }

        /// <summary>
        /// Finds the car(s) driven the most this year and returns info as a single string.
        /// </summary>
        public static string MostDrivenCarThisYear(IEnumerable<Taxi> linkedList, bool backEnd)
        {
            if (linkedList == null)
            {
                return "Nėra duomenų.";
            }

            bool isEmpty = true;
            foreach (Taxi t in linkedList)
            {
                isEmpty = false; 
                break; 
            }

            if (isEmpty)
            {
                return "Nėra duomenų.";
            }

            int maxMileage = GetMaxMileage(linkedList);

            if (maxMileage <= 0)
            {
                return "Nepavyko rasti intensyviausiai naudojamo automobilio.";
            }
                
            MyLinkedList<Car> cars = GetCarsByMileage(linkedList, maxMileage);
            MyLinkedList<Driver> drivers = GetDriversByMileage(linkedList, maxMileage);
            MyLinkedList<Taxi> taxies = GetTaxiesByMileage(drivers, cars);

            if (taxies == null)
            {
                return "Nepavyko rasti intensyviausiai naudojamo automobilio.";
            }

            return FormatResult(taxies, backEnd);
        }
        /// <summary>
        /// Returns the highest mileage value among all taxies in the list.
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private static int GetMaxMileage(IEnumerable<Taxi> list)
        {
            int maxMileage = -1;

            foreach (Taxi taxi in list)
            {
                int mileage = taxi.CarInfo().Mileage;
                if (mileage > maxMileage)
                    maxMileage = mileage;
            }

            return maxMileage;
        }
        /// <summary>
        /// Returns a linked list of cars whose mileage matches the given value.
        /// </summary>
        /// <param name="list"></param>
        /// <param name="mileage"></param>
        /// <returns></returns>
        private static MyLinkedList<Car> GetCarsByMileage(IEnumerable<Taxi> list, int mileage)
        {
            MyLinkedList<Car> cars = new MyLinkedList<Car>();

            foreach (Taxi taxi in list)
            {
                if (taxi.CarInfo().Mileage == mileage)
                    cars.Append(taxi.CarInfo());
            }

            return cars;
        }
        /// <summary>
        /// Returns a linked list of drivers whose car mileage matches the given value.
        /// </summary>
        /// <param name="list"></param>
        /// <param name="mileage"></param>
        /// <returns></returns>
        private static MyLinkedList<Driver> GetDriversByMileage(IEnumerable<Taxi> list, int mileage)
        {
            MyLinkedList<Driver> drivers = new MyLinkedList<Driver>();

            foreach (Taxi taxi in list)
            {
                if (taxi.CarInfo().Mileage == mileage)
                    drivers.Append(taxi.DriverInfo());
            }

            return drivers;
        }
        /// <summary>
        /// Combines parallel driver and car lists into a linked list of taxies
        /// </summary>
        /// <param name="drivers"></param>
        /// <param name="cars"></param>
        /// <returns></returns>
        private static MyLinkedList<Taxi> GetTaxiesByMileage(MyLinkedList<Driver> drivers, MyLinkedList<Car> cars)
        {
            MyLinkedList<Taxi> result = new MyLinkedList<Taxi>();

            drivers.Begin();
            cars.Begin();

            while (drivers.Exist() && cars.Exist())
            {
                result.Append(new Taxi(cars.Get(), drivers.Get()));
                drivers.Next();
                cars.Next();
            }

            return result;
        }
        /// <summary>
        /// Formats the taxi list into a readable string with manufacturer and driver name
        /// </summary>
        /// <param name="taxies"></param>
        /// <param name="backEnd"></param>
        /// <returns></returns>
        private static string FormatResult(MyLinkedList<Taxi> taxies, bool backEnd)
        {
            StringBuilder sb = new StringBuilder();
            string separator = backEnd ? Environment.NewLine : "<br />";

            foreach (Taxi taxi in taxies)
            {
                string line = $"| {taxi.CarInfo().Manufacturer,-15} | {taxi.DriverInfo().Name,-15} | {taxi.DriverInfo().LastName,-20} |";
                                           
                if (sb.Length > 0) sb.Append(separator);

                sb.Append(line);
            }

            return sb.ToString();
        }
        
    }
}