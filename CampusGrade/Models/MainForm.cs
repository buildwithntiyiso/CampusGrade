
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CampusGrade.Models;
using CampusGrade.Services;

namespace CampusGrade
{
    public class MainForm : Form
    {
        // Design colours
        private readonly Color ivory = Color.FromArgb(246, 241, 232);
        private readonly Color plum = Color.FromArgb(73, 53, 72);
        private readonly Color terracotta = Color.FromArgb(217, 130, 85);
        private readonly Color sage = Color.FromArgb(163, 177, 138);
        private readonly Color darkText = Color.FromArgb(55, 48, 53);
        private readonly Color mutedText = Color.FromArgb(125, 116, 119);

        // Application data
        private List<Subject> subjects = new List<Subject>();
        private GradeService gradeService = new GradeService();
        private StorageService storageService = new StorageService();

        // Currently logged-in student
        private StudentAccount currentStudent;

        // Dashboard labels
        private Label lblTotalSubjects;
        private Label lblAverage;
        private Label lblPassed;
        private Label lblDistinctions;

        // Input controls
        private TextBox txtSubjectName;
        private NumericUpDown nudMark;
        private Label lblFeedback;

        // Action buttons
        private Button btnAddSubject;
        private Button btnEditSelected;
        private Button btnDeleteSelected;

        // Results table
        private DataGridView dgvSubjects;

        // Editing and deletion states
        private Subject editingSubject = null;
        private Subject pendingDeleteSubject = null;

        // Logout state
        public bool LogoutRequested { get; private set; } = false;

        public MainForm(StudentAccount student)
        {
            currentStudent = student;

            // Load previously saved subjects
            subjects = storageService.LoadSubjects();

            InitializeDashboard();
        }

        private void InitializeDashboard()
        {
            Text = "CampusGrade | Student Marks Manager";
            Size = new Size(1200, 900);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ivory;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            CreateNavigation();
            CreateDashboardContent();

            RefreshSubjectsTable();
            UpdateDashboardStatistics();
        }

        private void CreateNavigation()
        {
            Panel navigation = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(1200, 75),
                BackColor = Color.White
            };

            Label lblLogo = new Label
            {
                Text = "campusgrade.",
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                ForeColor = plum,
                Location = new Point(35, 19),
                AutoSize = true
            };

            Label lblOverview = new Label
            {
                Text = "ACADEMIC OVERVIEW",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = mutedText,
                Location = new Point(350, 29),
                AutoSize = true
            };

            Label lblEdition = new Label
            {
                Text = "STUDENT EDITION",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = terracotta,
                Location = new Point(850, 29),
                AutoSize = true
            };

            // Logout button
            Button btnLogout = new Button
            {
                Text = "Logout",
                Location = new Point(1020, 19),
                Size = new Size(140, 38),
                BackColor = plum,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += BtnLogout_Click;

            navigation.Controls.Add(lblLogo);
            navigation.Controls.Add(lblOverview);
            navigation.Controls.Add(lblEdition);
            navigation.Controls.Add(btnLogout);

            Controls.Add(navigation);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            LogoutRequested = true;
            Close();
        }

        private void CreateDashboardContent()
        {
            Label lblEyebrow = new Label
            {
                Text = "YOUR PERSONAL ACADEMIC SPACE",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = terracotta,
                Location = new Point(39, 94),
                AutoSize = true
            };

            Label lblHeading = new Label
            {
                Text = $"Welcome back, {currentStudent.FullName}!",
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = plum,
                Location = new Point(35, 113),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "A clear view of your progress, one subject at a time.",
                Font = new Font("Segoe UI", 10),
                ForeColor = mutedText,
                Location = new Point(39, 164),
                AutoSize = true
            };

            Controls.Add(lblEyebrow);
            Controls.Add(lblHeading);
            Controls.Add(lblSubtitle);

            CreateHeroPanel();

            CreateStatCard("TOTAL SUBJECTS", "0", "Subjects you're tracking", 35, 315, "total");
            CreateStatCard("OVERALL AVERAGE", "0.00%", "Your current performance", 310, 315, "average");
            CreateStatCard("PASSED SUBJECTS", "0", "Marks of 50% or higher", 585, 315, "passed");
            CreateStatCard("DISTINCTIONS", "0", "Marks of 75% or higher", 860, 315, "distinctions");

            CreateEntrySection();
            CreateResultsSection();
        }

        private void CreateHeroPanel()
        {
            Panel hero = new Panel
            {
                Location = new Point(35, 205),
                Size = new Size(1090, 95),
                BackColor = plum
            };

            Panel heroAccent = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(7, 95),
                BackColor = terracotta
            };

