using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DBSopenendedlab
{
    public partial class StudentForm : Form
    {
        MySqlConnection conn = new MySqlConnection("server=localhost;database=CollegeDB;uid=YOUR_USERNAME;pwd=YOUR_PASSWORD;");
        private DataGridView dgvStudents;
        private TextBox txtStudentName, txtStudentEmail;
        private Button btnAddStudent;

        public StudentForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.dgvStudents = new DataGridView();
            this.txtStudentName = new TextBox();
            this.txtStudentEmail = new TextBox();
            this.btnAddStudent = new Button();

            this.Text = "Student Management";
            this.Size = new System.Drawing.Size(500, 400);

            this.dgvStudents.Location = new System.Drawing.Point(20, 20);
            this.dgvStudents.Size = new System.Drawing.Size(440, 150);
            Label lblName = new Label();
            lblName.Text = "Student Name";
            lblName.Location = new Point(20, 160);
            this.Controls.Add(lblName);

            txtStudentName.Location = new Point(20, 180);
            this.Controls.Add(txtStudentName);


            this.btnAddStudent.Text = "Add Student";
            this.btnAddStudent.Location = new System.Drawing.Point(370, 180);
            this.btnAddStudent.Click += btnAddStudent_Click;

            this.Controls.Add(dgvStudents);
            this.Controls.Add(txtStudentName);
            this.Controls.Add(txtStudentEmail);
            this.Controls.Add(btnAddStudent);

            this.Load += StudentForm_Load;
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM Students", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvStudents.DataSource = dt;
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            MySqlCommand cmd = new MySqlCommand("INSERT INTO Students (Name, Email) VALUES (@Name, @Email)", conn);
            cmd.Parameters.AddWithValue("@Name", txtStudentName.Text);
            cmd.Parameters.AddWithValue("@Email", txtStudentEmail.Text);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadStudents();
        }
    }
}
