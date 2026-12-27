using System.Globalization;

namespace FitTrack
{
    // The main window. It reads the boxes, checks them, and asks DatabaseHelper to save or load data.
    public partial class MainForm : Form
    {
        // Id of the row the user clicked in each table. 0 means "nothing selected".
        private int selectedWorkoutId = 0;
        private int selectedBodyWeightId = 0;

        // Builds the window. InitializeComponent is the generated code in MainForm.Designer.cs.
        public MainForm()
        {
            InitializeComponent();
            Theme.StyleGrid(dgvWorkouts);
            Theme.StyleGrid(dgvBodyWeights);
            Theme.UseDarkTitleBar(this);
        }

        // Runs once when the window opens: make sure the tables exist, then fill both tables on screen.
        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper.CreateTables();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the database file:\n" + ex.Message,
                    "FitTrack", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            dtpWorkoutDate.Value = DateTime.Today;
            dtpBodyDate.Value = DateTime.Today;
            LoadWorkouts();
            LoadBodyWeights();
        }

        // ======================= Switching views =======================

        // "Workouts" chip: show the workout boxes on the left and the workout table on the right.
        private void btnShowWorkouts_Click(object sender, EventArgs e)
        {
            ShowView(showWorkouts: true);
        }

        // "Body weight" chip: show the body-weight boxes and the body-weight table.
        private void btnShowBodyWeight_Click(object sender, EventArgs e)
        {
            ShowView(showWorkouts: false);
        }

        // Shows one view and hides the other. Only one of each pair is visible at a time.
        private void ShowView(bool showWorkouts)
        {
            pnlWorkoutInputs.Visible = showWorkouts;
            dgvWorkouts.Visible = showWorkouts;
            btnNewWorkout.Visible = showWorkouts;
            btnShowWorkouts.IsActive = showWorkouts;

            pnlBodyInputs.Visible = !showWorkouts;
            dgvBodyWeights.Visible = !showWorkouts;
            btnShowBodyWeight.IsActive = !showWorkouts;

            if (showWorkouts)
            {
                lblMainTitle.Text = "Workout history";
                lblMainSubtitle.Text = "Newest first · click a row to edit or delete";
            }
            else
            {
                lblMainTitle.Text = "Body weight";
                lblMainSubtitle.Text = "Newest first · click a row to delete";
            }
        }

        // ======================= Workouts =======================

        // Add button: check the boxes, save a new workout, then refresh the table.
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Workout workout = ReadWorkoutFromForm();
            if (workout == null)
            {
                return; // the input was wrong and a message was already shown
            }

