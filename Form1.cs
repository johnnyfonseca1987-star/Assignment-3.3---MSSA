using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Assignment_3._3
{
    public partial class Form1 : Form
    {
        private List<Student> students = new List<Student>()
{
    new Student
    {
        StudId = 1001,
        FirstName = "John",
        LastName = "Smith",
        Address = "Virginia Beach",
        MonthOfAdmission = MonthOfAdmission.January,
        Grade = 'A'
    },

    new Student
    {
        StudId = 1002,
        FirstName = "Emily",
        LastName = "Johnson",
        Address = "Norfolk",
        MonthOfAdmission = MonthOfAdmission.March,
        Grade = 'B'
    },

    new Student
    {
        StudId = 1003,
        FirstName = "Michael",
        LastName = "Brown",
        Address = "Chesapeake",
        MonthOfAdmission = MonthOfAdmission.August,
        Grade = 'A'
    },

    new Student
    {
        StudId = 1004,
        FirstName = "Sophia",
        LastName = "Davis",
        Address = "Hampton",
        MonthOfAdmission = MonthOfAdmission.September,
        Grade = 'C'
    },

    new Student
    {
        StudId = 1005,
        FirstName = "James",
        LastName = "Wilson",
        Address = "Newport News",
        MonthOfAdmission = MonthOfAdmission.June,
        Grade = 'B'
    }
};


        public Form1()
        {
            InitializeComponent();

            // Connect button events.
            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnDisplay.Click += btnDisplay_Click;
            btnClear.Click += btnClear_Click;

            // Load months into the ComboBox.
            cmbMonth.DataSource =
                Enum.GetValues(typeof(MonthOfAdmission));

            // Configure the grid.
            dgvStudents.AutoGenerateColumns = true;
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.MultiSelect = false;
            dgvStudents.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textStudId.Text, out int studentId))
            {
                MessageBox.Show("Enter a valid student ID.");
                textStudId.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Enter the student's first name.");
                txtFirstName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Enter the student's last name.");
                txtLastName.Focus();
                return;
            }

            if (students.Any(student => student.StudId == studentId))
            {
                MessageBox.Show("That student ID already exists.");
                textStudId.Focus();
                return;
            }

            string gradeText = txtGrade.Text.Trim().ToUpper();

            if (gradeText.Length != 1)
            {
                MessageBox.Show("Enter one character for the grade.");
                txtGrade.Focus();
                return;
            }

            char grade = gradeText[0];

            Student newStudent = new Student
            {
                StudId = studentId,
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                MonthOfAdmission =
                    (MonthOfAdmission)cmbMonth.SelectedItem,
                Grade = grade
            };

            students.Add(newStudent);

            DisplayStudents();
            ClearInputs();

            MessageBox.Show("Student added successfully.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null ||
                dgvStudents.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Select a student from the grid.");
                return;
            }

            Student selectedStudent =
                (Student)dgvStudents.CurrentRow.DataBoundItem;

            DialogResult result = MessageBox.Show(
                "Delete " + selectedStudent.FirstName + " " +
                selectedStudent.LastName + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                students.Remove(selectedStudent);
                DisplayStudents();
            }
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            DisplayStudents();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void DisplayStudents()
        {
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students.ToList();
        }

        private void ClearInputs()
        {
            textStudId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAddress.Clear();
            txtGrade.Clear();

            if (cmbMonth.Items.Count > 0)
            {
                cmbMonth.SelectedIndex = 0;
            }

            textStudId.Focus();
        }
    }
}