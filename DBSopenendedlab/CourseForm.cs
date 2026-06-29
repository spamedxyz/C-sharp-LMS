using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DBSopenendedlab
{
    public partial class CourseForm : Form
    {
        MySqlConnection conn = new MySqlConnection("server=localhost;database=CollegeDB;uid=YOUR_USERNAME;pwd=YOUR_PASSWORD;");
        private DataGridView dgvCourses;
        private TextBox txtCourseName, txtCourseCredits;
        private Button btnAddCourse;

        public CourseForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.dgvCourses = new DataGridView();
            this.txtCourseName = new TextBox();
            this.txtCourseCredits = new TextBox();
            this.btnAddCourse = new Button();

            this.Text = "Course Management";
            this.Size = new System.Drawing.Size(500, 400);

            this.dgvCourses.Location = new System.Drawing.Point(20, 20);
            this.dgvCourses.Size = new System.Drawing.Size(440, 150);

            Label lblCourseName = new Label();
            lblCourseName.Text = "Course Name:";
            lblCourseName.Location = new Point(20, 160);
            this.Controls.Add(lblCourseName);

            Label lblCredits = new Label();
            lblCredits.Text = "Credits:";
            lblCredits.Location = new Point(220, 160);
            this.Controls.Add(lblCredits);

            // Keep your textbox locations
            this.txtCourseName.Location = new Point(20, 180);
            this.txtCourseCredits.Location = new Point(220, 180);


            this.btnAddCourse.Text = "Add Course";
            this.btnAddCourse.Location = new System.Drawing.Point(370, 180);
            this.btnAddCourse.Click += btnAddCourse_Click;

            this.Controls.Add(dgvCourses);
            this.Controls.Add(txtCourseName);
            this.Controls.Add(txtCourseCredits);
            this.Controls.Add(btnAddCourse);

            this.Load += CourseForm_Load;
        }

        private void CourseForm_Load(object sender, EventArgs e)
        {
            LoadCourses();
        }

        private void LoadCourses()
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM Courses", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvCourses.DataSource = dt;
        }

        private void btnAddCourse_Click(object sender, EventArgs e)
        {
            MySqlCommand cmd = new MySqlCommand("INSERT INTO Courses (CourseName, Credits) VALUES (@CourseName, @Credits)", conn);
            cmd.Parameters.AddWithValue("@CourseName", txtCourseName.Text);
            cmd.Parameters.AddWithValue("@Credits", txtCourseCredits.Text);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadCourses();
        }
    }
}

