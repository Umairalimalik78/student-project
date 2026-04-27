using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace student_project
{
    public partial class Form1 : Form
    {
        string connStr = "Server=(localdb)\\MSSQLLocalDB;Database=DSULMS;Integrated Security=True;TrustServerCertificate=True;";
        
        public Form1()
        {
            InitializeComponent();
            loadDataToGrid();
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
        }


        private void newstudentbtn_Click(object sender, EventArgs e)
        {
            new Form2().ShowDialog();
            loadDataToGrid(); // Refresh grid after adding
        }

        


        public void loadDataToGrid()
        {
            
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "SELECT * FROM Student";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Bind DataTable to DataGridView
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student data: " + ex.Message);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                string id = row.Cells["ID"].Value?.ToString();
                if (string.IsNullOrEmpty(id)) return;

                var result = MessageBox.Show($"Delete student with ID {id}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DSULMS;Integrated Security=True;TrustServerCertificate=True;";
                        using (SqlConnection conn = new SqlConnection(connStr))
                        {
                            conn.Open();
                            string query = "DELETE FROM Student WHERE ID = @ID";
                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@ID", id);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        MessageBox.Show("Student deleted successfully.");
                        loadDataToGrid(); // Refresh grid
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }



        private void updatebtn_Click(object sender, EventArgs e)
        {
            FormUpdateStudent f = new FormUpdateStudent(this);
            f.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            loadDataToGrid();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchValue = textBox1.Text.Trim();

            DataTable dt = (DataTable)dataGridView1.DataSource;
            if (dt != null)
            {
                dt.DefaultView.RowFilter = string.Format(
                    "[Name] LIKE '%{0}%' OR [Phone] LIKE '%{0}%'",
                    searchValue.Replace("'", "''") 
                );
            }
        }
    }
}
