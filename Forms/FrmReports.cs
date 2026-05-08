using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Text.Json;
using System.IO;
using System.Windows.Forms;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmReports : Form
    {
        public FrmReports()
        {
            InitializeComponent();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            string reportType = cmbReportType.Text;
            string studentId = txtReportStudentId.Text?.Trim();

            // Basic validation
            if (string.IsNullOrEmpty(reportType))
            {
                MessageBox.Show("Please select a report type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            StringBuilder report = new StringBuilder();
            report.AppendLine("===== ULMS REPORT =====");
            report.AppendLine("Report Type: " + reportType);
            report.AppendLine("Student ID Filter: " + (string.IsNullOrEmpty(studentId) ? "<none>" : studentId));
            report.AppendLine("Generated On: " + DateTime.Now);
            report.AppendLine();

            try
            {
                if (reportType == "Student Summary Report")
                {
                    // Try to load student data from student registration persisted file if exists
                    string studentsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "students.json");
                    if (!string.IsNullOrEmpty(studentId) && File.Exists(studentsPath))
                    {
                        string content = File.ReadAllText(studentsPath);
                        var students = JsonSerializer.Deserialize<List<ULMSWinFormsApp.Models.Student>>(content) ?? new List<ULMSWinFormsApp.Models.Student>();
                        var s = students.FirstOrDefault(x => string.Equals(x.StudentId, studentId, StringComparison.OrdinalIgnoreCase));
                        if (s != null)
                        {
                            report.AppendLine("Student Name: " + s.FullName);
                            report.AppendLine("Programme: " + s.Programme);
                            report.AppendLine("Status: Active");
                        }
                        else
                        {
                            report.AppendLine("No student found with ID: " + studentId);
                        }
                    }
                    else
                    {
                        report.AppendLine("No student filter provided or student data unavailable.");
                    }
                }
                else if (reportType == "Marks Report")
                {
                    // Try to load marks enrollment file produced earlier (marks not persisted currently)
                    // If a Student ID filter is provided, show that student's latest marks if available in a simple file
                    string marksPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "marks.json");
                    if (!string.IsNullOrEmpty(studentId) && File.Exists(marksPath))
                    {
                        string content = File.ReadAllText(marksPath);
                        var marks = JsonSerializer.Deserialize<List<ULMSWinFormsApp.Models.MarkRecord>>(content) ?? new List<ULMSWinFormsApp.Models.MarkRecord>();
                        var m = marks.LastOrDefault(x => string.Equals(x.StudentId, studentId, StringComparison.OrdinalIgnoreCase));
                        if (m != null)
                        {
                            report.AppendLine("Student Name: " + m.StudentName);
                            report.AppendLine($"Subject 1: {m.Subject1}");
                            report.AppendLine($"Subject 2: {m.Subject2}");
                            report.AppendLine($"Subject 3: {m.Subject3}");
                            report.AppendLine($"Average: {m.Average}");
                            report.AppendLine($"Result: {m.ResultStatus}");
                        }
                        else
                        {
                            report.AppendLine("No marks found for Student ID: " + studentId);
                        }
                    }
                    else
                    {
                        report.AppendLine("No Student ID filter provided or marks data unavailable.");
                    }
                }
                else if (reportType == "Enrollment Report")
                {
                    string enrollPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "enrollments.json");
                    if (File.Exists(enrollPath))
                    {
                        string content = File.ReadAllText(enrollPath);
                        var enrolls = JsonSerializer.Deserialize<List<ULMSWinFormsApp.Models.Enrollment>>(content) ?? new List<ULMSWinFormsApp.Models.Enrollment>();
                        if (!string.IsNullOrEmpty(studentId))
                        {
                            var studentEnrolls = enrolls.Where(x => string.Equals(x.StudentId, studentId, StringComparison.OrdinalIgnoreCase)).ToList();
                            if (studentEnrolls.Any())
                            {
                                foreach (var en in studentEnrolls)
                                {
                                    report.AppendLine($"Student: {en.StudentName} (ID: {en.StudentId}) - Course: {en.CourseName} - Semester: {en.Semester}");
                                }
                            }
                            else
                            {
                                report.AppendLine("No enrollments found for Student ID: " + studentId);
                            }
                        }
                        else
                        {
                            foreach (var en in enrolls)
                            {
                                report.AppendLine($"Student: {en.StudentName} (ID: {en.StudentId}) - Course: {en.CourseName} - Semester: {en.Semester}");
                            }
                        }
                    }
                    else
                    {
                        report.AppendLine("No enrollment data available.");
                    }
                }
                else
                {
                    report.AppendLine("Unknown report type.");
                }
            }
            catch (Exception ex)
            {
                report.AppendLine("Failed to generate report: " + ex.Message);
            }

            txtReportOutput.Text = report.ToString();
        }

        private void btnClearReport_Click(object sender, EventArgs e)
        {
            cmbReportType.SelectedIndex = -1;
            txtReportStudentId.Clear();
            txtReportOutput.Clear();
            txtReportStudentId.Focus();
        }

        private void btnBackReport_Click(object sender, EventArgs e)
        {
            this.Close();
        }




    }
}
