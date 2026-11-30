# Mail Server Traffic – Inactive Hours & Sender Activity Analysis

An ASP.NET Web Forms application built in C# using declarative programming (LINQ) to analyze daily email transfer logs across multiple mail servers. The system calculates message transmission durations based on server bandwidth, identifies completely idle hours per server and day, determines the least active email senders on a selected date, and exports formatted reports to `Results.txt`.

---

## Problem Overview

Monitoring mail server utilization requires combining server connection speeds with daily transmission logs to find idle periods and analyze sender volume. This application reads server configurations and multi-day mail logs from a target directory, validates cross-file consistency, runs LINQ-based aggregations and set operations, displays interactive tables in the web interface, and writes results to `Results/Results.txt`.

### Dataset Attributes

The application reads space-delimited text files from the configured data catalog (e.g., `Test2`):

1. **Servers File (`servers.txt`)**
   - **Server Name** (`string`)
   - **Connection Speed** (bytes/second, `int`)

2. **Daily Server Log Files (e.g., `2024-03-01_ServerA.txt`)**
   - **Header line:** Log Date (`DateTime`) and Target Server Name (`string`)
   - **Message rows:**
     - **Transmission Start Time** (`DateTime`)
     - **Sender Address** (`string`)
     - **Receiver Address** (`string`)
     - **Message Size** (bytes, `int`)

---

## Program Functionality

1. **Transmission Duration & Busy-Hour Calculation:** Computes each email's end time (`startTime + size / speed`) and marks every hour spanned by the transfer as active—including spillover into subsequent hours.
2. **Inactive Server Hours Detection:** Identifies all hours in a 24-hour day (`00:00`–`23:00`) during which zero bytes were transferred to a server, sorted by server name and date.
3. **Least Active Sender Finder:** Filters logs by a user-selected date from a dynamically populated dropdown list and identifies the sender(s) who sent the fewest emails that day (including ties).
4. **Data Validation & Error Feedback:** Validates file existence, line formats, positive numeric values, and unknown server references, surfacing errors via UI labels and SweetAlert2 popups.
5. **Automated Report Export:** Writes initial server and log tables along with inactive hours and sender activity results to `Results/Results.txt`.

---

## Key Concepts & What I Learned

Developing Lab 5 (*Declarative Programming*) focused on replacing imperative loops with expressive, composable LINQ queries and modern C# patterns:

- **LINQ Queries & Set Operations:** Used `SelectMany`, `GroupBy`, `Where`, `OrderBy`, `ThenBy`, `Distinct`, `ToDictionary`, and `Enumerable.Range(0, 24).Except(busyHours)` to concisely calculate idle hours and minimum sender counts.
- **Value Tuples & Lambda Expressions:** Leveraged C# value tuples (`List<(string Sender, int Count)>`) and lambda predicates to pass lightweight aggregated results between business logic, UI rendering, and file output methods.
- **Custom Repository & Iteration (`ServerRepository`):** Implemented `IEnumerable<ServerLog>` and extracted distinct sorted dates (`Select`, `Distinct`, `ToList`) to populate UI dropdown controls dynamically.
- **Directory Inspection & Validation:** Used `DirectoryInfo` and `FileInfo` to discover `servers.txt` and daily log files dynamically, enforcing referential integrity (`HashSet<string>` lookup) between log files and configured servers.

---

## Project Structure

- `Classes/Mail.cs`, `Server.cs`, `ServerLog.cs`, `InactiveStatus.cs` – Domain models representing emails, server bandwidths, daily server logs, and formatted inactive hour summaries.
- `Classes/ServerRepository.cs` – Collection class implementing `IEnumerable<ServerLog>` with distinct date extraction.
- `Classes/TaskUtils.cs` – LINQ-driven calculation engine for transfer duration, busy/inactive hours, sender grouping, and multi-key sorting.
- `Classes/InOutUtils.cs` – Regex-assisted file parsers with line-level validation and formatted `.txt` report writers.
- `WebForm1.aspx`, `WebForm1.aspx.cs`, `WebFormLogic.cs`, `Styles/styles.css` – Two-column Web Forms UI, dynamic dropdown binding, initial/result table rendering, and SweetAlert2 error notifications.

---

## How to Run

1. Open the solution in **Visual Studio**.
2. Set the web project (`Lab5`) as the **Startup Project** and run it (`Ctrl + F5`).
3. Ensure the data folder configured in `WebForm1.aspx.cs` (e.g., `~/Test2`) contains `servers.txt` and daily log `.txt` files.
4. In the web interface:
   - Click **Ieškoti neaktyvių valandų** to view all server/date combinations with zero-byte transfer hours.
   - Select a date from the dropdown list and click **Ieškoti** to find the sender(s) with the lowest message count on that day.
5. Inspect `Results/Results.txt` for the exported plain-text report.