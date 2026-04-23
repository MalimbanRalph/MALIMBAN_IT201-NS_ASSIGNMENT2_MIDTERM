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
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }

        private void BtnAddHabit_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtHabitName.Text))
                {
                    MessageBox.Show("Please enter a habit name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get habit name
                string habitName = txtHabitName.Text.Trim();

                // Check for duplicates
                if (lstHabits.Items.Contains(habitName))
                {
                    MessageBox.Show("This habit already exists.", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Add to list
                lstHabits.Items.Add(habitName);

                // Clear input
                txtHabitName.Clear();
                txtHabitName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            try
            {
                txtHabitName.Clear();
                txtHabitName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMarkDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstHabits.SelectedIndex >= 0)
                {
                    // Get the selected habit
                    string selectedHabit = lstHabits.SelectedItem.ToString();

                    // Add to completed habits
                    if (!lstCompletedHabits.Items.Contains(selectedHabit))
                    {
                        lstCompletedHabits.Items.Add(selectedHabit);
                    }

                    // Remove from active habits
                    lstHabits.Items.RemoveAt(lstHabits.SelectedIndex);
                }
                else
                {
                    MessageBox.Show("Please select a habit to mark as done.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
