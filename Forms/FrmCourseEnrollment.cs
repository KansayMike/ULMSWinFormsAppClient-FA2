using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmCourseEnrollment : Form
    {
        // File used to persist enrollments locally. Using JSON file for atomic writes.
        private static readonly string EnrollmentFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "enrollments.json");

        public FrmCourseEnrollment()
        {
            InitializeComponent();
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            // Validate required fields
            string studentId = txtEnrollStudentId.Text?.Trim();
            string studentName = txtEnrollStudentName.Text?.Trim();
            string course = cmbCourse.Text?.Trim();
            string semester = cmbSemester.Text?.Trim();

            if (string.IsNullOrEmpty(studentId) || string.IsNullOrEmpty(studentName) ||
                string.IsNullOrEmpty(course) || string.IsNullOrEmpty(semester))
            {
                MessageBox.Show("Please provide Student ID, Name, Course and Semester before enrolling.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Enrollment enrollment = new Enrollment
            {
                StudentId = studentId,
                StudentName = studentName,
                CourseName = course,
                Semester = semester
            };

            try
            {
                // Ensure data directory exists
                string dir = Path.GetDirectoryName(EnrollmentFilePath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir!);

                List<Enrollment> list = new List<Enrollment>();
                if (File.Exists(EnrollmentFilePath))
                {
                    string existing = File.ReadAllText(EnrollmentFilePath);
                    if (!string.IsNullOrWhiteSpace(existing))
                    {
                        var deserialized = JsonSerializer.Deserialize<List<Enrollment>>(existing);
                        if (deserialized != null) list = deserialized;
                    }
                }

                // Prevent duplicate enrollments (StudentId + CourseName + Semester)
                bool isDuplicate = list.Any(e =>
                    string.Equals(e.StudentId, enrollment.StudentId, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.CourseName, enrollment.CourseName, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.Semester, enrollment.Semester, StringComparison.OrdinalIgnoreCase));

                if (isDuplicate)
                {
                    MessageBox.Show("This enrollment already exists and will not be duplicated.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                list.Add(enrollment);

                // Write to temporary file then replace to ensure atomic commit
                string tempPath = EnrollmentFilePath + ".tmp";
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(list, options);
                File.WriteAllText(tempPath, json);

                if (File.Exists(EnrollmentFilePath))
                {
                    File.Replace(tempPath, EnrollmentFilePath, null);
                }
                else
                {
                    File.Move(tempPath, EnrollmentFilePath);
                }

                txtEnrollmentOutput.Text =
                    "Enrollment completed successfully!" + Environment.NewLine +
                    "Student ID: " + enrollment.StudentId + Environment.NewLine +
                    "Student Name: " + enrollment.StudentName + Environment.NewLine +
                    "Course: " + enrollment.CourseName + Environment.NewLine +
                    "Semester: " + enrollment.Semester + Environment.NewLine +
                    "(Saved to local persistence)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save enrollment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearEnrollment_Click(object sender, EventArgs e)
        {
            txtEnrollStudentId.Clear();
            txtEnrollStudentName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtEnrollmentOutput.Clear();
            txtEnrollStudentId.Focus();
        }

        private void btnBackEnrollment_Click(object sender, EventArgs e)
        {
            this.Close();
        }



    }
}
