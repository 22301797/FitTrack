# FitTrack

**Track it once. Remember it forever.**

FitTrack is a small Windows app that saves your workouts and your body weight on your own computer.
It answers one question quickly: *"What weight and reps did I use last time?"*

## Features

- **Add a workout**: workout name, date, sets, reps and weight (kg)
- **Review history**: every saved workout in a table, newest first
- **Edit or delete**: click a row, fix it or remove it (delete asks for confirmation first)
- **Log body weight**: date and kg, shown in its own view and table
- **Search by workout name**: type "bench" and the app shows your last bench session at a glance
- **Safe input**: wrong input gets a friendly message instead of a crash
- **Modern dark look**: rounded cards, lime accent, dark title bar

## Try it online (nothing to download)

Open **https://22301797.github.io/FitTrack/** in any browser, on a computer or a phone.
This web version has the same features and look. Your data is saved in your own browser.

## Try the Windows app (no install needed)

1. Download **FitTrack-Windows.zip** from the [latest release](https://github.com/22301797/FitTrack/releases/latest).
2. Unzip it, and double-click **FitTrack.exe**. It works on Windows 10 and 11, with nothing else to install.
3. If Windows shows *"Windows protected your PC"*, click **More info**, then **Run anyway**.
   (This appears for any new app that is not signed with a paid certificate.)

Your data is saved in `fittrack.db`, next to `FitTrack.exe`.

## Screenshots

**Workout history**: every workout, newest first

![Workout history](docs/screenshot-workouts.png)

**"What did I do last time?"**: search a workout name. The newest match appears in the *Last time* card.

![Search showing the last bench press session](docs/screenshot-search.png)

**Body weight**: log your weight with a date

![Body weight view](docs/screenshot-body-weight.png)

_The screenshots use sample data._

## How to build and run from the code

**You need:**
- Windows 10 or 11
- [Visual Studio 2022 or 2026](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload
  (a *workload* is a package of tools that Visual Studio installs together)
- .NET 8 SDK or newer (installed with the workload)

**Steps:**
1. Download or clone this repository.
2. Open `FitTrack.sln` in Visual Studio.
3. Press **F5** (or the green **Start** button).
   Visual Studio downloads the one NuGet package automatically the first time.

**From the command line instead:**
```
dotnet run --project FitTrack
```

The database file `fittrack.db` is created automatically on the first run, next to `FitTrack.exe`.

## Project structure

```
fittrack/
├── FitTrack.sln              Solution file (open this in Visual Studio)
├── FitTrack/
│   ├── FitTrack.csproj       Project settings and the NuGet package
│   ├── Program.cs            Starting point: opens the main window
│   ├── MainForm.cs           What happens when you click buttons (and input checks)
│   ├── MainForm.Designer.cs  The controls on the window and their positions
│   ├── DatabaseHelper.cs     All SQL: create tables, add, edit, delete, read
│   ├── Workout.cs            One workout (one row of the Workouts table)
│   ├── BodyWeight.cs         One body-weight entry (one row of the BodyWeights table)
│   └── UI/                   The dark look: colors, rounded cards, pill buttons, logo
├── docs/
│   ├── GUIDE.md              Step-by-step build guide, tests and full explanation
│   └── screenshot-*.png      Screenshots used in this README
├── README.md
├── LICENSE
└── .gitignore
```

## Database design

SQLite, one local file (`fittrack.db`), two tables:

| Workouts    | Type    | Notes                         |
|-------------|---------|-------------------------------|
| Id          | INTEGER | Primary key, auto-increment   |
| Date        | TEXT    | `yyyy-MM-dd`, e.g. 2026-10-17 |
| WorkoutName | TEXT    | e.g. Dumbbell bench press     |
| Sets        | INTEGER | > 0                           |
| Reps        | INTEGER | > 0                           |
| WeightKg    | REAL    | 0 to 1000                     |

| BodyWeights | Type    | Notes                         |
|-------------|---------|-------------------------------|
| Id          | INTEGER | Primary key, auto-increment   |
| Date        | TEXT    | `yyyy-MM-dd`                  |
| WeightKg    | REAL    | above 0, up to 500            |

## Built with

- C# and Windows Forms (.NET 8)
- SQLite through [Microsoft.Data.Sqlite](https://www.nuget.org/packages/Microsoft.Data.Sqlite)

## Future ideas

- **Progress charts**: weight lifted or body weight over time
- **Date range filter**: show only one week or one month
- **Personal records**: highlight the heaviest lift for each exercise
- **Export to CSV**: open your history in Excel
- **AI chatbot**: ask in plain words, "what did I lift last time?"

## License

MIT. See [LICENSE](LICENSE).
