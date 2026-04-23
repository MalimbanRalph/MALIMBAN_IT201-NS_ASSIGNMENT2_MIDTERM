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
    public partial class FocusTimerForm : Form
    {
        private int totalSeconds = 0;
        private int remainingSeconds = 0;

        public FocusTimerForm()
        {
            InitializeComponent();
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtMinutes.Text))
                {
                    MessageBox.Show("Please enter the time in minutes.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Try to parse the input
                if (!int.TryParse(txtMinutes.Text, out int minutes) || minutes <= 0)
                {
                    MessageBox.Show("Please enter a valid positive number for minutes.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Calculate total seconds
                totalSeconds = minutes * 60;
                remainingSeconds = totalSeconds;

                // Disable input and start button
                txtMinutes.Enabled = false;
                btnStart.Enabled = false;
                btnStop.Enabled = true;

                // Start the timer
                timer1.Start();
                UpdateTimerDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            try
            {
                // Stop the timer
                timer1.Stop();

                // Reset UI
                txtMinutes.Enabled = true;
                btnStart.Enabled = true;
                btnStop.Enabled = false;

                // Reset display
                lblTimer.Text = "00:00";
                totalSeconds = 0;
                remainingSeconds = 0;

                MessageBox.Show("Timer stopped.", "Timer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                remainingSeconds--;

                if (remainingSeconds <= 0)
                {
                    timer1.Stop();
                    lblTimer.Text = "00:00";
                    txtMinutes.Enabled = true;
                    btnStart.Enabled = true;
                    btnStop.Enabled = false;
                    totalSeconds = 0;
                    remainingSeconds = 0;

                    MessageBox.Show("Time's up! Great job focusing!", "Timer Finished", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    UpdateTimerDisplay();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTimerDisplay()
        {
            int minutes = remainingSeconds / 60;
            int seconds = remainingSeconds % 60;
            lblTimer.Text = $"{minutes:D2}:{seconds:D2}";
        }
    }
}
