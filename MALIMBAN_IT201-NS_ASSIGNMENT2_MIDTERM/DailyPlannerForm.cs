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
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
        }

        private void BtnAddTask_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtTaskName.Text))
                {
                    MessageBox.Show("Please enter a task name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get task details
                string taskName = txtTaskName.Text.Trim();
                string priority = cbPriority.SelectedItem.ToString();

                // Create task entry
                string taskEntry = $"[{priority}] {taskName}";

                // Add to list
                lstTasks.Items.Add(taskEntry);

                // Clear input
                txtTaskName.Clear();
                cbPriority.SelectedIndex = 1;
                txtTaskName.Focus();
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
                txtTaskName.Clear();
                cbPriority.SelectedIndex = 1;
                txtTaskName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteTask_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstTasks.SelectedIndex >= 0)
                {
                    lstTasks.Items.RemoveAt(lstTasks.SelectedIndex);
                }
                else
                {
                    MessageBox.Show("Please select a task to delete.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
