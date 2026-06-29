using System;
using System.Windows.Forms;

namespace DBSopenendedlab
{
    public partial class MainForm : Form
    {
        private Button btnStudents;
        private Button btnCourses;
        private Button btnRegistrations;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.btnStudents = new Button();
            this.btnCourses = new Button();
            this.btnRegistrations = new Button();

            // Form settings
            this.Text = "College Management Dashboard";
            this.Size = new System.Drawing.Size(400, 250);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Student Button
            btnStudents.Text = "Manage Students";
            btnStudents.Size = new System.Drawing.Size(150, 40);
            btnStudents.Location = new System.Drawing.Point(120, 30);
            btnStudents.Click += BtnStudents_Click;

            // Course Button
            btnCourses.Text = "Manage Courses";
            btnCourses.Size = new System.Drawing.Size(150, 40);
            btnCourses.Location = new System.Drawing.Point(120, 80);
            btnCourses.Click += BtnCourses_Click;

            // Registration Button
            btnRegistrations.Text = "Register Students";
            btnRegistrations.Size = new System.Drawing.Size(150, 40);
            btnRegistrations.Location = new System.Drawing.Point(120, 130);
            btnRegistrations.Click += BtnRegistrations_Click;

            // Add controls to form
            this.Controls.Add(btnStudents);
            this.Controls.Add(btnCourses);
            this.Controls.Add(btnRegistrations);
        }

        private void BtnStudents_Click(object sender, EventArgs e)
        {
            new StudentForm().ShowDialog();
        }

        private void BtnCourses_Click(object sender, EventArgs e)
        {
            new CourseForm().ShowDialog();
        }

        private void BtnRegistrations_Click(object sender, EventArgs e)
        {
            new RegistrationForm().ShowDialog();
        }
    }
}