            Label lblHeroHeading = new Label
            {
                Text = "Every mark tells a story.",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(27, 13),
                AutoSize = true
            };

            Label lblHeroSubtitle = new Label
            {
                Text = "Stay organised. Stay focused. Keep moving towards your goals.",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(235, 225, 232),
                Location = new Point(30, 57),
                AutoSize = true
            };

            Label lblNumber = new Label
            {
                Text = "01",
                Font = new Font("Segoe UI", 35, FontStyle.Bold),
                ForeColor = terracotta,
                Location = new Point(985, 19),
                AutoSize = true
            };

            hero.Controls.Add(heroAccent);
            hero.Controls.Add(lblHeroHeading);
            hero.Controls.Add(lblHeroSubtitle);
            hero.Controls.Add(lblNumber);
            Controls.Add(hero);
        }

        private void CreateStatCard(
            string title,
            string value,
            string description,
            int x,
            int y,
            string cardType)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(255, 115),
                BackColor = Color.White
            };

            Panel accent = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(5, 115),
                BackColor = cardType == "passed" ? sage : terracotta
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = mutedText,
                Location = new Point(19, 13),
                AutoSize = true
            };

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 25, FontStyle.Bold),
                ForeColor = plum,
                Location = new Point(17, 34),
                AutoSize = true
            };

            Label lblDescription = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 8),
                ForeColor = mutedText,
                Location = new Point(19, 88),
                AutoSize = true
            };

            card.Controls.Add(accent);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            card.Controls.Add(lblDescription);

            if (cardType == "total")
                lblTotalSubjects = lblValue;
            else if (cardType == "average")
                lblAverage = lblValue;
            else if (cardType == "passed")
                lblPassed = lblValue;
            else if (cardType == "distinctions")
                lblDistinctions = lblValue;

            Controls.Add(card);
        }

        private void CreateEntrySection()
        {
            Panel entryPanel = new Panel
            {
                Location = new Point(35, 455),
                Size = new Size(1090, 145),
                BackColor = Color.White
            };

            Label lblEntryHeading = new Label
            {
                Text = "Manage your subjects",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = plum,
                Location = new Point(22, 14),
                AutoSize = true
            };

            Label lblEntryHint = new Label
            {
                Text = "Add a new result or select a row below to edit or remove it.",
                Font = new Font("Segoe UI", 8),
                ForeColor = mutedText,
                Location = new Point(24, 42),
                AutoSize = true
            };

            txtSubjectName = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(25, 76),
                Size = new Size(285, 32),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Enter subject name"
            };

            nudMark = new NumericUpDown
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(325, 76),
                Size = new Size(120, 32),
                Minimum = 0,
                Maximum = 100,
                DecimalPlaces = 2,
                Increment = 0.5M
            };

            btnAddSubject = CreateActionButton("Add Subject +", terracotta, 465, 75, 145);
            btnAddSubject.Size = new Size(145, 35);
            btnAddSubject.Click += BtnAddSubject_Click;

            btnEditSelected = CreateActionButton("Edit Selected", plum, 625, 75, 145);
            btnEditSelected.Size = new Size(145, 35);
            btnEditSelected.Click += BtnEditSelected_Click;
            btnEditSelected.Enabled = false;

            btnDeleteSelected = CreateActionButton("Delete Selected", Color.FromArgb(150, 75, 75), 785, 75, 160);
            btnDeleteSelected.Size = new Size(160, 35);
            btnDeleteSelected.Click += BtnDeleteSelected_Click;
            btnDeleteSelected.Enabled = false;

            lblFeedback = new Label
            {
                Text = "Add a subject to begin tracking your academic performance.",
                Font = new Font("Segoe UI", 8),
                ForeColor = mutedText,
                Location = new Point(25, 119),
                AutoSize = true
            };

            entryPanel.Controls.Add(lblEntryHeading);
            entryPanel.Controls.Add(lblEntryHint);
            entryPanel.Controls.Add(txtSubjectName);
            entryPanel.Controls.Add(nudMark);
            entryPanel.Controls.Add(btnAddSubject);
            entryPanel.Controls.Add(btnEditSelected);
            entryPanel.Controls.Add(btnDeleteSelected);
            entryPanel.Controls.Add(lblFeedback);
            Controls.Add(entryPanel);
        }

        private Button CreateActionButton(
            string text,
            Color backColor,
            int x,
            int y,
            int width)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 32),
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private void CreateResultsSection()
        {
            Label lblResultsHeading = new Label
            {
                Text = "Academic results",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = plum,
                Location = new Point(35, 625),
                AutoSize = true
            };

            Label lblResultsSubtitle = new Label
            {
                Text = "Your recorded marks, grades and subject status.",
                Font = new Font("Segoe UI", 9),
                ForeColor = mutedText,
                Location = new Point(39, 665),
                AutoSize = true
            };

            dgvSubjects = new DataGridView
            {
                Location = new Point(35, 700),
                Size = new Size(1090, 145),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToResizeRows = false,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(235, 230, 225),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            };

            dgvSubjects.ColumnHeadersDefaultCellStyle.BackColor = plum;
            dgvSubjects.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSubjects.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvSubjects.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvSubjects.ColumnHeadersHeight = 38;
            dgvSubjects.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvSubjects.DefaultCellStyle.ForeColor = darkText;
            dgvSubjects.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 225, 232);
            dgvSubjects.DefaultCellStyle.SelectionForeColor = plum;
            dgvSubjects.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvSubjects.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 248, 245);
            dgvSubjects.RowTemplate.Height = 34;

            dgvSubjects.Columns.Add("SubjectName", "SUBJECT");
            dgvSubjects.Columns.Add("Mark", "MARK (%)");
            dgvSubjects.Columns.Add("Grade", "GRADE");
            dgvSubjects.Columns.Add("Status", "STATUS");

            dgvSubjects.Columns["SubjectName"].FillWeight = 40;
            dgvSubjects.Columns["Mark"].FillWeight = 15;
            dgvSubjects.Columns["Grade"].FillWeight = 22;
            dgvSubjects.Columns["Status"].FillWeight = 23;

            dgvSubjects.SelectionChanged += DgvSubjects_SelectionChanged;

            Controls.Add(lblResultsHeading);
            Controls.Add(lblResultsSubtitle);
            Controls.Add(dgvSubjects);
        }

        private void BtnAddSubject_Click(object sender, EventArgs e)
        {
            string subjectName = txtSubjectName.Text.Trim();
            double mark = (double)nudMark.Value;

            if (string.IsNullOrWhiteSpace(subjectName))
            {
                ShowFeedback(
                    "Please enter a subject name.",
                    Color.Firebrick);

                txtSubjectName.Focus();
                return;
            }

            bool duplicateExists = subjects.Any(s =>
                string.Equals(
                    s.SubjectName,
                    subjectName,
                    StringComparison.OrdinalIgnoreCase)
                && s != editingSubject);

            if (duplicateExists)
            {
                ShowFeedback(
                    "This subject has already been added.",
                    Color.Firebrick);

                return;
            }

            // Save changes to an existing subject
            if (editingSubject != null)
            {
                editingSubject.SubjectName = subjectName;
                editingSubject.Mark = mark;

                Subject updatedSubject = editingSubject;

                storageService.SaveSubjects(subjects);

                editingSubject = null;
                pendingDeleteSubject = null;

                ResetEditor();
                RefreshSubjectsTable();
                UpdateDashboardStatistics();

                SelectSubject(updatedSubject);

                ShowFeedback(
                    "Subject details updated successfully.",
                    Color.FromArgb(65, 125, 85));

                return;
            }

            // Create a new subject
            int nextId = subjects.Count == 0
                ? 1
                : subjects.Max(s => s.SubjectId) + 1;

            Subject newSubject = new Subject
            {
                SubjectId = nextId,
                SubjectName = subjectName,
                Mark = mark
            };

            subjects.Add(newSubject);

            // Save all subjects to JSON
            storageService.SaveSubjects(subjects);

            RefreshSubjectsTable();
            UpdateDashboardStatistics();
            ResetEditor();

            ShowFeedback(
                "Subject added successfully.",
                Color.FromArgb(65, 125, 85));
        }

        private void BtnEditSelected_Click(object sender, EventArgs e)
        {
            if (editingSubject != null)
            {
                editingSubject = null;
                pendingDeleteSubject = null;

                ResetEditor();

                ShowFeedback(
                    "Editing cancelled.",
                    mutedText);

                return;
            }

            Subject selectedSubject = GetSelectedSubject();

            if (selectedSubject == null)
            {
                ShowFeedback(
                    "Please select a subject to edit.",
                    Color.Firebrick);

                return;
            }

            editingSubject = selectedSubject;
            pendingDeleteSubject = null;

            txtSubjectName.Text = selectedSubject.SubjectName;
            nudMark.Value = (decimal)selectedSubject.Mark;

            btnAddSubject.Text = "Save Changes";
            btnEditSelected.Text = "Cancel Edit";
            btnDeleteSelected.Enabled = false;

            ShowFeedback(
                "Update the subject details, then select Save Changes.",
                plum);

            txtSubjectName.Focus();
        }

        private void BtnDeleteSelected_Click(object sender, EventArgs e)
        {
            Subject selectedSubject = GetSelectedSubject();

            if (selectedSubject == null)
            {
                ShowFeedback(
                    "Please select a subject to delete.",
                    Color.Firebrick);

                return;
            }

            if (editingSubject != null)
            {
                ShowFeedback(
                    "Please finish or cancel your current edit first.",
                    Color.Firebrick);

                return;
            }

            // First click requests confirmation
            if (pendingDeleteSubject != selectedSubject)
            {
                pendingDeleteSubject = selectedSubject;

                btnDeleteSelected.Text = "Confirm Delete";

                ShowFeedback(
                    "Select Confirm Delete to remove " +
                    selectedSubject.SubjectName + ".",
                    Color.FromArgb(170, 100, 55));

                return;
            }

            // Second click confirms deletion
            subjects.Remove(selectedSubject);

            // Save updated records
            storageService.SaveSubjects(subjects);

            pendingDeleteSubject = null;

            RefreshSubjectsTable();
            UpdateDashboardStatistics();
            ResetEditor();

            ShowFeedback(
                "Subject deleted successfully.",
                Color.FromArgb(65, 125, 85));
        }

        private void DgvSubjects_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSubjects == null)
                return;

            bool hasSelection = dgvSubjects.SelectedRows.Count > 0;

            if (editingSubject == null)
            {
                btnEditSelected.Enabled = hasSelection;
                btnDeleteSelected.Enabled = hasSelection;
            }

            if (pendingDeleteSubject != null)
            {
                Subject selected = GetSelectedSubject();

                if (selected != pendingDeleteSubject)
                {
                    pendingDeleteSubject = null;
                    btnDeleteSelected.Text = "Delete Selected";
                }
            }
        }

        private Subject GetSelectedSubject()
        {
            if (dgvSubjects.SelectedRows.Count == 0)
                return null;

            return dgvSubjects.SelectedRows[0].Tag as Subject;
        }

        private void SelectSubject(Subject subject)
        {
            foreach (DataGridViewRow row in dgvSubjects.Rows)
            {
                if (row.Tag == subject)
                {
                    row.Selected = true;
                    dgvSubjects.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void RefreshSubjectsTable()
        {
            dgvSubjects.Rows.Clear();

            foreach (Subject subject in subjects)
            {
                int rowIndex = dgvSubjects.Rows.Add(
                    subject.SubjectName,
                    subject.Mark.ToString("0.00"),
                    subject.Grade,
                    subject.Status);

                DataGridViewRow row = dgvSubjects.Rows[rowIndex];

                // Link each table row to its subject object
                row.Tag = subject;

                // Colour-code grades
                if (subject.Grade == "Distinction")
                {
                    row.Cells["Grade"].Style.ForeColor =
                        Color.FromArgb(65, 125, 85);

                    row.Cells["Grade"].Style.Font =
                        new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (subject.Grade == "Merit")
                {
                    row.Cells["Grade"].Style.ForeColor = plum;

                    row.Cells["Grade"].Style.Font =
                        new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (subject.Grade == "Pass")
                {
                    row.Cells["Grade"].Style.ForeColor =
                        Color.FromArgb(170, 115, 45);
                }
                else
                {
                    row.Cells["Grade"].Style.ForeColor = Color.Firebrick;
                }

                // Colour-code pass/fail status
                if (subject.Status == "Passed")
                {
                    row.Cells["Status"].Style.ForeColor =
                        Color.FromArgb(65, 125, 85);
                }
                else
                {
                    row.Cells["Status"].Style.ForeColor = Color.Firebrick;
                }
            }

            btnEditSelected.Enabled = false;
            btnDeleteSelected.Enabled = false;
        }

        private void UpdateDashboardStatistics()
        {
            int totalSubjects = subjects.Count;
            double average = gradeService.CalculateAverage(subjects);
            int passed = gradeService.CountPassed(subjects);
            int distinctions = gradeService.CountDistinctions(subjects);

            lblTotalSubjects.Text = totalSubjects.ToString();
            lblAverage.Text = average.ToString("0.00") + "%";
            lblPassed.Text = passed.ToString();
            lblDistinctions.Text = distinctions.ToString();
        }

        private void ResetEditor()
        {
            txtSubjectName.Clear();
            nudMark.Value = 0;

            btnAddSubject.Text = "Add Subject +";
            btnEditSelected.Text = "Edit Selected";
            btnDeleteSelected.Text = "Delete Selected";

            editingSubject = null;
            pendingDeleteSubject = null;

            bool hasSelection = dgvSubjects.SelectedRows.Count > 0;

            btnEditSelected.Enabled = hasSelection;
            btnDeleteSelected.Enabled = hasSelection;
        }

        private void ShowFeedback(string message, Color color)
        {
            lblFeedback.Text = message;
            lblFeedback.ForeColor = color;
        }
    }
}