            DatabaseHelper.AddWorkout(workout);
            LoadWorkouts();
            ClearWorkoutForm();
        }

        // Edit button: save the changed boxes over the row the user clicked.
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedWorkoutId == 0)
            {
                ShowWarning("Click a workout in the table first, change it on the left, then press Edit.");
                return;
            }

            Workout workout = ReadWorkoutFromForm();
            if (workout == null)
            {
                return;
            }

            workout.Id = selectedWorkoutId;
            DatabaseHelper.UpdateWorkout(workout);
            LoadWorkouts();
            ClearWorkoutForm();
        }

        // Delete button: ask "are you sure?", then remove the row the user clicked.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedWorkoutId == 0)
            {
                ShowWarning("Click a workout in the table first, then press Delete.");
                return;
            }

            if (!AskYesNo("Delete the selected workout? This cannot be undone."))
            {
                return;
            }

            DatabaseHelper.DeleteWorkout(selectedWorkoutId);
            LoadWorkouts();
            ClearWorkoutForm();
        }

        // Clear button: empty the boxes so the user can type a new workout.
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearWorkoutForm();
        }

        // Search button: show only workouts whose name contains the search text.
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadWorkouts();
        }

        // Show all button: empty the search box and show every workout again.
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadWorkouts();
        }

        // When the user clicks a row, copy its values into the boxes so it can be edited or deleted.
        private void dgvWorkouts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return; // the header row was clicked, not a workout
            }

            Workout workout = (Workout)dgvWorkouts.Rows[e.RowIndex].DataBoundItem;
            selectedWorkoutId = workout.Id;
            txtWorkoutName.Text = workout.WorkoutName;
            dtpWorkoutDate.Value = workout.Date;
            txtSets.Text = workout.Sets.ToString();
            txtReps.Text = workout.Reps.ToString();
            txtWeight.Text = workout.WeightKg.ToString(CultureInfo.InvariantCulture);
        }

        // After the table is filled, remove the automatic highlight, so no row looks selected by mistake.
        private void dgvWorkouts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvWorkouts.ClearSelection();
        }

        // Reads workouts from the database (using the search box) and shows them in the table, newest first.
        private void LoadWorkouts()
        {
            string filter = txtSearch.Text.Trim();
            List<Workout> workouts = DatabaseHelper.GetWorkouts(filter);

            dgvWorkouts.DataSource = workouts;
            FormatWorkoutColumns();
            ShowLastTime(filter, workouts);
            selectedWorkoutId = 0;
        }

        // Hides the Id column and gives the other columns friendly titles.
        private void FormatWorkoutColumns()
        {
            dgvWorkouts.Columns["Id"].Visible = false;
            dgvWorkouts.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";
            dgvWorkouts.Columns["WorkoutName"].HeaderText = "Workout";
            dgvWorkouts.Columns["WeightKg"].HeaderText = "Weight (kg)";
        }

        // Answers "what did I do last time?". The table is newest first, so the first match is the last time.
        private void ShowLastTime(string filter, List<Workout> workouts)
        {
            lblLastTime.ForeColor = Theme.Muted;
            if (filter == "")
            {
                lblLastTime.Text = "Nothing yet. Search a workout name to see what you did last time.";
            }
            else if (workouts.Count == 0)
            {
                lblLastTime.Text = $"No workouts found for \"{filter}\".";
            }
            else
            {
                lblLastTime.ForeColor = Theme.Text;
                Workout last = workouts[0];
                lblLastTime.Text = $"Last time ({last.Date:yyyy-MM-dd}):\n{last.WorkoutName}\n" +
                                   $"{last.Sets} sets x {last.Reps} reps at {last.WeightKg} kg";
            }
        }

        // Reads and checks the workout boxes. Returns null (after showing a message) if something is wrong.
        private Workout ReadWorkoutFromForm()
        {
            string name = txtWorkoutName.Text.Trim();
            if (name == "")
            {
                ShowWarning("Please enter a workout name.");
                txtWorkoutName.Focus();
                return null;
            }

            if (!int.TryParse(txtSets.Text.Trim(), out int sets) || sets <= 0)
            {
                ShowWarning("Sets must be a whole number greater than 0.");
                txtSets.Focus();
                return null;
            }

            if (!int.TryParse(txtReps.Text.Trim(), out int reps) || reps <= 0)
            {
                ShowWarning("Reps must be a whole number greater than 0.");
                txtReps.Focus();
                return null;
            }

            if (!TryParseKg(txtWeight.Text, out double weight) || weight < 0 || weight > 1000)
            {
                ShowWarning("Weight must be a number from 0 to 1000 kg.\nUse 0 for body-weight exercises like push-ups.");
                txtWeight.Focus();
                return null;
            }

            if (IsFutureDate(dtpWorkoutDate.Value))
            {
                ShowWarning("The date cannot be in the future.");
                dtpWorkoutDate.Focus();
                return null;
            }

            return new Workout
            {
                Date = dtpWorkoutDate.Value.Date,
                WorkoutName = name,
                Sets = sets,
                Reps = reps,
                WeightKg = weight
            };
        }

        // Empties the workout boxes and forgets which row was selected.
        private void ClearWorkoutForm()
        {
            txtWorkoutName.Text = "";
            txtSets.Text = "";
            txtReps.Text = "";
            txtWeight.Text = "";
            dtpWorkoutDate.Value = DateTime.Today;
            selectedWorkoutId = 0;
            dgvWorkouts.ClearSelection();
            txtWorkoutName.Focus();
        }

        // ======================= Body weight =======================

        // Add button (body weight tab): check the box, save the entry, then refresh the table.
        private void btnAddBodyWeight_Click(object sender, EventArgs e)
        {
            BodyWeight bodyWeight = ReadBodyWeightFromForm();
            if (bodyWeight == null)
            {
                return;
            }

            DatabaseHelper.AddBodyWeight(bodyWeight);
            LoadBodyWeights();
            txtBodyWeight.Text = "";
        }

        // Delete button (body weight tab): ask "are you sure?", then remove the clicked entry.
        private void btnDeleteBodyWeight_Click(object sender, EventArgs e)
        {
            if (selectedBodyWeightId == 0)
            {
                ShowWarning("Click an entry in the table first, then press Delete.");
                return;
            }

            if (!AskYesNo("Delete the selected body-weight entry? This cannot be undone."))
            {
                return;
            }

            DatabaseHelper.DeleteBodyWeight(selectedBodyWeightId);
            LoadBodyWeights();
        }

        // Remembers which body-weight row the user clicked, so Delete knows what to remove.
        private void dgvBodyWeights_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            BodyWeight bodyWeight = (BodyWeight)dgvBodyWeights.Rows[e.RowIndex].DataBoundItem;
            selectedBodyWeightId = bodyWeight.Id;
        }

        // After the table is filled, remove the automatic highlight.
        private void dgvBodyWeights_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvBodyWeights.ClearSelection();
        }

        // Reads all body-weight entries from the database and shows them, newest first.
        private void LoadBodyWeights()
        {
            dgvBodyWeights.DataSource = DatabaseHelper.GetBodyWeights();
            dgvBodyWeights.Columns["Id"].Visible = false;
            dgvBodyWeights.Columns["Date"].DefaultCellStyle.Format = "yyyy-MM-dd";
            dgvBodyWeights.Columns["WeightKg"].HeaderText = "Body weight (kg)";
            selectedBodyWeightId = 0;
        }

        // Reads and checks the body-weight boxes. Returns null (after showing a message) if something is wrong.
        private BodyWeight ReadBodyWeightFromForm()
        {
            if (!TryParseKg(txtBodyWeight.Text, out double weight) || weight <= 0 || weight > 500)
            {
                ShowWarning("Body weight must be a number greater than 0 and up to 500 kg.");
                txtBodyWeight.Focus();
                return null;
            }

            if (IsFutureDate(dtpBodyDate.Value))
            {
                ShowWarning("The date cannot be in the future.");
                dtpBodyDate.Focus();
                return null;
            }

            return new BodyWeight
            {
                Date = dtpBodyDate.Value.Date,
                WeightKg = weight
            };
        }

        // ======================= Small helpers =======================

        // Turns text like "62.5" or "62,5" into a number. Returns false if it is not a number.
        private static bool TryParseKg(string text, out double kg)
        {
            string cleanText = text.Trim().Replace(',', '.');
            return double.TryParse(cleanText, NumberStyles.Float, CultureInfo.InvariantCulture, out kg);
        }

        // True if the date is after today. Workouts and weigh-ins cannot happen in the future.
        private static bool IsFutureDate(DateTime date)
        {
            return date.Date > DateTime.Today;
        }

        // Shows a friendly warning box. Used for every input mistake.
        private static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Please check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Shows a Yes/No box and returns true only if the user pressed Yes.
        private static bool AskYesNo(string question)
        {
            DialogResult answer = MessageBox.Show(question, "Please confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            return answer == DialogResult.Yes;
        }
    }
}
