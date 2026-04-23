using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MALIMBAN_IT201_NS_ASSIGNMENT2_MIDTERM
{
    public partial class MDIProductivityDashboard : Form
    {
        // Child form instances to prevent duplicates
        private DailyPlannerForm dailyPlannerForm = null;
        private HabitTrackerForm habitTrackerForm = null;
        private NotesForm notesForm = null;
        private FocusTimerForm focusTimerForm = null;
        private AboutForm aboutForm = null;

        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        // Daily Planner menu and toolbar click
        private void DailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dailyPlannerForm == null || dailyPlannerForm.IsDisposed)
            {
                dailyPlannerForm = new DailyPlannerForm();
                dailyPlannerForm.MdiParent = this;
                dailyPlannerForm.FormClosed += (s, ea) => dailyPlannerForm = null;
                dailyPlannerForm.Show();
            }
            else
            {
                dailyPlannerForm.Focus();
            }
        }

        // Habit Tracker menu and toolbar click
        private void HabitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (habitTrackerForm == null || habitTrackerForm.IsDisposed)
            {
                habitTrackerForm = new HabitTrackerForm();
                habitTrackerForm.MdiParent = this;
                habitTrackerForm.FormClosed += (s, ea) => habitTrackerForm = null;
                habitTrackerForm.Show();
            }
            else
            {
                habitTrackerForm.Focus();
            }
        }

        // Notes/Journal menu and toolbar click
        private void NotesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (notesForm == null || notesForm.IsDisposed)
            {
                notesForm = new NotesForm();
                notesForm.MdiParent = this;
                notesForm.FormClosed += (s, ea) => notesForm = null;
                notesForm.Show();
            }
            else
            {
                notesForm.Focus();
            }
        }

        // Focus Timer menu and toolbar click
        private void FocusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (focusTimerForm == null || focusTimerForm.IsDisposed)
            {
                focusTimerForm = new FocusTimerForm();
                focusTimerForm.MdiParent = this;
                focusTimerForm.FormClosed += (s, ea) => focusTimerForm = null;
                focusTimerForm.Show();
            }
            else
            {
                focusTimerForm.Focus();
            }
        }

        // About menu and toolbar click
        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (aboutForm == null || aboutForm.IsDisposed)
            {
                aboutForm = new AboutForm();
                aboutForm.MdiParent = this;
                aboutForm.FormClosed += (s, ea) => aboutForm = null;
                aboutForm.Show();
            }
            else
            {
                aboutForm.Focus();
            }
        }

        // Exit menu click
        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Window arrangement - Cascade
        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        // Window arrangement - Tile Horizontal
        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        // Window arrangement - Tile Vertical
        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }
    }
}
