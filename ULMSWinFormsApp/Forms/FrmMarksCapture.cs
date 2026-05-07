using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmMarksCapture : Form
    {
        public FrmMarksCapture()
        {
            InitializeComponent();
        }

        private void btnCalculateResults_Click(object sender, EventArgs e)
        {
            // Intentional weak validation and faulty average logic for testing purposes
            MarkRecord record = new MarkRecord();

            if (!int.TryParse(txtSubject1.Text, out int mark1))
            {
                MessageBox.Show("Please enter a valid number for mark 1!",
                   "Invalid Input",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning);
                return;
            }
            if (mark1 < 0 || mark1 > 100)
            {
                MessageBox.Show("Please enter a number in the range from 0 to 100",
                    "Invalid Input", 
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSubject2.Text, out int mark2))
            {
                MessageBox.Show("Please enter a valid number for mark 2!",
                   "Invalid Input",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning);
                return;
            }

            if (mark2 < 0 || mark2 > 100)
            {
                MessageBox.Show("Please enter a number in the range from 0 to 100",
                    "Invalid Input",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSubject3.Text, out int mark3))
            {
                MessageBox.Show("Please enter a valid number for mark 3!",
                   "Invalid Input",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning);
                return;
            }
            if (mark3 < 0 || mark3 > 100)
            {
                MessageBox.Show("Please enter a number in the range from 0 to 100",
                    "Invalid Input",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning);
                return;
            }

            record.StudentId = txtMarkStudentId.Text;
            record.StudentName = txtMarkStudentName.Text;
            record.Subject1 = Convert.ToDouble(txtSubject1.Text);
            record.Subject2 = Convert.ToDouble(txtSubject2.Text);
            record.Subject3 = Convert.ToDouble(txtSubject3.Text);

            // Intentional faulty calculation
            record.Average = (record.Subject1 + record.Subject2 + record.Subject3) / 3;

            if (record.Average >= 50)
            {
                record.ResultStatus = "PASS";
            }
            else
            {
                record.ResultStatus = "FAIL";
            }

            DataStore.Marks[record.StudentId] = record; 

            txtMarksOutput.Text =
                "Marks processed successfully!" + Environment.NewLine +
                "Student ID: " + record.StudentId + Environment.NewLine +
                "Student Name: " + record.StudentName + Environment.NewLine +
                "Subject 1: " + record.Subject1 + Environment.NewLine +
                "Subject 2: " + record.Subject2 + Environment.NewLine +
                "Subject 3: " + record.Subject3 + Environment.NewLine +
                "Average: " + Math.Round(record.Average,2)+ Environment.NewLine +
                "Final Result: " + record.ResultStatus;
        }

        private void btnClearMarks_Click(object sender, EventArgs e)
        {
            txtMarkStudentId.Clear();
            txtMarkStudentName.Clear();
            txtSubject1.Clear();
            txtSubject2.Clear();
            txtSubject3.Clear();
            txtMarksOutput.Clear();
            txtMarkStudentId.Focus();
        }

        private void btnBackMarks_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
