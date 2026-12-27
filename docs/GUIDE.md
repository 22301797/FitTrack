# FitTrack: Build Guide and Explanation

This guide covers:
1. Folder structure and database design
2. The order of the code files
3. Visual Studio steps (create the project, add the package, place controls, run)
4. A test checklist
5. How the whole project works
6. Questions a teacher might ask, with answers

---

## 1. Folder structure and database design

```
fittrack/
├── FitTrack.sln
├── FitTrack/
│   ├── FitTrack.csproj
│   ├── Program.cs
│   ├── Workout.cs
│   ├── BodyWeight.cs
│   ├── DatabaseHelper.cs
│   ├── MainForm.cs
│   ├── MainForm.Designer.cs
│   └── UI/                    the dark look
│       ├── Theme.cs           all colors + rounded-shape and table-style helpers
│       ├── RoundedPanel.cs    rounded cards and text-box frames
│       ├── PillButton.cs      rounded buttons (grey chip, lime, outline)
│       ├── LogoIcon.cs        the lime dumbbell logo
│       └── DarkDatePicker.cs  a date picker that draws itself dark
├── docs/GUIDE.md
├── README.md
├── LICENSE
└── .gitignore
```

**Database:** one SQLite file, `fittrack.db`, created next to `FitTrack.exe` on the first run.

```
Workouts                          BodyWeights
-------------------------------   ---------------------------
Id          INTEGER  PK, auto      Id        INTEGER  PK, auto
Date        TEXT     yyyy-MM-dd    Date      TEXT     yyyy-MM-dd
WorkoutName TEXT                   WeightKg  REAL
Sets        INTEGER
Reps        INTEGER
WeightKg    REAL
```

- **PK** (primary key): the column that makes every row unique. **Auto** (AUTOINCREMENT) means the database picks the next number itself.
- Dates are saved as text such as `2026-10-17`. With year first, sorting the text also sorts by date. That is why `ORDER BY Date DESC` gives newest first.
- The two tables are not linked, because a workout and a weigh-in are separate facts.

---

## 2. Code files, in the order to write them

Each file only uses files written before it, so this order always compiles:

| # | File | Why this order |
|---|------|----------------|
| 1 | `Workout.cs` | A plain data class. It needs nothing else. |
| 2 | `BodyWeight.cs` | A plain data class. It needs nothing else. |
| 3 | `DatabaseHelper.cs` | Uses `Workout` and `BodyWeight`. |
| 4 | `UI/Theme.cs` | Colors and helpers. Needs nothing else. |
| 5 | `UI/RoundedPanel.cs`, `PillButton.cs`, `LogoIcon.cs`, `DarkDatePicker.cs` | The custom controls. They use `Theme`. |
| 6 | `MainForm.Designer.cs` | Places the controls on the window. |
| 7 | `MainForm.cs` | Uses the controls and `DatabaseHelper`. |
| 8 | `Program.cs` | Turns on dark mode and opens `MainForm`. |

The full code is in the `FitTrack/` folder. Every file is ready to use as it is.

---

## 3. Visual Studio steps (2022 or 2026)

### Option A: open the finished project (fastest)
1. Open Visual Studio and choose **Open a project or solution**.
2. Pick `FitTrack.sln` in this folder.
3. Press **F5**. The NuGet package downloads automatically and the window opens.

### Option B: build it yourself from zero (best for learning)

