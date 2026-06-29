using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DBSopenendedlab
{
    public partial class RegistrationForm : Form
    {
        MySqlConnection conn = new MySqlConnection("server=localhost;database=CollegeDB;uid=YOUR_USERNAME;pwd=YOUR_PASSWORD;");
        private ComboBox cmbStudents, cmbCourses;
        private Button btnRegister;
        private DataGridView dgvRegistrations;

        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.cmbStudents = new ComboBox();
            this.cmbCourses = new ComboBox();
            this.btnRegister = new Button();
            this.dgvRegistrations = new DataGridView();

            this.Text = "Student Registration";
            this.Size = new System.Drawing.Size(600, 400);

            this.cmbStudents.Location = new System.Drawing.Point(20, 20);
            this.cmbStudents.Size = new System.Drawing.Size(200, 24);

            this.cmbCourses.Location = new System.Drawing.Point(240, 20);
            this.cmbCourses.Size = new System.Drawing.Size(200, 24);

            this.btnRegister.Text = "Register";
            this.btnRegister.Location = new System.Drawing.Point(460, 20);
            this.btnRegister.Click += btnRegister_Click;

            this.dgvRegistrations.Location = new System.Drawing.Point(20, 60);
            this.dgvRegistrations.Size = new System.Drawing.Size(540, 300);

            this.Controls.Add(cmbStudents);
            this.Controls.Add(cmbCourses);
            this.Controls.Add(btnRegister);
            this.Controls.Add(dgvRegistrations);

            this.Load += RegistrationForm_Load;
        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {
            LoadDropdowns();
            LoadRegistrations();
        }

        private void LoadDropdowns()
        {
            MySqlDataAdapter daStudents = new MySqlDataAdapter("SELECT * FROM Students", conn);
            DataTable dtStudents = new DataTable();
            daStudents.Fill(dtStudents);
            cmbStudents.DataSource = dtStudents;
            cmbStudents.DisplayMember = "Name";
            cmbStudents.ValueMember = "StudentID";

            MySqlDataAdapter daCourses = new MySqlDataAdapter("SELECT * FROM Courses", conn);
            DataTable dtCourses = new DataTable();
            daCourses.Fill(dtCourses);
            cmbCourses.DataSource = dtCourses;
            cmbCourses.DisplayMember = "CourseName";
            cmbCourses.ValueMember = "CourseID";
        }

        private void LoadRegistrations()
        {
            string query = @"SELECT r.RegID, s.Name AS Student, c.CourseName AS Course, r.DateRegistered 
                             FROM Registrations r
                             JOIN Students s ON r.StudentID = s.StudentID
                             JOIN Courses c ON r.CourseID = c.CourseID";
            MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRegistrations.DataSource = dt;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            MySqlCommand cmd = new MySqlCommand("INSERT INTO Registrations (StudentID, CourseID, DateRegistered) VALUES (@StudentID, @CourseID, NOW())", conn);
            cmd.Parameters.AddWithValue("@StudentID", cmbStudents.SelectedValue);
            cmd.Parameters.AddWithValue("@CourseID", cmbCourses.SelectedValue);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadRegistrations();
        }
    }
}
