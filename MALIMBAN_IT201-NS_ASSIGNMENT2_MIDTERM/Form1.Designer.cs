namespace MALIMBAN_IT201_NS_ASSIGNMENT2_MIDTERM
{
    partial class MDIProductivityDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.dashboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dailyPlannerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.habitTrackerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.notesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.focusTimerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.windowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripButtonDailyPlanner = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonHabitTracker = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonNotes = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonFocusTimer = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButtonAbout = new System.Windows.Forms.ToolStripButton();

            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();

            // menuStrip1
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dashboardToolStripMenuItem,
            this.windowToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";

            // toolStrip1
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButtonDailyPlanner,
            this.toolStripButtonHabitTracker,
            this.toolStripButtonNotes,
            this.toolStripButtonFocusTimer,
            this.toolStripSeparator1,
            this.toolStripButtonAbout});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";

            // dashboardToolStripMenuItem
            this.dashboardToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dailyPlannerToolStripMenuItem,
            this.habitTrackerToolStripMenuItem,
            this.notesToolStripMenuItem,
            this.focusTimerToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            this.dashboardToolStripMenuItem.Size = new System.Drawing.Size(75, 20);
            this.dashboardToolStripMenuItem.Text = "Dashboard";

            // dailyPlannerToolStripMenuItem
            this.dailyPlannerToolStripMenuItem.Name = "dailyPlannerToolStripMenuItem";
            this.dailyPlannerToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.dailyPlannerToolStripMenuItem.Text = "Daily Planner";
            this.dailyPlannerToolStripMenuItem.Click += new System.EventHandler(this.DailyPlannerToolStripMenuItem_Click);

            // habitTrackerToolStripMenuItem
            this.habitTrackerToolStripMenuItem.Name = "habitTrackerToolStripMenuItem";
            this.habitTrackerToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.habitTrackerToolStripMenuItem.Text = "Habit Tracker";
            this.habitTrackerToolStripMenuItem.Click += new System.EventHandler(this.HabitTrackerToolStripMenuItem_Click);

            // notesToolStripMenuItem
            this.notesToolStripMenuItem.Name = "notesToolStripMenuItem";
            this.notesToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.notesToolStripMenuItem.Text = "Notes / Journal";
            this.notesToolStripMenuItem.Click += new System.EventHandler(this.NotesToolStripMenuItem_Click);

            // focusTimerToolStripMenuItem
            this.focusTimerToolStripMenuItem.Name = "focusTimerToolStripMenuItem";
            this.focusTimerToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.focusTimerToolStripMenuItem.Text = "Focus Timer";
            this.focusTimerToolStripMenuItem.Click += new System.EventHandler(this.FocusTimerToolStripMenuItem_Click);

            // exitToolStripMenuItem
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItem_Click);

            // windowToolStripMenuItem
            this.windowToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cascadeToolStripMenuItem,
            this.tileHorizontalToolStripMenuItem,
            this.tileVerticalToolStripMenuItem});
            this.windowToolStripMenuItem.Name = "windowToolStripMenuItem";
            this.windowToolStripMenuItem.Size = new System.Drawing.Size(63, 20);
            this.windowToolStripMenuItem.Text = "Window";

            // cascadeToolStripMenuItem
            this.cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            this.cascadeToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cascadeToolStripMenuItem.Text = "Cascade";
            this.cascadeToolStripMenuItem.Click += new System.EventHandler(this.CascadeToolStripMenuItem_Click);

            // tileHorizontalToolStripMenuItem
            this.tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
            this.tileHorizontalToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.tileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
            this.tileHorizontalToolStripMenuItem.Click += new System.EventHandler(this.TileHorizontalToolStripMenuItem_Click);

            // tileVerticalToolStripMenuItem
            this.tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
            this.tileVerticalToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.tileVerticalToolStripMenuItem.Text = "Tile Vertical";
            this.tileVerticalToolStripMenuItem.Click += new System.EventHandler(this.TileVerticalToolStripMenuItem_Click);

            // helpToolStripMenuItem
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";

            // aboutToolStripMenuItem
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(107, 22);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.AboutToolStripMenuItem_Click);

            // toolStripButtonDailyPlanner
            this.toolStripButtonDailyPlanner.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonDailyPlanner.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonDailyPlanner.Name = "toolStripButtonDailyPlanner";
            this.toolStripButtonDailyPlanner.Size = new System.Drawing.Size(80, 22);
            this.toolStripButtonDailyPlanner.Text = "Daily Planner";
            this.toolStripButtonDailyPlanner.Click += new System.EventHandler(this.DailyPlannerToolStripMenuItem_Click);

            // toolStripButtonHabitTracker
            this.toolStripButtonHabitTracker.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonHabitTracker.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonHabitTracker.Name = "toolStripButtonHabitTracker";
            this.toolStripButtonHabitTracker.Size = new System.Drawing.Size(88, 22);
            this.toolStripButtonHabitTracker.Text = "Habit Tracker";
            this.toolStripButtonHabitTracker.Click += new System.EventHandler(this.HabitTrackerToolStripMenuItem_Click);

            // toolStripButtonNotes
            this.toolStripButtonNotes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonNotes.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonNotes.Name = "toolStripButtonNotes";
            this.toolStripButtonNotes.Size = new System.Drawing.Size(76, 22);
            this.toolStripButtonNotes.Text = "Notes / Journal";
            this.toolStripButtonNotes.Click += new System.EventHandler(this.NotesToolStripMenuItem_Click);

            // toolStripButtonFocusTimer
            this.toolStripButtonFocusTimer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonFocusTimer.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonFocusTimer.Name = "toolStripButtonFocusTimer";
            this.toolStripButtonFocusTimer.Size = new System.Drawing.Size(77, 22);
            this.toolStripButtonFocusTimer.Text = "Focus Timer";
            this.toolStripButtonFocusTimer.Click += new System.EventHandler(this.FocusTimerToolStripMenuItem_Click);

            // toolStripSeparator1
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);

            // toolStripButtonAbout
            this.toolStripButtonAbout.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonAbout.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonAbout.Name = "toolStripButtonAbout";
            this.toolStripButtonAbout.Size = new System.Drawing.Size(48, 22);
            this.toolStripButtonAbout.Text = "About";
            this.toolStripButtonAbout.Click += new System.EventHandler(this.AboutToolStripMenuItem_Click);

            // MDIProductivityDashboard
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MDIProductivityDashboard";
            this.Text = "Productivity & Habit Tracker - MDI System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripMenuItem dashboardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dailyPlannerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem habitTrackerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem notesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem focusTimerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem windowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascadeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton toolStripButtonDailyPlanner;
        private System.Windows.Forms.ToolStripButton toolStripButtonHabitTracker;
        private System.Windows.Forms.ToolStripButton toolStripButtonNotes;
        private System.Windows.Forms.ToolStripButton toolStripButtonFocusTimer;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton toolStripButtonAbout;
    }
}

