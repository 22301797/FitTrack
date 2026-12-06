namespace FitTrack
{
    partial class MainForm
    {
        // Holds extra components that must be cleaned up when the window closes.
        private System.ComponentModel.IContainer components = null;

        // Frees the window's resources when it closes.
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // Creates every control, sets its position, size and colors, and connects the events.
        // Visual Studio's designer reads and writes this method when you edit the form visually.
        private void InitializeComponent()
        {
            pnlSidebar = new RoundedPanel();
            logoSidebar = new LogoIcon();
            lblAppTitle = new Label();
            lblStatusDot = new Label();
            lblAppSubtitle = new Label();
            lblViewSection = new Label();
            btnShowWorkouts = new PillButton();
            btnShowBodyWeight = new PillButton();
            pnlWorkoutInputs = new Panel();
            lblAddSection = new Label();
            lblWorkoutName = new Label();
            boxWorkoutName = new RoundedPanel();
            txtWorkoutName = new TextBox();
            lblWorkoutDate = new Label();
            boxWorkoutDate = new RoundedPanel();
            dtpWorkoutDate = new DarkDatePicker();
            lblSets = new Label();
            boxSets = new RoundedPanel();
            txtSets = new TextBox();
            lblReps = new Label();
            boxReps = new RoundedPanel();
            txtReps = new TextBox();
            lblWeight = new Label();
            boxWeight = new RoundedPanel();
            txtWeight = new TextBox();
            btnAdd = new PillButton();
            btnEdit = new PillButton();
            btnDelete = new PillButton();
            btnClear = new PillButton();
            lblSearch = new Label();
            boxSearch = new RoundedPanel();
            txtSearch = new TextBox();
            btnSearch = new PillButton();
            btnShowAll = new PillButton();
            pnlLastTimeCard = new RoundedPanel();
            lblLastTimeTitle = new Label();
            lblLastTime = new Label();
            pnlBodyInputs = new Panel();
            lblBodySection = new Label();
            lblBodyDate = new Label();
            boxBodyDate = new RoundedPanel();
            dtpBodyDate = new DarkDatePicker();
            lblBodyWeight = new Label();
            boxBodyWeight = new RoundedPanel();
            txtBodyWeight = new TextBox();
            btnAddBodyWeight = new PillButton();
            btnDeleteBodyWeight = new PillButton();
            pnlBodyTipCard = new RoundedPanel();
            lblBodyTipTitle = new Label();
            lblBodyTip = new Label();
            pnlMain = new RoundedPanel();
            logoMain = new LogoIcon();
            lblMainTitle = new Label();
            lblMainSubtitle = new Label();
            btnNewWorkout = new PillButton();
            pnlHeaderLine = new Panel();
            dgvWorkouts = new DataGridView();
            dgvBodyWeights = new DataGridView();
            lblFooter = new Label();
            pnlSidebar.SuspendLayout();
            pnlWorkoutInputs.SuspendLayout();
            boxWorkoutName.SuspendLayout();
            boxWorkoutDate.SuspendLayout();
            boxSets.SuspendLayout();
            boxReps.SuspendLayout();
            boxWeight.SuspendLayout();
            boxSearch.SuspendLayout();
            pnlLastTimeCard.SuspendLayout();
            pnlBodyInputs.SuspendLayout();
            boxBodyDate.SuspendLayout();
            boxBodyWeight.SuspendLayout();
            pnlBodyTipCard.SuspendLayout();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkouts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBodyWeights).BeginInit();
            SuspendLayout();
            //
            // pnlSidebar  (left card)
            //
            pnlSidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlSidebar.BackColor = Color.FromArgb(18, 23, 20);
            pnlSidebar.Controls.Add(logoSidebar);
            pnlSidebar.Controls.Add(lblAppTitle);
            pnlSidebar.Controls.Add(lblStatusDot);
            pnlSidebar.Controls.Add(lblAppSubtitle);
            pnlSidebar.Controls.Add(lblViewSection);
            pnlSidebar.Controls.Add(btnShowWorkouts);
            pnlSidebar.Controls.Add(btnShowBodyWeight);
            pnlSidebar.Controls.Add(pnlWorkoutInputs);
            pnlSidebar.Controls.Add(pnlBodyInputs);
            pnlSidebar.Location = new Point(16, 16);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(320, 688);
            pnlSidebar.TabIndex = 0;
            //
            // logoSidebar
            //
            logoSidebar.Location = new Point(20, 20);
            logoSidebar.Name = "logoSidebar";
            logoSidebar.Size = new Size(44, 44);
            logoSidebar.TabStop = false;
            //
            // lblAppTitle
            //
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAppTitle.Location = new Point(72, 18);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Text = "FitTrack";
            //
            // lblStatusDot
            //
            lblStatusDot.AutoSize = true;
            lblStatusDot.Font = new Font("Segoe UI", 7F);
            lblStatusDot.ForeColor = Color.FromArgb(200, 242, 58);
            lblStatusDot.Location = new Point(74, 45);
            lblStatusDot.Name = "lblStatusDot";
            lblStatusDot.Text = "●";
            //
            // lblAppSubtitle
            //
            lblAppSubtitle.AutoSize = true;
            lblAppSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblAppSubtitle.ForeColor = Color.FromArgb(142, 154, 145);
            lblAppSubtitle.Location = new Point(86, 44);
            lblAppSubtitle.Name = "lblAppSubtitle";
            lblAppSubtitle.Text = "Runs on this computer";
            //
            // lblViewSection
            //
            lblViewSection.AutoSize = true;
            lblViewSection.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblViewSection.ForeColor = Color.FromArgb(142, 154, 145);
            lblViewSection.Location = new Point(20, 82);
            lblViewSection.Name = "lblViewSection";
            lblViewSection.Text = "VIEW";
            //
            // btnShowWorkouts
            //
            btnShowWorkouts.IsActive = true;
            btnShowWorkouts.Location = new Point(20, 104);
            btnShowWorkouts.Name = "btnShowWorkouts";
            btnShowWorkouts.Size = new Size(104, 34);
            btnShowWorkouts.TabIndex = 0;
            btnShowWorkouts.Text = "Workouts";
            btnShowWorkouts.Click += btnShowWorkouts_Click;
            //
            // btnShowBodyWeight
            //
            btnShowBodyWeight.Location = new Point(132, 104);
            btnShowBodyWeight.Name = "btnShowBodyWeight";
            btnShowBodyWeight.Size = new Size(116, 34);
            btnShowBodyWeight.TabIndex = 1;
            btnShowBodyWeight.Text = "Body weight";
            btnShowBodyWeight.Click += btnShowBodyWeight_Click;
            //
            // pnlWorkoutInputs  (everything for adding / searching workouts)
            //
            pnlWorkoutInputs.Controls.Add(lblAddSection);
            pnlWorkoutInputs.Controls.Add(lblWorkoutName);
            pnlWorkoutInputs.Controls.Add(boxWorkoutName);
            pnlWorkoutInputs.Controls.Add(lblWorkoutDate);
            pnlWorkoutInputs.Controls.Add(boxWorkoutDate);
            pnlWorkoutInputs.Controls.Add(lblSets);
            pnlWorkoutInputs.Controls.Add(boxSets);
            pnlWorkoutInputs.Controls.Add(lblReps);
            pnlWorkoutInputs.Controls.Add(boxReps);
            pnlWorkoutInputs.Controls.Add(lblWeight);
            pnlWorkoutInputs.Controls.Add(boxWeight);
            pnlWorkoutInputs.Controls.Add(btnAdd);
            pnlWorkoutInputs.Controls.Add(btnEdit);
            pnlWorkoutInputs.Controls.Add(btnDelete);
            pnlWorkoutInputs.Controls.Add(btnClear);
            pnlWorkoutInputs.Controls.Add(lblSearch);
            pnlWorkoutInputs.Controls.Add(boxSearch);
            pnlWorkoutInputs.Controls.Add(btnSearch);
            pnlWorkoutInputs.Controls.Add(btnShowAll);
            pnlWorkoutInputs.Controls.Add(pnlLastTimeCard);
            pnlWorkoutInputs.Location = new Point(1, 152);
            pnlWorkoutInputs.Name = "pnlWorkoutInputs";
            pnlWorkoutInputs.Size = new Size(318, 520);
            pnlWorkoutInputs.TabIndex = 2;
            //
            // lblAddSection
            //
            lblAddSection.AutoSize = true;
            lblAddSection.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblAddSection.ForeColor = Color.FromArgb(142, 154, 145);
            lblAddSection.Location = new Point(19, 0);
            lblAddSection.Name = "lblAddSection";
            lblAddSection.Text = "ADD A WORKOUT";
            //
            // lblWorkoutName
            //
            lblWorkoutName.AutoSize = true;
            lblWorkoutName.Font = new Font("Segoe UI", 9F);
            lblWorkoutName.ForeColor = Color.FromArgb(142, 154, 145);
            lblWorkoutName.Location = new Point(19, 22);
            lblWorkoutName.Name = "lblWorkoutName";
            lblWorkoutName.Text = "Workout name";
            //
            // boxWorkoutName  (rounded frame around txtWorkoutName)
            //
            boxWorkoutName.BackColor = Color.FromArgb(22, 28, 24);
            boxWorkoutName.Controls.Add(txtWorkoutName);
            boxWorkoutName.CornerRadius = 10;
            boxWorkoutName.HighlightOnFocus = true;
            boxWorkoutName.Location = new Point(19, 40);
            boxWorkoutName.Name = "boxWorkoutName";
            boxWorkoutName.Size = new Size(280, 36);
            boxWorkoutName.TabIndex = 0;
            //
            // txtWorkoutName
            //
            txtWorkoutName.BackColor = Color.FromArgb(22, 28, 24);
            txtWorkoutName.BorderStyle = BorderStyle.None;
            txtWorkoutName.Font = new Font("Segoe UI", 10F);
            txtWorkoutName.ForeColor = Color.FromArgb(234, 239, 235);
            txtWorkoutName.Location = new Point(12, 9);
            txtWorkoutName.MaxLength = 100;
            txtWorkoutName.Name = "txtWorkoutName";
            txtWorkoutName.PlaceholderText = "e.g. Dumbbell bench press";
            txtWorkoutName.Size = new Size(256, 18);
            txtWorkoutName.TabIndex = 0;
            //
            // lblWorkoutDate
            //
            lblWorkoutDate.AutoSize = true;
            lblWorkoutDate.Font = new Font("Segoe UI", 9F);
            lblWorkoutDate.ForeColor = Color.FromArgb(142, 154, 145);
            lblWorkoutDate.Location = new Point(19, 84);
            lblWorkoutDate.Name = "lblWorkoutDate";
            lblWorkoutDate.Text = "Date";
            //
            // boxWorkoutDate
            //
            boxWorkoutDate.BackColor = Color.FromArgb(22, 28, 24);
            boxWorkoutDate.Controls.Add(dtpWorkoutDate);
            boxWorkoutDate.CornerRadius = 10;
            boxWorkoutDate.HighlightOnFocus = true;
            boxWorkoutDate.Location = new Point(19, 102);
            boxWorkoutDate.Name = "boxWorkoutDate";
            boxWorkoutDate.Size = new Size(280, 36);
            boxWorkoutDate.TabIndex = 1;
            //
            // dtpWorkoutDate
            //
            dtpWorkoutDate.CustomFormat = "yyyy-MM-dd";
            dtpWorkoutDate.Font = new Font("Segoe UI", 10F);
            dtpWorkoutDate.Format = DateTimePickerFormat.Custom;
            dtpWorkoutDate.Location = new Point(10, 6);
            dtpWorkoutDate.Name = "dtpWorkoutDate";
            dtpWorkoutDate.Size = new Size(262, 24);
            dtpWorkoutDate.TabIndex = 0;
            //
            // lblSets
            //
            lblSets.AutoSize = true;
            lblSets.Font = new Font("Segoe UI", 9F);
            lblSets.ForeColor = Color.FromArgb(142, 154, 145);
            lblSets.Location = new Point(19, 146);
            lblSets.Name = "lblSets";
            lblSets.Text = "Sets";
            //
            // boxSets
            //
            boxSets.BackColor = Color.FromArgb(22, 28, 24);
            boxSets.Controls.Add(txtSets);
            boxSets.CornerRadius = 10;
            boxSets.HighlightOnFocus = true;
            boxSets.Location = new Point(19, 164);
            boxSets.Name = "boxSets";
            boxSets.Size = new Size(88, 36);
            boxSets.TabIndex = 2;
            //
            // txtSets
            //
            txtSets.BackColor = Color.FromArgb(22, 28, 24);
            txtSets.BorderStyle = BorderStyle.None;
            txtSets.Font = new Font("Segoe UI", 10F);
            txtSets.ForeColor = Color.FromArgb(234, 239, 235);
            txtSets.Location = new Point(12, 9);
            txtSets.MaxLength = 4;
            txtSets.Name = "txtSets";
            txtSets.Size = new Size(64, 18);
            txtSets.TabIndex = 0;
            //
            // lblReps
            //
            lblReps.AutoSize = true;
            lblReps.Font = new Font("Segoe UI", 9F);
            lblReps.ForeColor = Color.FromArgb(142, 154, 145);
            lblReps.Location = new Point(115, 146);
            lblReps.Name = "lblReps";
            lblReps.Text = "Reps";
            //
            // boxReps
            //
            boxReps.BackColor = Color.FromArgb(22, 28, 24);
            boxReps.Controls.Add(txtReps);
            boxReps.CornerRadius = 10;
            boxReps.HighlightOnFocus = true;
            boxReps.Location = new Point(115, 164);
            boxReps.Name = "boxReps";
            boxReps.Size = new Size(88, 36);
            boxReps.TabIndex = 3;
            //
            // txtReps
            //
            txtReps.BackColor = Color.FromArgb(22, 28, 24);
            txtReps.BorderStyle = BorderStyle.None;
            txtReps.Font = new Font("Segoe UI", 10F);
            txtReps.ForeColor = Color.FromArgb(234, 239, 235);
            txtReps.Location = new Point(12, 9);
            txtReps.MaxLength = 4;
            txtReps.Name = "txtReps";
            txtReps.Size = new Size(64, 18);
            txtReps.TabIndex = 0;
            //
            // lblWeight
            //
            lblWeight.AutoSize = true;
            lblWeight.Font = new Font("Segoe UI", 9F);
            lblWeight.ForeColor = Color.FromArgb(142, 154, 145);
            lblWeight.Location = new Point(211, 146);
            lblWeight.Name = "lblWeight";
            lblWeight.Text = "Weight (kg)";
            //
            // boxWeight
            //
            boxWeight.BackColor = Color.FromArgb(22, 28, 24);
            boxWeight.Controls.Add(txtWeight);
            boxWeight.CornerRadius = 10;
            boxWeight.HighlightOnFocus = true;
            boxWeight.Location = new Point(211, 164);
            boxWeight.Name = "boxWeight";
            boxWeight.Size = new Size(88, 36);
            boxWeight.TabIndex = 4;
            //
            // txtWeight
            //
            txtWeight.BackColor = Color.FromArgb(22, 28, 24);
            txtWeight.BorderStyle = BorderStyle.None;
            txtWeight.Font = new Font("Segoe UI", 10F);
            txtWeight.ForeColor = Color.FromArgb(234, 239, 235);
            txtWeight.Location = new Point(12, 9);
            txtWeight.MaxLength = 10;
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(64, 18);
            txtWeight.TabIndex = 0;
            //
            // btnAdd
            //
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAdd.Location = new Point(19, 214);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(88, 36);
            btnAdd.Style = PillStyle.Primary;
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add";
            btnAdd.Click += btnAdd_Click;
            //
            // btnEdit
            //
            btnEdit.Location = new Point(115, 214);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(88, 36);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Edit";
            btnEdit.Click += btnEdit_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(211, 214);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(88, 36);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            //
            // btnClear
            //
            btnClear.CornerRadius = 10;
            btnClear.Location = new Point(19, 258);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(280, 32);
            btnClear.Style = PillStyle.Ghost;
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear form";
            btnClear.Click += btnClear_Click;
            //
            // lblSearch
            //
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(142, 154, 145);
            lblSearch.Location = new Point(19, 306);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "SEARCH HISTORY";
            //
            // boxSearch
            //
            boxSearch.BackColor = Color.FromArgb(22, 28, 24);
            boxSearch.Controls.Add(txtSearch);
            boxSearch.CornerRadius = 10;
            boxSearch.HighlightOnFocus = true;
            boxSearch.Location = new Point(19, 326);
            boxSearch.Name = "boxSearch";
            boxSearch.Size = new Size(280, 36);
            boxSearch.TabIndex = 9;
            //
            // txtSearch
            //
            txtSearch.BackColor = Color.FromArgb(22, 28, 24);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.FromArgb(234, 239, 235);
            txtSearch.Location = new Point(12, 9);
            txtSearch.MaxLength = 100;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Workout name, e.g. bench";
            txtSearch.Size = new Size(256, 18);
            txtSearch.TabIndex = 0;
            //
            // btnSearch
            //
            btnSearch.Location = new Point(19, 370);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(136, 32);
            btnSearch.TabIndex = 10;
            btnSearch.Text = "Search";
            btnSearch.Click += btnSearch_Click;
            //
            // btnShowAll
            //
            btnShowAll.Location = new Point(163, 370);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(136, 32);
            btnShowAll.TabIndex = 11;
            btnShowAll.Text = "Show all";
            btnShowAll.Click += btnShowAll_Click;
            //
            // pnlLastTimeCard  (dashed card with the "last time" answer)
            //
            pnlLastTimeCard.BackColor = Color.FromArgb(20, 26, 22);
            pnlLastTimeCard.Controls.Add(lblLastTimeTitle);
            pnlLastTimeCard.Controls.Add(lblLastTime);
            pnlLastTimeCard.CornerRadius = 12;
            pnlLastTimeCard.DashedBorder = true;
            pnlLastTimeCard.Location = new Point(19, 418);
            pnlLastTimeCard.Name = "pnlLastTimeCard";
            pnlLastTimeCard.Size = new Size(280, 96);
            pnlLastTimeCard.TabStop = false;
            //
            // lblLastTimeTitle
            //
            lblLastTimeTitle.AutoSize = true;
            lblLastTimeTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLastTimeTitle.ForeColor = Color.FromArgb(142, 154, 145);
            lblLastTimeTitle.Location = new Point(14, 12);
            lblLastTimeTitle.Name = "lblLastTimeTitle";
            lblLastTimeTitle.Text = "LAST TIME";
            //
            // lblLastTime
            //
            lblLastTime.Font = new Font("Segoe UI", 9F);
            lblLastTime.ForeColor = Color.FromArgb(142, 154, 145);
            lblLastTime.Location = new Point(14, 32);
            lblLastTime.Name = "lblLastTime";
            lblLastTime.Size = new Size(254, 58);
            lblLastTime.Text = "";
            //
            // pnlBodyInputs  (everything for logging body weight; hidden until chosen)
            //
            pnlBodyInputs.Controls.Add(lblBodySection);
            pnlBodyInputs.Controls.Add(lblBodyDate);
            pnlBodyInputs.Controls.Add(boxBodyDate);
            pnlBodyInputs.Controls.Add(lblBodyWeight);
            pnlBodyInputs.Controls.Add(boxBodyWeight);
            pnlBodyInputs.Controls.Add(btnAddBodyWeight);
            pnlBodyInputs.Controls.Add(btnDeleteBodyWeight);
            pnlBodyInputs.Controls.Add(pnlBodyTipCard);
            pnlBodyInputs.Location = new Point(1, 152);
            pnlBodyInputs.Name = "pnlBodyInputs";
            pnlBodyInputs.Size = new Size(318, 520);
            pnlBodyInputs.TabIndex = 3;
            pnlBodyInputs.Visible = false;
            //
            // lblBodySection
            //
            lblBodySection.AutoSize = true;
            lblBodySection.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblBodySection.ForeColor = Color.FromArgb(142, 154, 145);
            lblBodySection.Location = new Point(19, 0);
            lblBodySection.Name = "lblBodySection";
            lblBodySection.Text = "LOG BODY WEIGHT";
            //
            // lblBodyDate
            //
            lblBodyDate.AutoSize = true;
            lblBodyDate.Font = new Font("Segoe UI", 9F);
            lblBodyDate.ForeColor = Color.FromArgb(142, 154, 145);
            lblBodyDate.Location = new Point(19, 22);
            lblBodyDate.Name = "lblBodyDate";
            lblBodyDate.Text = "Date";
            //
            // boxBodyDate
            //
            boxBodyDate.BackColor = Color.FromArgb(22, 28, 24);
            boxBodyDate.Controls.Add(dtpBodyDate);
            boxBodyDate.CornerRadius = 10;
            boxBodyDate.HighlightOnFocus = true;
            boxBodyDate.Location = new Point(19, 40);
            boxBodyDate.Name = "boxBodyDate";
            boxBodyDate.Size = new Size(280, 36);
            boxBodyDate.TabIndex = 0;
            //
            // dtpBodyDate
            //
            dtpBodyDate.CustomFormat = "yyyy-MM-dd";
            dtpBodyDate.Font = new Font("Segoe UI", 10F);
            dtpBodyDate.Format = DateTimePickerFormat.Custom;
            dtpBodyDate.Location = new Point(10, 6);
            dtpBodyDate.Name = "dtpBodyDate";
            dtpBodyDate.Size = new Size(262, 24);
            dtpBodyDate.TabIndex = 0;
            //
            // lblBodyWeight
            //
            lblBodyWeight.AutoSize = true;
            lblBodyWeight.Font = new Font("Segoe UI", 9F);
            lblBodyWeight.ForeColor = Color.FromArgb(142, 154, 145);
            lblBodyWeight.Location = new Point(19, 84);
            lblBodyWeight.Name = "lblBodyWeight";
            lblBodyWeight.Text = "Body weight (kg)";
            //
            // boxBodyWeight
            //
            boxBodyWeight.BackColor = Color.FromArgb(22, 28, 24);
            boxBodyWeight.Controls.Add(txtBodyWeight);
            boxBodyWeight.CornerRadius = 10;
            boxBodyWeight.HighlightOnFocus = true;
            boxBodyWeight.Location = new Point(19, 102);
            boxBodyWeight.Name = "boxBodyWeight";
            boxBodyWeight.Size = new Size(280, 36);
            boxBodyWeight.TabIndex = 1;
            //
            // txtBodyWeight
            //
            txtBodyWeight.BackColor = Color.FromArgb(22, 28, 24);
            txtBodyWeight.BorderStyle = BorderStyle.None;
            txtBodyWeight.Font = new Font("Segoe UI", 10F);
            txtBodyWeight.ForeColor = Color.FromArgb(234, 239, 235);
            txtBodyWeight.Location = new Point(12, 9);
            txtBodyWeight.MaxLength = 10;
            txtBodyWeight.Name = "txtBodyWeight";
            txtBodyWeight.PlaceholderText = "e.g. 78.5";
            txtBodyWeight.Size = new Size(256, 18);
            txtBodyWeight.TabIndex = 0;
            //
            // btnAddBodyWeight
            //
            btnAddBodyWeight.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAddBodyWeight.Location = new Point(19, 152);
            btnAddBodyWeight.Name = "btnAddBodyWeight";
            btnAddBodyWeight.Size = new Size(136, 36);
            btnAddBodyWeight.Style = PillStyle.Primary;
            btnAddBodyWeight.TabIndex = 2;
            btnAddBodyWeight.Text = "Add";
            btnAddBodyWeight.Click += btnAddBodyWeight_Click;
            //
            // btnDeleteBodyWeight
            //
            btnDeleteBodyWeight.Location = new Point(163, 152);
            btnDeleteBodyWeight.Name = "btnDeleteBodyWeight";
            btnDeleteBodyWeight.Size = new Size(136, 36);
            btnDeleteBodyWeight.TabIndex = 3;
            btnDeleteBodyWeight.Text = "Delete";
            btnDeleteBodyWeight.Click += btnDeleteBodyWeight_Click;
            //
            // pnlBodyTipCard
            //
            pnlBodyTipCard.BackColor = Color.FromArgb(20, 26, 22);
            pnlBodyTipCard.Controls.Add(lblBodyTipTitle);
            pnlBodyTipCard.Controls.Add(lblBodyTip);
            pnlBodyTipCard.CornerRadius = 12;
            pnlBodyTipCard.DashedBorder = true;
            pnlBodyTipCard.Location = new Point(19, 206);
            pnlBodyTipCard.Name = "pnlBodyTipCard";
            pnlBodyTipCard.Size = new Size(280, 96);
            pnlBodyTipCard.TabStop = false;
            //
            // lblBodyTipTitle
            //
            lblBodyTipTitle.AutoSize = true;
            lblBodyTipTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblBodyTipTitle.ForeColor = Color.FromArgb(142, 154, 145);
            lblBodyTipTitle.Location = new Point(14, 12);
            lblBodyTipTitle.Name = "lblBodyTipTitle";
            lblBodyTipTitle.Text = "TIP";
            //
            // lblBodyTip
            //
            lblBodyTip.Font = new Font("Segoe UI", 9F);
            lblBodyTip.ForeColor = Color.FromArgb(142, 154, 145);
            lblBodyTip.Location = new Point(14, 32);
            lblBodyTip.Name = "lblBodyTip";
            lblBodyTip.Size = new Size(254, 58);
            lblBodyTip.Text = "Weigh yourself at the same time of day, for example every morning, so the numbers are fair to compare.";
            //
            // pnlMain  (right card with the table)
            //
            pnlMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMain.BackColor = Color.FromArgb(18, 23, 20);
            pnlMain.Controls.Add(logoMain);
            pnlMain.Controls.Add(lblMainTitle);
            pnlMain.Controls.Add(lblMainSubtitle);
            pnlMain.Controls.Add(btnNewWorkout);
            pnlMain.Controls.Add(pnlHeaderLine);
            pnlMain.Controls.Add(dgvWorkouts);
            pnlMain.Controls.Add(dgvBodyWeights);
            pnlMain.Controls.Add(lblFooter);
            pnlMain.Location = new Point(352, 16);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(812, 688);
            pnlMain.TabIndex = 1;
            //
            // logoMain
            //
            logoMain.Location = new Point(20, 18);
            logoMain.Name = "logoMain";
            logoMain.Size = new Size(36, 36);
            logoMain.TabStop = false;
            //
            // lblMainTitle
            //
            lblMainTitle.AutoSize = true;
            lblMainTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMainTitle.Location = new Point(66, 15);
            lblMainTitle.Name = "lblMainTitle";
            lblMainTitle.Text = "Workout history";
            //
            // lblMainSubtitle
            //
            lblMainSubtitle.AutoSize = true;
            lblMainSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblMainSubtitle.ForeColor = Color.FromArgb(142, 154, 145);
            lblMainSubtitle.Location = new Point(67, 38);
            lblMainSubtitle.Name = "lblMainSubtitle";
            lblMainSubtitle.Text = "Newest first · click a row to edit or delete";
            //
            // btnNewWorkout  (same action as "Clear form")
            //
            btnNewWorkout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewWorkout.CornerRadius = 10;
            btnNewWorkout.Location = new Point(652, 18);
            btnNewWorkout.Name = "btnNewWorkout";
            btnNewWorkout.Size = new Size(140, 36);
            btnNewWorkout.Style = PillStyle.Ghost;
            btnNewWorkout.TabIndex = 0;
            btnNewWorkout.Text = "+   New workout";
            btnNewWorkout.Click += btnClear_Click;
            //
            // pnlHeaderLine  (thin line under the header)
            //
            pnlHeaderLine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeaderLine.BackColor = Color.FromArgb(38, 46, 40);
            pnlHeaderLine.Location = new Point(1, 72);
            pnlHeaderLine.Name = "pnlHeaderLine";
            pnlHeaderLine.Size = new Size(810, 1);
            //
            // dgvWorkouts
            //
            dgvWorkouts.AllowUserToAddRows = false;
            dgvWorkouts.AllowUserToDeleteRows = false;
            dgvWorkouts.AllowUserToResizeRows = false;
            dgvWorkouts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvWorkouts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWorkouts.Location = new Point(20, 88);
            dgvWorkouts.MultiSelect = false;
            dgvWorkouts.Name = "dgvWorkouts";
            dgvWorkouts.ReadOnly = true;
            dgvWorkouts.RowHeadersVisible = false;
            dgvWorkouts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWorkouts.Size = new Size(772, 552);
            dgvWorkouts.TabIndex = 1;
            dgvWorkouts.CellClick += dgvWorkouts_CellClick;
            dgvWorkouts.DataBindingComplete += dgvWorkouts_DataBindingComplete;
            //
            // dgvBodyWeights  (same place as dgvWorkouts; hidden until chosen)
            //
            dgvBodyWeights.AllowUserToAddRows = false;
            dgvBodyWeights.AllowUserToDeleteRows = false;
            dgvBodyWeights.AllowUserToResizeRows = false;
            dgvBodyWeights.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBodyWeights.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBodyWeights.Location = new Point(20, 88);
            dgvBodyWeights.MultiSelect = false;
            dgvBodyWeights.Name = "dgvBodyWeights";
            dgvBodyWeights.ReadOnly = true;
            dgvBodyWeights.RowHeadersVisible = false;
            dgvBodyWeights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBodyWeights.Size = new Size(772, 552);
            dgvBodyWeights.TabIndex = 2;
            dgvBodyWeights.Visible = false;
            dgvBodyWeights.CellClick += dgvBodyWeights_CellClick;
            dgvBodyWeights.DataBindingComplete += dgvBodyWeights_DataBindingComplete;
            //
            // lblFooter
            //
            lblFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblFooter.Font = new Font("Segoe UI", 8.5F);
            lblFooter.ForeColor = Color.FromArgb(142, 154, 145);
            lblFooter.Location = new Point(20, 652);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(772, 20);
            lblFooter.Text = "Your data stays on this computer, in the file fittrack.db.";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 15, 12);
            ClientSize = new Size(1180, 720);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlMain);
            Font = new Font("Segoe UI", 9.75F);
            ForeColor = Color.FromArgb(234, 239, 235);
            MinimumSize = new Size(1000, 760);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FitTrack - Workout and Weight Tracker";
            Load += MainForm_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlWorkoutInputs.ResumeLayout(false);
            pnlWorkoutInputs.PerformLayout();
            boxWorkoutName.ResumeLayout(false);
            boxWorkoutName.PerformLayout();
            boxWorkoutDate.ResumeLayout(false);
            boxSets.ResumeLayout(false);
            boxSets.PerformLayout();
            boxReps.ResumeLayout(false);
            boxReps.PerformLayout();
            boxWeight.ResumeLayout(false);
            boxWeight.PerformLayout();
            boxSearch.ResumeLayout(false);
            boxSearch.PerformLayout();
            pnlLastTimeCard.ResumeLayout(false);
            pnlLastTimeCard.PerformLayout();
            pnlBodyInputs.ResumeLayout(false);
            pnlBodyInputs.PerformLayout();
            boxBodyDate.ResumeLayout(false);
            boxBodyWeight.ResumeLayout(false);
            boxBodyWeight.PerformLayout();
            pnlBodyTipCard.ResumeLayout(false);
            pnlBodyTipCard.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWorkouts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBodyWeights).EndInit();
            ResumeLayout(false);
        }

        #endregion

        // Left card
        private RoundedPanel pnlSidebar;
        private LogoIcon logoSidebar;
        private Label lblAppTitle;
        private Label lblStatusDot;
        private Label lblAppSubtitle;
        private Label lblViewSection;
        private PillButton btnShowWorkouts;
        private PillButton btnShowBodyWeight;

        // Workout inputs
        private Panel pnlWorkoutInputs;
        private Label lblAddSection;
        private Label lblWorkoutName;
        private RoundedPanel boxWorkoutName;
        private TextBox txtWorkoutName;
        private Label lblWorkoutDate;
        private RoundedPanel boxWorkoutDate;
        private DarkDatePicker dtpWorkoutDate;
        private Label lblSets;
        private RoundedPanel boxSets;
        private TextBox txtSets;
        private Label lblReps;
        private RoundedPanel boxReps;
        private TextBox txtReps;
        private Label lblWeight;
        private RoundedPanel boxWeight;
        private TextBox txtWeight;
        private PillButton btnAdd;
        private PillButton btnEdit;
        private PillButton btnDelete;
        private PillButton btnClear;
        private Label lblSearch;
        private RoundedPanel boxSearch;
        private TextBox txtSearch;
        private PillButton btnSearch;
        private PillButton btnShowAll;
        private RoundedPanel pnlLastTimeCard;
        private Label lblLastTimeTitle;
        private Label lblLastTime;

        // Body-weight inputs
        private Panel pnlBodyInputs;
        private Label lblBodySection;
        private Label lblBodyDate;
        private RoundedPanel boxBodyDate;
        private DarkDatePicker dtpBodyDate;
        private Label lblBodyWeight;
        private RoundedPanel boxBodyWeight;
        private TextBox txtBodyWeight;
        private PillButton btnAddBodyWeight;
        private PillButton btnDeleteBodyWeight;
        private RoundedPanel pnlBodyTipCard;
        private Label lblBodyTipTitle;
        private Label lblBodyTip;

        // Right card
        private RoundedPanel pnlMain;
        private LogoIcon logoMain;
        private Label lblMainTitle;
        private Label lblMainSubtitle;
        private PillButton btnNewWorkout;
        private Panel pnlHeaderLine;
        private DataGridView dgvWorkouts;
        private DataGridView dgvBodyWeights;
        private Label lblFooter;
    }
}
