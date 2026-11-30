# Real Estate Agency – Property & Agency Analysis

An ASP.NET Web Forms application built in C# designed to process data from multiple real estate agencies ($\ge 3$). The system parses flat and house listings, identifies the most offered property type per agency, detects cross-agency duplicate listings, extracts unique districts, filters and sorts large properties, and exports results to both text and CSV reports.

---

## Problem Overview

Real estate agencies manage separate catalogs of apartments (`Flat`) and houses (`House`) with shared core attributes as well as type-specific properties. This application reads multiple uploaded agency text files, validates input data with structured exceptions, analyzes listings across all agencies, renders results in a two-panel web interface, and exports reports to `Results.txt`, `Kartojasi.csv`, `Mikrorajonai.csv`, and `Didziausi.csv`.

### Dataset Attributes

Each uploaded agency text file (`.txt`) contains:
- **Header lines:** Agency Name (line 1), Address (line 2), Phone Number (line 3).
- **Property rows:** Semicolon-delimited (`;`) records for apartments (`Butas`) or houses (`Namas`):
  - **Common (`RealEstate`):** City (`string`), District (`string`), Street (`string`), House Number (`int`), Building Type (`string`), Year Built (`int`), Area in $\text{m}^2$ (`double`), Number of Rooms (`int`).
  - **Flat-specific (`Flat`):** Floor (`int`).
  - **House-specific (`House`):** Heating Type (`string`).

---

## Program Functionality

1. **Most Popular Property Type per Agency:** Counts property types within each agency and displays the agency name, most common type, and count (or equal-count status if tied).
2. **Cross-Agency Duplicate Detection:** Finds listings that appear across more than one agency using equality comparisons (`Equals` / `GetHashCode`) and exports them to `Kartojasi.csv`.
3. **Unique Districts Extraction:** Collects all unique districts across all loaded properties into a set/list and exports them to `Mikrorajonai.csv`.
4. **Large Property Filtering & Sorting:**
   - Filters large houses with an area $> 200\text{ m}^2$ and sorts them by area and heating type (`House.CompareTo`).
   - Filters large apartments with an area $> 90\text{ m}^2$ and sorts them by area and floor (`Flat.CompareTo`).
   - Exports both sorted collections to `Didziausi.csv`.
5. **Error Handling & Report Generation:** Catches invalid file formats, missing fields, non-positive areas, or empty containers, displays error feedback in the UI, and writes formatted summaries to `App_Data/Results.txt`.

---

## Key Concepts & What I Learned

Building Lab 4 (*Polymorphism and Exception Handling*) reinforced object-oriented inheritance, generic utilities, and defensive programming in C#:

- **Inheritance & Polymorphism (`RealEstate` $\rightarrow$ `Flat`, `House`):** Defined a shared abstract base class (`RealEstate`) with common properties and polymorphic methods (`SetData`, `ToString`, `ToRow`, `ToCsvRow`, `CompareTo`) overridden or extended in derived `Flat` and `House` classes.
- **Interfaces & Contracts (`IPrintable`, `IComparable<T>`, `IEquatable<T>`, `IEnumerable<Agency>`):** Standardized row formatting via `IPrintable`, custom sorting via `IComparable<T>`, duplicate matching via `IEquatable<T>`, and container iteration via `IEnumerable<Agency>` in `AgenciesContainer`.
- **Generic Filtering & Sorting Methods:** Built reusable generic helpers in `TaskUtils` (`GetBigProperties<T>`, `SortProperties<T>`, `Swap<T>`) constrained by `where T : RealEstate` and generic file writers in `InOutUtils` (`PrintToTxt<T>`, `PrintToCsv<T>`).
- **Exception Handling & Input Validation:** Added contextual validation and exceptions during file reading and property parsing (`FormatException`, `ArgumentException`, `ArgumentNullException`, and descriptive error messages including file name and line number) so malformed data fails safely and informs the user.

---

## Project Structure

- `Classes/RealEstate.cs` – Abstract base class for real estate listings implementing `IPrintable` and `IComparable<RealEstate>`.
- `Classes/Flat.cs`, `Classes/House.cs` – Derived property classes with specialized fields (`Floor`, `HeatingType`), parsing, comparison, and equality logic.
- `Classes/Agency.cs`, `Classes/AgenciesContainer.cs` – Agency model and multi-agency collection with duplicate detection and district aggregation.
- `Classes/IPrintable.cs` – Interface defining printable row formatting (`ToRow`).
- `Classes/TaskUtils.cs` – Frequency counting, generic large-property filtering (`GetBigProperties<T>`), and generic sorting (`SortProperties<T>`).
- `Classes/InOutUtils.cs` – Agency/property file parsers, exception checks, and `.txt` / `.csv` exporters.
- `WebForm1.aspx`, `WebForm1.aspx.cs`, `WebFormLogic.cs`, `Styles/Styles.css` – Multi-file upload UI, error alerts, dynamic table builders, and layout styling.

---

## How to Run

1. Open the solution in **Visual Studio**.
2. Set the web project (`Lab4`) as the **Startup Project** and run it (`Ctrl + F5`).
3. In the web interface:
   - Click **Choose File** under **Pasirinkite failus:** and select three or more agency `.txt` files (e.g., `Capital.txt`, `Ober-Haus.txt`, `RE/MAX.txt`).
   - Click **Ieškoti** to process the files, inspect initial data on the left panel, and view analysis results on the right panel.
4. Check the `App_Data` folder for generated output files (`Results.txt`, `Kartojasi.csv`, `Mikrorajonai.csv`, `Didziausi.csv`).