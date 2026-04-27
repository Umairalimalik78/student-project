using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace student_project
{
    public partial class Form2 : Form
    {
        string connStr = "Server=(localdb)\\MSSQLLocalDB;Database=DSULMS;Integrated Security=True;TrustServerCertificate=True;";
        public Form2()
        {
            InitializeComponent();

        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            var studentname = nametxtbox.Text.Trim();
            var phone = phonetxtbox.Text.Trim();
            var address = addresstxtbox.Text.Trim();
            var email = Emailtxtbox.Text.Trim();
            var semester = semestertxtbox.Text.Trim();
            var grade = GPAtxtbox.Text.Trim();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = "INSERT INTO Student (Name, Phone, Address, Email, Semester, GPA) VALUES (@Name, @Phone, @Address, @Email, @Semester, @GPA)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", studentname);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@Address", address);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Semester", semester);
                        cmd.Parameters.AddWithValue("@GPA", grade);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Data saved successfully.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void lable1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
