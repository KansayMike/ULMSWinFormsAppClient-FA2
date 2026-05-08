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
    public partial class FrmStudentRegistration : Form
    {
        public FrmStudentRegistration()
        {
            InitializeComponent();
        }


        private void btnSaveStudent_Click(object sender, EventArgs e)
        {
            // Validate inputs
            string studentId = txtStudentId.Text?.Trim();
            string fullName = txtFullName.Text?.Trim();
            string email = txtEmail.Text?.Trim();
            string programme = cmbProgramme.Text?.Trim();

            if (string.IsNullOrEmpty(studentId) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Student ID and Full Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtAge.Text, out int age) || age < 0 || age > 150)
            {
                MessageBox.Show("Please enter a valid age between 0 and 150.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student student = new Student
            {
                StudentId = studentId,
                FullName = fullName,
                Email = email,
                Age = age,
                Programme = programme
            };

            try
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string studentsPath = Path.Combine(dir, "students.json");

                List<Student> list = new List<Student>();
                if (File.Exists(studentsPath))
                {
                    string existing = File.ReadAllText(studentsPath);
                    if (!string.IsNullOrWhiteSpace(existing))
                    {
                        var deserialized = JsonSerializer.Deserialize<List<Student>>(existing);
                        if (deserialized != null) list = deserialized;
                    }
                }

                // Replace existing student record if StudentId matches
                var existingStudent = list.FirstOrDefault(s => string.Equals(s.StudentId, student.StudentId, StringComparison.OrdinalIgnoreCase));
                if (existingStudent != null)
                {
                    existingStudent.FullName = student.FullName;
                    existingStudent.Email = student.Email;
                    existingStudent.Age = student.Age;
                    existingStudent.Programme = student.Programme;
                }
                else
                {
                    list.Add(student);
                }

                string tempPath = studentsPath + ".tmp";
                File.WriteAllText(tempPath, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
                if (File.Exists(studentsPath)) File.Replace(tempPath, studentsPath, null);
                else File.Move(tempPath, studentsPath);

                txtStudentOutput.Text =
                    "Student saved successfully!" + Environment.NewLine +
                    "Student ID: " + student.StudentId + Environment.NewLine +
                    "Full Name: " + student.FullName + Environment.NewLine +
                    "Email: " + student.Email + Environment.NewLine +
                    "Age: " + student.Age + Environment.NewLine +
                    "Programme: " + student.Programme;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearStudent_Click(object sender, EventArgs e)
        {
            txtStudentId.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtAge.Clear();
            cmbProgramme.SelectedIndex = -1;
            txtStudentOutput.Clear();
            txtStudentId.Focus();
        }

        //Add Back button to return to dashboard
        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
