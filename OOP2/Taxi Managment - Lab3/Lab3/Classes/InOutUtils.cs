using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;

namespace Lab3.Classes
{
    /// <summary>
    /// A static class that handles all the work that involves reading or writing files
    /// </summary>
    public static class InOutUtils
    {
        /// <summary>
        /// Reads both file paths and returns a linked list of validated taxis
        /// whose car age falls within [m1, m2].
        /// </summary>
        public static MyLinkedList<Taxi> ValidatedTaxies(string driverFilePath, string carFilePath, int m1, int m2)
        {
            MyLinkedList<Taxi> linkedList = new MyLinkedList<Taxi>();

            MyLinkedList<Driver> drivers = ReadDriverInfo(driverFilePath);
            MyLinkedList<Car> cars = ReadCarInfo(carFilePath);

            foreach (Driver driver in drivers)
            {
                foreach (Car car in cars)
                {
                    if (driver.CarNumber == car.CarNumber && TaskUtils.ValidateAge(car.Age, m1, m2))
                    {
                        linkedList.Append(new Taxi(car, driver));
                    }
                }
            }

            return linkedList;
        }

        /// <summary>
        /// Writes all of the information of the linked list into a txt file.
        /// </summary>
        public static void WriteToTxt<T>(IEnumerable<T> obj, string resultFilePath, string header, string sectionTitle = "") where T : class
        {
            using (StreamWriter writer = new StreamWriter(resultFilePath, true, Encoding.UTF8))
            {
                writer.WriteLine();
                if (!string.IsNullOrEmpty(sectionTitle))
                {
                    writer.WriteLine(sectionTitle);
                }
                writer.WriteLine(new string('-', header.Length));
                writer.WriteLine(header);
                writer.WriteLine(new string('-', header.Length));
                if (obj != null)
                {
                    bool hasData = false;

                    foreach (T item in obj)
                    {
                        writer.WriteLine(item.ToString());
                        hasData = true;
                    }

                    if (!hasData)
                    {
                        writer.WriteLine("Nėra duomenų");
                    }
                }
                else
                {
                    writer.WriteLine("Nėra duomenų");
                }
                writer.WriteLine(new string('-', header.Length));
            }
        }
        /// <summary>
        /// Writes the most driven car information to a txt file.
        /// </summary>
        public static void WriteMostDrivenCar(string filePath, IEnumerable<Taxi> linkedList)
        {
            using (StreamWriter writer = new StreamWriter(filePath, true, Encoding.UTF8))
            {
                writer.WriteLine();
                writer.WriteLine("Most driven car:");
                writer.WriteLine(new string('-', 60));
                writer.WriteLine(TaskUtils.MostDrivenCarThisYear(linkedList, true));
                writer.WriteLine(new string('-', 60));
            }
        }

        /// <summary>
        /// Reads driver information from a semicolon-delimited file.
        /// </summary>
        public static MyLinkedList<Driver> ReadDriverInfo(string filePath)
        {
            MyLinkedList<Driver> drivers = new MyLinkedList<Driver>();

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(';');

                    if (parts.Length != 3)
                        continue;

                    drivers.Append(new Driver(parts[0], parts[1], parts[2]));
                }
            }

            return drivers;
        }

        /// <summary>
        /// Reads car information from a semicolon-delimited file.
        /// </summary>
        public static MyLinkedList<Car> ReadCarInfo(string filePath)
        {
            MyLinkedList<Car> cars = new MyLinkedList<Car>();

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(';');

                    if (parts.Length != 5)
                    {
                        continue;
                    }
                    if (!DateTime.TryParse(parts[3], out DateTime date))
                    {
                        continue;
                    }

                    if (!int.TryParse(parts[4], out int mileage))
                    {
                        continue;
                    }
                    cars.Append(new Car(parts[0], parts[1], date, parts[2], mileage));
                }
            }

            return cars;
        }
    }
}