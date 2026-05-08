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

            record.StudentId = txtMarkStudentId.Text;
            record.StudentName = txtMarkStudentName.Text;
            if (!decimal.TryParse(txtSubject1.Text, out decimal s1))
            {
                MessageBox.Show("Invalid numeric value for Subject 1");
                return;
            }
            if (!decimal.TryParse(txtSubject2.Text, out decimal s2))
            {
                MessageBox.Show("Invalid numeric value for Subject 2");
                return;
            }
            if (!decimal.TryParse(txtSubject3.Text, out decimal s3))
            {
                MessageBox.Show("Invalid numeric value for Subject 3");
                return;
            }

            // Validate range 0-100
            if (s1 < 0 || s1 > 100)
            {
                MessageBox.Show("Subject 1 must be between 0 and 100");
                return;
            }
            if (s2 < 0 || s2 > 100)
            {
                MessageBox.Show("Subject 2 must be between 0 and 100");
                return;
            }
            if (s3 < 0 || s3 > 100)
            {
                MessageBox.Show("Subject 3 must be between 0 and 100");
                return;
            }

            record.Subject1 = s1;
            record.Subject2 = s2;
            record.Subject3 = s3;

            // Correct average calculation with rounding (away from zero)
            record.Average = Math.Round((record.Subject1 + record.Subject2 + record.Subject3) / 3m, 2, MidpointRounding.AwayFromZero);

            if (record.Average >= 50)
            {
                record.ResultStatus = "PASS";
            }
            else
            {
                record.ResultStatus = "FAIL";
            }

            txtMarksOutput.Text =
                "Marks processed successfully!" + Environment.NewLine +
                "Student ID: " + record.StudentId + Environment.NewLine +
                "Student Name: " + record.StudentName + Environment.NewLine +
                "Subject 1: " + record.Subject1 + Environment.NewLine +
                "Subject 2: " + record.Subject2 + Environment.NewLine +
                "Subject 3: " + record.Subject3 + Environment.NewLine +
                "Average: " + record.Average + Environment.NewLine +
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
