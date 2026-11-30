# Taxi Fleet Management – Driver & Vehicle Analysis

An ASP.NET Web Forms application built in C# designed to analyze taxi company fleet and driver data. The system links drivers with their
assigned vehicles, filters records by vehicle age, removes duplicate manufacturers, and identifies the most intensively utilized vehicle and its driver.

---

## Problem Overview

Managing a taxi fleet requires tracking vehicle age, annual mileage, and driver assignments across separate data sources. This application reads driver and vehicle
records from uploaded text files, correlates them by license plate number, performs age-based filtering and sorting using a custom generic linked list, and displays
the results in the web interface while exporting a detailed report to "Results.txt".

### Dataset Attributes

The application accepts two semicolon-delimited (`;`) text files via the web interface:

1. **Drivers File (`U18a.txt`)**
   - **Name** (`string`)
   - **LastName** (`string`)
   - **CarNumber** (`string`)

2. **Vehicles File (`U18b.txt`)**
   - **Manufacturer** (`string`)
   - **Model** (`string`)
   - **CarNumber** (`string`)
   - **Age** (`DateTime`)
   - **Mileage** (thousand km/year, `int`)

---

## Program Functionality

1. **Relational Data Matching & Age Filtering:** Matches drivers with their vehicles by license plate number (`CarNumber`) and selects vehicles whose calculated age falls within the inclusive user-defined interval $[m_1, m_2]$ (in years).
2. **Custom Generic Sorting:** Sorts the filtered fleet records using `MyLinkedList<T>.Sort()`, comparing objects first by **Manufacturer** and then by **Model** via `Taxi.CompareTo(Taxi other)`.
3. **Duplicate Manufacturer Removal:** Clones the filtered list (`Clone()`) and removes duplicate manufacturers (`RemoveDuplicates()` using `Taxi.Equals(Taxi other)`) to produce a list of unique manufacturers.
4. **Peak Utilization Finder:** Evaluates the filtered fleet to find the maximum annual mileage (`GetMaxMileage`) and outputs the corresponding manufacturer(s) and driver(s) for both the web interface and text report.
5. **Report Export:** Writes initial datasets (drivers and vehicles), filtered records, deduplicated manufacturer records, and peak utilization results to `App_Data/Results.txt` using generic `InOutUtils.WriteToTxt<T>`.

---

## Key Concepts & What I Learned

Building this project (Lab 3 – Generic Classes and Unit Testing) helped me apply core object-oriented design and data structure concepts in C#:

- **Generic Linked List (`MyLinkedList<T>`):** Replaced separate single-purpose lists with one reusable generic singly linked list constrained by `where T : IComparable<T>, IEquatable<T>`, supporting `Append`, `Clone`, `RemoveDuplicates`, `Sort`, and manual/iterator traversal (`Begin`, `Next`, `Exist`, `Get`, `GetEnumerator`).
- **Standard .NET Interfaces & Encapsulation:**
  - Implemented `IEnumerable<T>` and `IEnumerator<T>` (`yield return`) so custom linked lists work seamlessly with `foreach` loops.
  - Implemented `IComparable<T>` and `IEquatable<T>` across domain classes (`Taxi`, `Car`, `Driver`) to decouple sorting and equality rules from collection logic.
  - Implemented `ICloneable` on `Taxi` and defensive copying methods (`CarInfo()`, `DriverInfo()`) to prevent unintended state mutation.
- **Unit Testing (`MSTest`):** Created `MyLinkedListTest.cs` to verify core linked list behavior and edge cases, including empty lists, single-element lists, duplicate removal scenarios, pointer navigation, and sorting across `Taxi`, `int`, and `string` types.
- **ASP.NET Web Forms Integration & Validation:** Combined `RequiredFieldValidator` and `RangeValidator` controls with server-side file and interval checks ($m_1 < m_2$), dynamic `Table` rendering, and formatted text file output.

---

## Project Structure

- `Classes/MyLinkedList.cs` – Custom generic singly linked list (`IEnumerable<T>`) with sorting, deduplication, cloning, and cursor methods.
- `Classes/Taxi.cs`, `Car.cs`, `Driver.cs` – Domain models implementing `IComparable<T>`, `IEquatable<T>`, and (for `Taxi`) `ICloneable`.
- `Classes/TaskUtils.cs` – Age validation (`ValidateAge`) and most-driven vehicle calculation and formatting logic.
- `Classes/InOutUtils.cs` – File readers (`ReadDriverInfo`, `ReadCarInfo`), fleet matching (`ValidatedTaxies`), and generic text export (`WriteToTxt<T>`).
- `WebForm1.aspx`, `WebForm1.aspx.cs`, `WebformLogic.cs` – Web UI layout, input validation, table builders, and report orchestration.
- `Lab3.Tests/MyLinkedListTest.cs` – MSTest unit tests for `MyLinkedList<T>`.

---

## How to Run

1. Open the solution in **Visual Studio**.
2. Set the web project (`Lab3`) as the **Startup Project** and run it (`Ctrl + F5`).
3. In the browser:
   - Select the driver file (e.g., `U18a.txt`) and car file (e.g., `U18b.txt`).
   - Enter the age range (`Nuo` and `Iki`, from `0` to `100`).
   - Click **Ieškoti** to display the tables on the page and generate `App_Data/Results.txt`.