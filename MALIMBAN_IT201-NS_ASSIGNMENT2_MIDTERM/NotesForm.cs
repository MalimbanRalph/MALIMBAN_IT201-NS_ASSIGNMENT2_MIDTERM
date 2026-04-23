using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MALIMBAN_IT201_NS_ASSIGNMENT2_MIDTERM
{
    public partial class NotesForm : Form
    {
        private const string NotesFilePath = "notes.txt";

        public NotesForm()
        {
            InitializeComponent();
            LoadNotes();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNotes.Text))
                {
                    MessageBox.Show("Please write something before saving.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Save notes to file
                File.WriteAllText(NotesFilePath, txtNotes.Text);
                MessageBox.Show("Note saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while saving: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNotes.Text.Length > 0)
                {
                    DialogResult result = MessageBox.Show("Are you sure you want to clear the notes?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        txtNotes.Clear();
                        lblCharCount.Text = "Characters: 0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtNotes_TextChanged(object sender, EventArgs e)
        {
            try
            {
                lblCharCount.Text = $"Characters: {txtNotes.Text.Length}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNotes()
        {
            try
            {
                if (File.Exists(NotesFilePath))
                {
                    txtNotes.Text = File.ReadAllText(NotesFilePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading notes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