**Step 1: create the project**
1. Open Visual Studio and choose **Create a new project**.
2. Search for **Windows Forms App** (the C# one, *not* ".NET Framework") and click **Next**.
3. Project name: `FitTrack`. Pick a location and click **Next**.
4. Framework: **.NET 8.0 (Long Term Support)**. Click **Create**.

**Step 2: add the SQLite package**
1. In **Solution Explorer** (the file list on the right), right-click the **FitTrack** project and choose **Manage NuGet Packages...**
   (NuGet is Visual Studio's library store.)
2. Open the **Browse** tab and search for `Microsoft.Data.Sqlite`.
3. Choose the package by Microsoft, pick version **10.0.x**, and click **Install**. Accept the dialogs.

**Step 3: add the class files**
1. Right-click the project and choose **Add > Class...** Name it `Workout.cs`. Replace its content with the file from this folder.
2. Do the same for `BodyWeight.cs` and `DatabaseHelper.cs`.
3. Right-click the project and choose **Add > New Folder**. Name it `UI`. Add `Theme.cs`, `RoundedPanel.cs`, `PillButton.cs`, `LogoIcon.cs` and `DarkDatePicker.cs` to it in the same way.
4. Press **Ctrl+Shift+B** (Build). After this, the custom controls (RoundedPanel, PillButton, LogoIcon, DarkDatePicker) appear at the top of the **Toolbox**, so you can drag them onto a form like normal controls.

**Step 4: build the form**
1. In Solution Explorer, right-click `Form1.cs`, choose **Rename**, and type `MainForm.cs`. Click **Yes** when asked to rename the class too.
2. Close the designer, then replace the content of `MainForm.Designer.cs` and `MainForm.cs` with the files from this folder. Open the designer again: all controls are there. (There are about 60 controls, so pasting is much faster than placing each one by hand.)

**How the window is built**

The form background is almost black. Two big **RoundedPanel** cards sit on it:

| Card | (Name) | Location | Size | What is inside |
|------|--------|----------|------|----------------|
| Left | pnlSidebar | 16, 16 | 320, 688 | logo, title, the two view chips, then one input panel |
| Right | pnlMain | 352, 16 | 812, 688 | header, the two tables (one visible at a time), footer text |

Inside the left card are two plain **Panel**s at the same place (1, 152). Only one is visible at a time:
- `pnlWorkoutInputs`: workout name, date, sets, reps, weight, Add / Edit / Delete, Clear form, search, and the dashed "Last time" card.
- `pnlBodyInputs`: date, body weight, Add / Delete, and a dashed tip card.

**Every text box sits inside a small RoundedPanel** (named `box...`, e.g. `boxWorkoutName`). The TextBox itself has BorderStyle = None and the same dark color, so you only see the rounded frame. With HighlightOnFocus = True, the frame turns lime while you type in it.

**Main controls** (the names the code uses):

| Type | (Name) | Text / purpose |
|------|--------|----------------|
| PillButton | btnShowWorkouts, btnShowBodyWeight | the "Workouts" / "Body weight" chips that switch the view |
| TextBox | txtWorkoutName, txtSets, txtReps, txtWeight | workout inputs |
| DarkDatePicker | dtpWorkoutDate, dtpBodyDate | dates (CustomFormat `yyyy-MM-dd`) |
| PillButton | btnAdd (Style = Primary, lime), btnEdit, btnDelete | workout actions |
| PillButton | btnClear (Style = Ghost) and btnNewWorkout (top right) | both empty the form |
| TextBox + PillButton | txtSearch, btnSearch, btnShowAll | search |
| Label | lblLastTime | the "last time" answer inside the dashed card |
| TextBox | txtBodyWeight | body-weight input |
| PillButton | btnAddBodyWeight (Primary), btnDeleteBodyWeight | body-weight actions |
| DataGridView | dgvWorkouts, dgvBodyWeights | the two tables (both at 20, 88 in the right card) |
| Label | lblMainTitle, lblMainSubtitle | header text that changes with the view |

**Grid settings (both grids):** ReadOnly = True, AllowUserToAddRows = False, AllowUserToDeleteRows = False, SelectionMode = FullRowSelect, MultiSelect = False, RowHeadersVisible = False, AutoSizeColumnsMode = Fill, Anchor = Top, Bottom, Left, Right. The dark colors are set in code by `Theme.StyleGrid`.

**Connect the events:** select a control, open **Properties**, click the ⚡ **Events** button, and double-click the event name. Then rename the handler to match the code, or paste `MainForm.cs` over the generated one.

| Control | Event | Handler |
|---------|-------|---------|
| MainForm | Load | MainForm_Load |
| btnShowWorkouts / btnShowBodyWeight | Click | btnShowWorkouts_Click / btnShowBodyWeight_Click |
| btnAdd / btnEdit / btnDelete / btnClear | Click | btnAdd_Click / btnEdit_Click / btnDelete_Click / btnClear_Click |
| btnNewWorkout | Click | btnClear_Click (the same handler) |
| btnSearch / btnShowAll | Click | btnSearch_Click / btnShowAll_Click |
| dgvWorkouts | CellClick, DataBindingComplete | dgvWorkouts_CellClick, dgvWorkouts_DataBindingComplete |
| btnAddBodyWeight / btnDeleteBodyWeight | Click | btnAddBodyWeight_Click / btnDeleteBodyWeight_Click |
| dgvBodyWeights | CellClick, DataBindingComplete | dgvBodyWeights_CellClick, dgvBodyWeights_DataBindingComplete |

**Step 5: Program.cs**
Replace `Program.cs` with the file from this folder. It opens `MainForm` and adds the safety net for unexpected errors. (The dark title bar is set in `MainForm` with `Theme.UseDarkTitleBar`.)

**Step 6: run it**
Press **F5**. On the first run, `fittrack.db` appears in `FitTrack\bin\Debug\net8.0-windows\`.

---

## 4. Test checklist

Tick each one. ✅ = expected result.

### Normal cases
- [ ] Add `Dumbbell bench press`, today, 4 sets, 8 reps, 50 kg. ✅ It appears at the top of the table and the boxes empty.
- [ ] Add `Squat` with an older date. ✅ It appears **below** the newer workout (newest first).
- [ ] Use weight `42,5` and then `42.5`. ✅ Both are accepted as 42.5.
- [ ] Use weight `0` (push-ups). ✅ Accepted.
- [ ] Click a row. ✅ Its values fill the boxes on the left.
- [ ] Change the reps and press **Edit**. ✅ Only that row changes.
- [ ] Click a row, press **Delete**, then **No**. ✅ Nothing is deleted.
- [ ] Click a row, press **Delete**, then **Yes**. ✅ Only that row is gone.
- [ ] Type `bench` in search and press **Search**. ✅ Only bench workouts show, and the dashed "LAST TIME" card says "Last time (date): ... sets x ... reps at ... kg".
- [ ] Type `BENCH`. ✅ Same result (search ignores upper and lower case).
- [ ] Search `xyz`. ✅ "No workouts found" and an empty table.
- [ ] Press **Show all**. ✅ All workouts are back.
- [ ] Click the **Body weight** chip (it turns lime, and the table and boxes change). Add 78.5 kg for today. ✅ It shows in the table. Delete it with confirmation. ✅ It is gone.

### Error cases (each must show a message box, never crash)
- [ ] Empty workout name, or only spaces. ✅ "Please enter a workout name."
- [ ] Sets `0`, `-3`, `abc` or `2.5`. ✅ "Sets must be a whole number greater than 0."
- [ ] Reps `-5`. ✅ "Reps must be a whole number greater than 0."
- [ ] Weight `-10`, `abc` or `5000`. ✅ Weight message.
- [ ] Date set to tomorrow. ✅ "The date cannot be in the future."
- [ ] Press **Edit** or **Delete** without clicking a row. ✅ "Click a workout in the table first..."
- [ ] Body weight `0`, `-1` or `abc`. ✅ Body-weight message.
- [ ] Search for `' OR '1'='1`. ✅ No results and no error (proof that parameters block SQL injection).

### Saved data
- [ ] Add 2 workouts and 1 body weight. **Close the app.** Start it again. ✅ All 3 records are still there.
- [ ] Edit one, close, reopen. ✅ The edit was kept.

---

## 5. How the project works

### The three layers
```
 [ Interface ]          [ Application ]               [ Storage ]
 MainForm.Designer.cs → MainForm.cs                 → DatabaseHelper.cs → fittrack.db
 (what you see)         (checks input, runs actions)  (all SQL)           (the file)
```
The user only sees the window. `MainForm` checks the input. `DatabaseHelper` is the only file that talks to the database.

### One full trip: pressing "Add"
1. You press **Add**. Windows Forms calls `btnAdd_Click` (the event handler connected in the designer).
2. `btnAdd_Click` calls `ReadWorkoutFromForm()`. It reads each box and checks it: name not empty, sets and reps are whole numbers above 0, weight is a number from 0 to 1000, date not in the future.
   - If something is wrong, it shows a message box and returns `null`. `btnAdd_Click` sees `null` and stops. **Nothing reaches the database.**
   - If all is good, it returns a new `Workout` object.
3. `btnAdd_Click` passes the object to `DatabaseHelper.AddWorkout(workout)`.
4. `AddWorkout` opens the database file, runs `INSERT INTO Workouts ... VALUES (@date, @name, ...)` with the values as **parameters**, and closes the file.
5. `btnAdd_Click` calls `LoadWorkouts()`. It calls `DatabaseHelper.GetWorkouts(filter)`, which runs a `SELECT ... ORDER BY Date DESC` and turns each row into a `Workout` object in a `List<Workout>`.
6. `LoadWorkouts` sets `dgvWorkouts.DataSource = list`. The DataGridView creates one column per property and one row per object.
7. `ClearWorkoutForm()` empties the boxes, ready for the next workout.

**Edit** and **Delete** follow the same path. They use `selectedWorkoutId`, which `dgvWorkouts_CellClick` stores when you click a row. The Id is hidden in the table, but it is how the database knows *which* row to change.

### Each file and its main methods

**`Workout.cs` and `BodyWeight.cs`**: plain classes with properties only. One object = one database row. They carry data between the form and the database, so methods take one `Workout` instead of six loose values.

**`DatabaseHelper.cs`**: *static* (you use it without creating an object, e.g. `DatabaseHelper.AddWorkout(...)`). Keeping all SQL here means the form never contains SQL, and a database bug is always in one file.
| Method | What it does |
|--------|--------------|
| `OpenConnection` | Opens the `fittrack.db` file. SQLite creates the file if it is missing. |
| `CreateTables` | `CREATE TABLE IF NOT EXISTS` for both tables. Safe to run on every start. |
| `AddWorkout` / `UpdateWorkout` / `DeleteWorkout` | INSERT / UPDATE ... WHERE Id / DELETE ... WHERE Id |
| `AddWorkoutParameters` | Shared code for Add and Update, so the five parameters are written once. |
| `GetWorkouts(filter)` | SELECT with `LIKE '%filter%'`, newest first. An empty filter returns everything. |
| `AddBodyWeight` / `DeleteBodyWeight` / `GetBodyWeights` | The same ideas for the body-weight table. |
| `ParseDate` | Turns the saved text `2026-10-17` back into a `DateTime`. |

**`MainForm.Designer.cs`**: generated layout code. `InitializeComponent()` creates each control, sets its position, and connects the events (`btnAdd.Click += btnAdd_Click`). The Visual Studio designer reads and writes this file.

**`MainForm.cs`**: the behaviour.
| Method | What it does |
|--------|--------------|
| `MainForm_Load` | On start: create the tables, then fill both grids. |
| `btnAdd_Click`, `btnEdit_Click`, `btnDelete_Click` | Read and check → call DatabaseHelper → reload the grid. |
| `dgvWorkouts_CellClick` | Copies the clicked row into the boxes and remembers its Id. |
| `LoadWorkouts` | Gets the list from the database and shows it in the grid. |
| `ShowLastTime` | After a search, the first row (newest) is "last time", so it writes a summary of it in the "Last time" card. |
| `ReadWorkoutFromForm` / `ReadBodyWeightFromForm` | All validation. Returns a ready object, or `null` after showing a message. |
| `TryParseKg` | Accepts both `62.5` and `62,5`. |
| `ShowWarning`, `AskYesNo` | Small message-box helpers, so every message looks the same. |

**`Program.cs`**: `Main()` is where every C# app starts. It turns on dark mode, opens `MainForm`, and adds a safety net: if an unexpected error happens, the app shows a message instead of closing.

**`UI/` folder (the look)**: these files only change how things look. None of them touch the database or the checks.
| File | What it does |
|------|--------------|
| `Theme.cs` | Every color in one place. `RoundedRectangle` builds the rounded shape, and `StyleGrid` makes a table dark. |
| `RoundedPanel.cs` | A Panel that paints itself with rounded corners. It is used for the cards and for the frame around each text box, and turns lime when the box inside has focus. |
| `PillButton.cs` | A Button that paints itself round. Its `Style` can be Chip (grey), Primary (lime) or Ghost (outline). `IsActive` turns a chip lime. |
| `LogoIcon.cs` | Draws the lime square and the dumbbell from five rectangles. |
| `DarkDatePicker.cs` | A DateTimePicker that paints its own dark background, because Windows always draws the normal one white. |

How custom painting works: we *inherit* from a normal control (`class PillButton : Button`), so it keeps all its behavior (Click, focus, keyboard). Then we *override* `OnPaint` to draw it our way. Windows calls `OnPaint` every time the control needs to be drawn.

`ShowView(bool)` in `MainForm.cs` switches between the two views: it shows one input panel and one table, hides the others, and turns the matching chip lime.

### Why SQLite?
- It is a whole database in **one file**. No server to install or start. (A *server database* such as SQL Server is a separate program that must be running.)
- The data stays after the app closes, unlike a `List` in memory.
- It understands real SQL, so what you learn applies to other databases.
- `Microsoft.Data.Sqlite` is Microsoft's official, small package for it.

### Why parameterized queries?
Bad way (string concatenation):
```csharp
"SELECT * FROM Workouts WHERE WorkoutName LIKE '%" + txtSearch.Text + "%'"
```
If someone types `' OR '1'='1`, that text becomes part of the SQL **command** and changes what it does. This is called **SQL injection**.
Good way (what FitTrack does):
```csharp
"... WHERE WorkoutName LIKE @filter"   +   command.Parameters.AddWithValue("@filter", ...)
```
The value is sent **separately** from the command, so the database always treats it as plain data and never as code. It also handles quotes in names (e.g. `Farmer's walk`) and number and date formats correctly.

### Why validation?
- **Garbage in, garbage out**: a workout with -5 reps or a date next year would make the history wrong.
- **No crashes**: `int.Parse("abc")` throws an error. `int.TryParse` just returns `false`, and we show a friendly message.
- **Check early**: wrong data is stopped *before* it reaches the database, so the database only ever holds good data.
- **Confirm before delete**: deleting cannot be undone, so one extra click protects the user.

---

## 6. Questions a teacher might ask

**Q1. Why is all SQL in `DatabaseHelper` and not in the button code?**
This is *separation of concerns*: each file has one job. The form handles the screen and the helper handles the database. If the database changes, only one file changes, and the button code stays short and easy to read.

**Q2. What is a parameterized query and why did you use it?**
A query with placeholders like `@name`, where the values are added separately. It prevents SQL injection and handles quotes and number formats safely. Typing `' OR '1'='1` in the search box shows it works: the app finds nothing instead of everything.

**Q3. How does the app know which row to edit or delete, when the Id column is hidden?**
Each row in the grid is linked to a `Workout` object. When you click a row, `CellClick` reads `DataBoundItem`, gets the object's `Id`, and stores it in `selectedWorkoutId`. The UPDATE and DELETE use `WHERE Id = @id`, and the Id is unique, so exactly one row is affected.

**Q4. Why save dates as text, and how is "newest first" done?**
SQLite has no real date type. Saving dates as `yyyy-MM-dd` text (year, then month, then day) means sorting the text alphabetically is the same as sorting by date. So `ORDER BY Date DESC, Id DESC` gives newest first. If two workouts have the same date, the one added later comes first.

**Q5. What happens on the very first run, and why does the data survive a restart?**
`MainForm_Load` calls `CreateTables()`. Opening the connection creates `fittrack.db`, and `CREATE TABLE IF NOT EXISTS` creates the tables only if they are missing. On later runs it does nothing. Every add, edit and delete is written to that file straight away, and the file stays on disk when the app closes. The next start reads it again.

**Bonus: why `TryParse` and not `Parse`?**
`Parse` throws an exception (crashes) on bad input such as `abc`. `TryParse` returns `true` or `false`, so we can show a friendly message instead.
