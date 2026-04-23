namespace MALIMBAN_IT201_NS_ASSIGNMENT2_MIDTERM
{
    partial class HabitTrackerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtHabitName = new System.Windows.Forms.TextBox();
            this.btnAddHabit = new System.Windows.Forms.Button();
            this.btnMarkDone = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lstHabits = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lstCompletedHabits = new System.Windows.Forms.ListBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Habit Name:";

            // txtHabitName
            this.txtHabitName.Location = new System.Drawing.Point(20, 40);
            this.txtHabitName.Name = "txtHabitName";
            this.txtHabitName.Size = new System.Drawing.Size(300, 20);
            this.txtHabitName.TabIndex = 1;

            // btnAddHabit
            this.btnAddHabit.Location = new System.Drawing.Point(20, 80);
            this.btnAddHabit.Name = "btnAddHabit";
            this.btnAddHabit.Size = new System.Drawing.Size(75, 23);
            this.btnAddHabit.TabIndex = 2;
            this.btnAddHabit.Text = "Add Habit";
            this.btnAddHabit.UseVisualStyleBackColor = true;
            this.btnAddHabit.Click += new System.EventHandler(this.BtnAddHabit_Click);

            // btnClear
            this.btnClear.Location = new System.Drawing.Point(101, 80);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

            // btnMarkDone
            this.btnMarkDone.Location = new System.Drawing.Point(20, 120);
            this.btnMarkDone.Name = "btnMarkDone";
            this.btnMarkDone.Size = new System.Drawing.Size(75, 23);
            this.btnMarkDone.TabIndex = 4;
            this.btnMarkDone.Text = "Mark Done";
            this.btnMarkDone.UseVisualStyleBackColor = true;
            this.btnMarkDone.Click += new System.EventHandler(this.BtnMarkDone_Click);

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 160);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Active Habits:";

            // lstHabits
            this.lstHabits.FormattingEnabled = true;
            this.lstHabits.Location = new System.Drawing.Point(20, 180);
            this.lstHabits.Name = "lstHabits";
            this.lstHabits.Size = new System.Drawing.Size(300, 100);
            this.lstHabits.TabIndex = 6;

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 290);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Completed Habits:";

            // lstCompletedHabits
            this.lstCompletedHabits.FormattingEnabled = true;
            this.lstCompletedHabits.Location = new System.Drawing.Point(20, 310);
            this.lstCompletedHabits.Name = "lstCompletedHabits";
            this.lstCompletedHabits.Size = new System.Drawing.Size(300, 80);
            this.lstCompletedHabits.TabIndex = 8;

            // HabitTrackerForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(350, 410);
            this.Controls.Add(this.lstCompletedHabits);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lstHabits);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnMarkDone);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAddHabit);
            this.Controls.Add(this.txtHabitName);
            this.Controls.Add(this.label1);
            this.Name = "HabitTrackerForm";
            this.Text = "Habit Tracker";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtHabitName;
        private System.Windows.Forms.Button btnAddHabit;
        private System.Windows.Forms.Button btnMarkDone;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox lstHabits;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox lstCompletedHabits;
        private System.Windows.Forms.Button btnClear;
    }
}
