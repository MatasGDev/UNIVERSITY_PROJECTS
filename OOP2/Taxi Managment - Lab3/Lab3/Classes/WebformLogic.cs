using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using Lab3.Classes;

namespace Lab3
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        /// <summary>
        /// Executes the task
        /// </summary>
        private void ExecuteTask()
        {
            MyLinkedList<Taxi> validatedList = ReadAndValidate(int.Parse(TextBoxMin.Text), int.Parse(TextBoxMax.Text), driverFilePath, carFilePath);
            if (validatedList != null)
            {
                Outputs(validatedList, NoDupes(validatedList));
                BuildTables(validatedList, NoDupes(validatedList));
                BuildInitialTables(driverFilePath, carFilePath);
                MostMiles(validatedList);
            }
        }
        
        /// <summary>
        /// Reads the files and validates if the age is in the interval, and gives a linkedList
        /// </summary>
        /// <param name="m1"></param>
        /// <param name="m2"></param>
        /// <param name="driverFilePath"></param>
        /// <param name="carFilePath"></param>
        /// <returns>Linked List</returns>
        private MyLinkedList<Taxi> ReadAndValidate(int m1, int m2, string driverFilePath, string carFilePath)
        {

            MyLinkedList<Taxi> linkedList = InOutUtils.ValidatedTaxies(driverFilePath, carFilePath, m1, m2);

            linkedList.Sort();
            return linkedList;
        }
        /// <summary>
        /// Returns a linkedList that only has unique manufacturers
        /// </summary>
        /// <param name="linkedList"></param>
        /// <returns>Linked List</returns>
        private MyLinkedList<Taxi> NoDupes(MyLinkedList<Taxi> linkedList)
        {
            MyLinkedList<Taxi> NoDuplicatedList = linkedList.Clone();
            NoDuplicatedList.RemoveDuplicates();
            NoDuplicatedList.Sort();

            return NoDuplicatedList;
        }
        /// <summary>
        /// Writes all of the info into a txt file
        /// </summary>
        /// <param name="linkedList"></param>
        private void Outputs(MyLinkedList<Taxi> linkedList, MyLinkedList<Taxi> noDupes)
        {
            MyLinkedList<Driver> initialDrivers = InOutUtils.ReadDriverInfo(driverFilePath);
            MyLinkedList<Car> initialCars = InOutUtils.ReadCarInfo(carFilePath);

            string ResultsHeader = $"| {"Gamintojas",-20} | {"Modelis",-20} | {"Car Number",-10} | {"Vardas",-15} | {"Pavardė",-20} |";
            string DriverHeader = $"| {"Vardas",-20} | {"Pavardė",-20} | {"Car Number",-10} |";
            string CarHeader = $"| {"Gamintojas",-15} | {"Modelis",-15} | {"Car Number",-10} | {"Data",-12} | {"Rida",10} |";
            

            InOutUtils.WriteToTxt(initialDrivers, OutputFile, DriverHeader, "Pradiniai duomenys:");
            InOutUtils.WriteToTxt(initialCars, OutputFile, CarHeader);
            InOutUtils.WriteToTxt(linkedList, OutputFile, ResultsHeader, "Pakeisti duomenys:");
            InOutUtils.WriteToTxt(noDupes, OutputFile, ResultsHeader);
            
            InOutUtils.WriteMostDrivenCar(OutputFile, linkedList);
        }

        /// <summary>
        /// Finds the car with the most miles per year, and outputs it in the web
        /// </summary>
        /// <param name="validatedList"></param>
        private void MostMiles(MyLinkedList<Taxi> validatedList)
        {
            string mostUsedInfo = TaskUtils.MostDrivenCarThisYear(validatedList, false);
            Label8.Text = mostUsedInfo;
            Label8.Visible = true;
        }
        private void BuildInitialTables(string driverFilePath, string carFilePath)
        {
            MyLinkedList<Driver> drivers = InOutUtils.ReadDriverInfo(driverFilePath);
            MyLinkedList<Car> cars = InOutUtils.ReadCarInfo(carFilePath);

            Table1.Rows.Clear();
            Table2.Rows.Clear();

            BuildDriverTable(Table1, drivers);
            BuildCarTable(Table2, cars);
        }
        private void BuildTables(MyLinkedList<Taxi> linkedList, MyLinkedList<Taxi> noDupes)
        {
            TableNormal.Rows.Clear();
            TableNoDuplicated.Rows.Clear();

            BuildTaxiTable(TableNormal, linkedList);
            BuildTaxiTable(TableNoDuplicated, noDupes);
        }
        private void BuildTaxiTable(Table table, MyLinkedList<Taxi> list)
        {
            foreach (Taxi taxi in list)
            {
                TableRow row = new TableRow();

                row.Cells.Add(new TableCell { Text = taxi.CarInfo().Manufacturer });
                row.Cells.Add(new TableCell { Text = taxi.CarInfo().Model });
                row.Cells.Add(new TableCell { Text = taxi.CarInfo().CarNumber });
                row.Cells.Add(new TableCell { Text = taxi.DriverInfo().Name });
                row.Cells.Add(new TableCell { Text = taxi.DriverInfo().LastName });

                table.Rows.Add(row);
            }
        }
        private void BuildDriverTable(Table table, MyLinkedList<Driver> drivers)
        {
            foreach (Driver d in drivers)
            {
                TableRow row = new TableRow();

                row.Cells.Add(new TableCell { Text = d.Name });
                row.Cells.Add(new TableCell { Text = d.LastName });
                row.Cells.Add(new TableCell { Text = d.CarNumber });

                table.Rows.Add(row);
            }
        }
        private void BuildCarTable(Table table, MyLinkedList<Car> cars)
        {
            foreach (Car c in cars)
            {
                TableRow row = new TableRow();

                row.Cells.Add(new TableCell { Text = c.Manufacturer });
                row.Cells.Add(new TableCell { Text = c.Model });
                row.Cells.Add(new TableCell { Text = c.CarNumber });
                row.Cells.Add(new TableCell { Text = c.Age.ToString() });
                row.Cells.Add(new TableCell { Text = c.Mileage.ToString() });

                table.Rows.Add(row);
            }
        }
    }

}