# Museum Tour Management System

A Windows Forms application for a Leonardo da Vinci museum. Visitors can browse and filter guided tours, book tickets and cancel bookings; staff can manage tours, guides and exhibits. The program also includes an AI assistant that answers visitors' questions about the tours (see section 6).

CST2550 Group Coursework, Middlesex University Mauritius.

---

## Video demonstration
The video demonstration (MP4, 6:29) is in `media/CST2550_MuseumTourManagement_VideoDemo.mp4`.

---

## 1. Requirements

| Software | Version |
|---|---|
| Windows | 10 or 11 (Windows Forms only runs on Windows) |
| Visual Studio | 2026 with the **.NET desktop development** workload |
| .NET SDK | 10 (installed with Visual Studio) |
| SQL Server | **LocalDB** (installed with Visual Studio's .NET desktop / data workloads) |
| SQL Server Management Studio (SSMS) | any recent version, to run the database script |

### NuGet packages

Visual Studio restores these automatically when the solution is built:

| Package | Project | Why |
|---|---|---|
| `Microsoft.Data.SqlClient` | MuseumTourManagement | Connects to SQL Server and runs the stored procedures |
| `System.Configuration.ConfigurationManager` | MuseumTourManagement | Reads the connection string from App.config |
| `Microsoft.SemanticKernel` | MuseumTourManagement | Connects the AI assistant to Gemini |
| `Microsoft.SemanticKernel.Abstractions` | MuseumTourManagement.Core | Marks the assistant's functions in `MuseumPlugin` |
| `MSTest` | MuseumTourManagement.Tests | Unit testing framework |

The data structures and algorithms (hash table and merge sort) use no packages; they are written by the team. Using Semantic Kernel for the optional AI agent was approved by the lecturer.

---

## 2. Get the code

```
git clone https://github.com/RohiniDeviBeegoo/MuseumTourManagementSystem.git
```

Or in Visual Studio: **File → Clone Repository**, paste the address above and choose an empty folder.

---

## 3. Create the database

The whole database (tables, 20 stored procedures and the sample data) is created by **one script**: `sql/MuseumTourManagement.sql`.

1. Open **SSMS** and connect to the server **`(localdb)\MSSQLLocalDB`** with Windows Authentication.
2. Make sure there is **no** database called `Museum_Tour_Management` yet. If there is one from an earlier run, right-click it → **Delete** → tick **Close existing connections** → **OK**.
3. **File → Open → File…** and choose `sql/MuseumTourManagement.sql`.
4. Check that the database drop-down in the toolbar says **master**, then press **F5** (Execute).
5. The Messages tab should end with **"Commands completed successfully"**.

**Check it worked** (optional). In a new query window:

```sql
USE Museum_Tour_Management;
SELECT (SELECT COUNT(*) FROM Guide) AS Guides, (SELECT COUNT(*) FROM Exhibit) AS Exhibits,
       (SELECT COUNT(*) FROM Tour) AS Tours, (SELECT COUNT(*) FROM Booking) AS Bookings,
       (SELECT COUNT(*) FROM TourStop) AS Stops,
       (SELECT COUNT(*) FROM sys.procedures) AS Procedures;
```

Expected result: **4, 42, 7, 14, 33, 20**.

**To reset the sample data** at any time (for example after testing), delete the database and run the script again.

The program connects with the connection string named `DatabaseConnectionString` in `src/MuseumTourManagement/App.config`. It points to `(localdb)\MSSQLLocalDB` and the database `Museum_Tour_Management`, using Windows Authentication, so no password is stored.

---

## 4. Compile and run

1. Open **`src/MuseumTourManagement.slnx`** in Visual Studio (if Solution Explorer shows folders, double-click the `.slnx` file).
2. Visual Studio restores the NuGet packages automatically (see "NuGet packages" in section 1).
3. In Solution Explorer, right-click **MuseumTourManagement** (not .Core or .Tests) → **Set as Startup Project**.
4. **Build → Rebuild Solution**. The Output window should show **0 failed**.
5. Press **F5** (or the green ▶). The main menu opens.

**Or from a terminal** (in the repository folder):

```
dotnet build src/MuseumTourManagement.slnx
dotnet run --project src/MuseumTourManagement
```

**If Windows blocks the program** with *"An Application Control policy has blocked this file"* or *"Part of this app has been blocked"*: this is Windows **Smart App Control**, which blocks programs that are not code-signed. Any program built locally from source is unsigned, so this is not an error in the code. Run it on a computer where Smart App Control is off (Windows Security → App & browser control → Smart App Control), which is the usual setting on development and lab computers.

If the program says it could not load the tours, the database has not been created yet (see section 3).

### Project structure

| Folder / project | Contents |
|---|---|
| `src/MuseumTourManagement.Core` | Models, the hash table (`SimpleHashTable`), merge sort (`TourSorter`), `TourManager`, and the AI plugin (`MuseumPlugin`) |
| `src/MuseumTourManagement` | The Windows Forms program: forms, data classes (ADO.NET with stored procedures), and the AI connection (`MuseumAgent`) |
| `src/MuseumTourManagement.Tests` | MSTest unit tests |
| `sql/` | `MuseumTourManagement.sql`, the database script |
| `docs/`, `report/`, `media/` | Project management, minutes, report PDF and media files |

---

## 5. Run the unit tests

- In Visual Studio: **Test → Test Explorer → Run All**. All tests should pass.
- Or in a terminal from the `src` folder:

```
dotnet test
```

The tests use fake data classes, so they do **not** need the database.

---

## 6. The AI assistant (GEMINI_API_KEY)

The **Tours** form (Main menu → **Browse Tours**) has an "Ask the assistant" panel. It uses Microsoft Semantic Kernel with Google Gemini, and can only **read** tour information (it cannot book or cancel).

The assistant needs a Gemini API key. **The key is never stored in this repository.** It is read from a Windows user environment variable:

1. **Get a key:** visit https://aistudio.google.com/welcome and sign in with your Google account. Click **Get API key** in the sidebar (bottom left, the key icon) and copy the **Free Tier** key.
2. Open **PowerShell** and run (replace `your-key` with the key):

```
[Environment]::SetEnvironmentVariable("GEMINI_API_KEY", "your-key", "User")
```

3. **Close and reopen Visual Studio**, so it sees the new variable.

Without a key, the panel shows **"Assistant not available"**, and the rest of the program works normally.

Optional: the model can be changed with a second variable, `GEMINI_MODEL` (default: `gemini-3.5-flash-lite`).

---

## 7. How to use the program

### Main menu

The main menu opens when the program starts. **Visitors** use **Browse Tours**, **Book a tour** and **Manage bookings**; **Staff** use **Admin**. **Exit** closes the program.

### Browse tours

1. Main menu → **Browse Tours**. Every scheduled tour that has not started yet is listed in time order, with its places left, price and guide.
2. To narrow the list, set any of **Day** (tick the box first), **Theme**, **Language**, **Max price (£)** and **Step-free only**, then click **Search**. **Clear** shows every tour again.
3. Click a tour to see its **route** (the exhibits it visits, in order) below the list.
4. Click **Book this tour** to open the booking form with that tour already chosen.

**Ask the assistant** (bottom of the form): type a question in plain English, for example *"Which tours are on 28 June?"* or *"How much for 2 adults and 1 child on tour 2?"*, then click **Ask** or press **Enter**. It only reads tour information: it cannot book or cancel. It needs a Gemini key (section 6); without one it shows **"Assistant not available"**.

### Book a tour

1. Main menu → **Book a tour** (or **Book this tour** from the Tours form).
2. Choose a tour. Only tours that have not started and still have places are offered.
3. Enter the visitor's **name** and **email**, and the number of **Adult**, **Child**, **Student** and **Senior** tickets. Children pay 50%, students 80% and seniors 70% of the adult price; the total updates as you go.
4. Click **Confirm booking**. The **booking ID** is shown; keep it to manage the booking later. The form then locks so the same booking cannot be saved twice.

### Manage bookings

1. Main menu → **Manage bookings**.
2. Type the **Booking ID** and click **Find**. The visitor, tour, start time, tickets, total price and status are shown.
3. Click **Cancel booking** to cancel it and give its places back. This only works for a **Confirmed** booking, and is refused if a scheduled tour starts in 24 hours or less. A booking on a **cancelled tour** can be cancelled at any time.

### Admin (staff)

Main menu → **Admin**. Click a row to load it, or **Clear** to start a new one. **Back** (or **Esc**) closes the Admin window.

| Tab | What you can do |
|---|---|
| **Tours** | **Add** a tour, **Update** it, **Cancel tour** (before it starts) or **Remove** it. A tour that has bookings cannot be removed. Prices have at most 2 decimal places. |
| **Exhibits** | **Add**, **Update** or **Remove** an exhibit (a name and a type are required). An exhibit that is a stop on a tour cannot be removed. |
| **Guides** | **Add**, **Update** or **Remove** a guide (a name is required). A guide who leads a tour cannot be removed. |

### If something is wrong

Every input is checked before anything is saved. If a value is missing or not allowed (for example a blank name, an email without **@**, no tickets, or more tickets than places left), a message explains what to fix and nothing is saved.

---

## 8. Note on commit authors

Some team members committed from more than one Git name or account, so the same person can appear under different names in the commit history:

| Team member | Git author names |
|---|---|
| Ryan Kelvin Mattieu Boodhoo | `RyanBoodhoo`, `Rinkazuto` |
| Laura Lisa Isabelle | `Laura Isabelle`, `Laura Lisa Isabelle` |

On 9 December 2026 the group was split by the lecturer into two teams. Work up to that date was shared by all five members and is part of this repository (copied with its full history). The work after that date was done by Rohini Devi Beegoo, Lohit Durbarry and Anikait Vihaan Seetohul.