using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.SqlServer;
using student_project;
public partial class FormUpdateStudent : Form
{
    public FormUpdateStudent()
    {
        InitializeComponent();
    }

    Form1 form1Ref;
    private Form1 mainForm;
    public FormUpdateStudent(Form1 form)
    {
        InitializeComponent();
        this.mainForm = form;
    }


    private void InitializeComponent()
    {
        textBoxName = new TextBox();
        textBoxGPA = new TextBox();
        textBoxSemester = new TextBox();
        textBoxEmail = new TextBox();
        textBoxAddress = new TextBox();
        textBoxPhone = new TextBox();
        buttonUpdate = new Button();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        label6 = new Label();
        label7 = new Label();
        label8 = new Label();
        textBoxID = new TextBox();
        SuspendLayout();
      

        textBoxName.BorderStyle = BorderStyle.FixedSingle;
        textBoxName.Location = new Point(146, 110);
        textBoxName.Name = "textBoxName";
        textBoxName.Size = new Size(369, 23);
        textBoxName.TabIndex = 1;
        textBoxName.TextChanged += textBoxName_TextChanged;
         
        textBoxGPA.BorderStyle = BorderStyle.FixedSingle;
        textBoxGPA.Location = new Point(146, 295);
        textBoxGPA.Name = "textBoxGPA";
        textBoxGPA.Size = new Size(369, 23);
        textBoxGPA.TabIndex = 2;
       
        textBoxSemester.BorderStyle = BorderStyle.FixedSingle;
        textBoxSemester.Location = new Point(146, 258);
        textBoxSemester.Name = "textBoxSemester";
        textBoxSemester.Size = new Size(369, 23);
        textBoxSemester.TabIndex = 3;
       
        textBoxEmail.BorderStyle = BorderStyle.FixedSingle;
        textBoxEmail.Location = new Point(146, 221);
        textBoxEmail.Name = "textBoxEmail";
        textBoxEmail.Size = new Size(369, 23);
        textBoxEmail.TabIndex = 4;
       
        textBoxAddress.BorderStyle = BorderStyle.FixedSingle;
        textBoxAddress.Location = new Point(146, 184);
        textBoxAddress.Name = "textBoxAddress";
        textBoxAddress.Size = new Size(369, 23);
        textBoxAddress.TabIndex = 5;
        textBoxAddress.TextChanged += textBoxAddress_TextChanged;
        // 
        // textBoxPhone
        // 
        textBoxPhone.BorderStyle = BorderStyle.FixedSingle;
        textBoxPhone.Location = new Point(146, 147);
        textBoxPhone.Name = "textBoxPhone";
        textBoxPhone.Size = new Size(369, 23);
        textBoxPhone.TabIndex = 6;
        textBoxPhone.TextChanged += textBoxPhone_TextChanged;
        // 
        // buttonUpdate
        // 
        buttonUpdate.BackColor = Color.White;
        buttonUpdate.FlatStyle = FlatStyle.Flat;
        buttonUpdate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        buttonUpdate.Location = new Point(403, 333);
        buttonUpdate.Name = "buttonUpdate";
        buttonUpdate.Size = new Size(112, 34);
        buttonUpdate.TabIndex = 7;
        buttonUpdate.Text = "Update";
        buttonUpdate.UseVisualStyleBackColor = false;
        buttonUpdate.Click += buttonUpdate_Click_1;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.BackColor = Color.Transparent;
        label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        label1.ForeColor = Color.White;
        label1.Location = new Point(45, 113);
        label1.Name = "label1";
        label1.Size = new Size(56, 21);
        label1.TabIndex = 8;
        label1.Text = "Name";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.BackColor = Color.Transparent;
        label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        label2.ForeColor = Color.White;
        label2.Location = new Point(45, 150);
        label2.Name = "label2";
        label2.Size = new Size(59, 21);
        label2.TabIndex = 9;
        label2.Text = "Phone";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.BackColor = Color.Transparent;
        label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        label3.ForeColor = Color.White;
        label3.Location = new Point(45, 187);
        label3.Name = "label3";
        label3.Size = new Size(70, 21);
        label3.TabIndex = 10;
        label3.Text = "Address";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.BackColor = Color.Transparent;
        label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        label4.ForeColor = Color.White;
        label4.Location = new Point(45, 221);
        label4.Name = "label4";
        label4.Size = new Size(53, 21);
        label4.TabIndex = 11;
        label4.Text = "Email";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.BackColor = Color.Transparent;
        label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        label5.ForeColor = Color.White;
        label5.Location = new Point(45, 261);
        label5.Name = "label5";
        label5.Size = new Size(80, 21);
        label5.TabIndex = 12;
        label5.Text = "Semester";
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.BackColor = Color.Transparent;
        label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        label6.ForeColor = Color.White;
        label6.Location = new Point(45, 297);
        label6.Name = "label6";
        label6.Size = new Size(41, 21);
        label6.TabIndex = 13;
        label6.Text = "GPA";
        // 
        // label7
        // 
        label7.AutoSize = true;
        label7.BackColor = Color.Transparent;
        label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        label7.ForeColor = Color.White;
        label7.Location = new Point(45, 73);
        label7.Name = "label7";
        label7.Size = new Size(77, 21);
        label7.TabIndex = 8;
        label7.Text = "Select ID";
        // 
        // label8
        // 
        label8.AutoSize = true;
        label8.BackColor = Color.Transparent;
        label8.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label8.ForeColor = Color.White;
        label8.Location = new Point(127, 9);
        label8.Name = "label8";
        label8.Size = new Size(316, 37);
        label8.TabIndex = 8;
        label8.Text = "Update Student Record";
        // 
        // textBoxID
        // 
        textBoxID.BorderStyle = BorderStyle.FixedSingle;
        textBoxID.Location = new Point(146, 73);
        textBoxID.Name = "textBoxID";
        textBoxID.Size = new Size(369, 23);
        textBoxID.TabIndex = 1;
        textBoxID.TextChanged += textBoxName_TextChanged;
        // 
        // FormUpdateStudent
        // 
        BackColor = Color.FromArgb(175, 53, 46);
        ClientSize = new Size(567, 388);
        Controls.Add(label6);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label8);
        Controls.Add(label7);
        Controls.Add(label1);
        Controls.Add(textBoxPhone);
        Controls.Add(textBoxAddress);
        Controls.Add(buttonUpdate);
        Controls.Add(textBoxEmail);
        Controls.Add(textBoxSemester);
        Controls.Add(textBoxGPA);
        Controls.Add(textBoxID);
        Controls.Add(textBoxName);
        ForeColor = Color.FromArgb(175, 53, 46);
        Name = "FormUpdateStudent";
        StartPosition = FormStartPosition.CenterScreen;
        ResumeLayout(false);
        PerformLayout();
    }

    private void textBoxPhone_TextChanged(object? sender, EventArgs e)
    {
        // You can add validation or leave it empty
    }

    private void textBoxName_TextChanged(object? sender, EventArgs e)
    {
        if (textBoxID.Text.Trim() == "") return;

        string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DSULMS;Integrated Security=True";
        using (SqlConnection con = new SqlConnection(conStr))
        {
            string query = "SELECT * FROM Student WHERE ID = @ID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ID", textBoxID.Text.Trim());

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                textBoxName.Text = reader["Name"].ToString();
                textBoxPhone.Text = reader["Phone"].ToString();
                textBoxAddress.Text = reader["Address"].ToString();
                textBoxEmail.Text = reader["Email"].ToString();
                textBoxSemester.Text = reader["Semester"].ToString();
                textBoxGPA.Text = reader["GPA"].ToString();
            }
            else
            {
                // Agar record na mile to clear kar do fields
                textBoxName.Clear();
                textBoxPhone.Clear();
                textBoxAddress.Clear();
                textBoxEmail.Clear();
                textBoxSemester.Clear();
                textBoxGPA.Clear();
            }
            con.Close();
        }
    }

    private ComboBox comboBoxID;
    private TextBox textBoxName;
    private TextBox textBoxGPA;
    private TextBox textBoxSemester;
    private TextBox textBoxEmail;
    private TextBox textBoxAddress;
    private Button buttonUpdate;
    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
    private Label label6;
    private GroupBox groupBox1;
    private Label label7;
    private Label label8;
    private TextBox textBoxID;
    private TextBox textBoxPhone;


    private void textBoxAddress_TextChanged(object sender, EventArgs e)
    {

    }

    private void buttonUpdate_Click_1(object sender, EventArgs e)
    {
            string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DSULMS;Integrated Security=True";
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"UPDATE Student SET 
                        Name = @Name,
                        Phone = @Phone,
                        Address = @Address,
                        Email = @Email,
                        Semester = @Semester,
                        GPA = @GPA
                        WHERE ID = @ID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", textBoxID.Text.Trim());
                cmd.Parameters.AddWithValue("@Name", textBoxName.Text);
                cmd.Parameters.AddWithValue("@Phone", textBoxPhone.Text);
                cmd.Parameters.AddWithValue("@Address", textBoxAddress.Text);
                cmd.Parameters.AddWithValue("@Email", textBoxEmail.Text);
                cmd.Parameters.AddWithValue("@Semester", textBoxSemester.Text);
                cmd.Parameters.AddWithValue("@GPA", textBoxGPA.Text);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                con.Close();
                this.Close();
                if (mainForm != null)
                {
                    mainForm.loadDataToGrid();
                }



            if (rowsAffected > 0)
                    MessageBox.Show("Student record updated successfully.");
                else
                    MessageBox.Show("Student ID not found.");
            }
    }
}