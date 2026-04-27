namespace student_project
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            nametxtbox = new TextBox();
            phonetxtbox = new TextBox();
            Emailtxtbox = new TextBox();
            addresstxtbox = new TextBox();
            semestertxtbox = new TextBox();
            GPAtxtbox = new TextBox();
            lable1 = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            groupBox1 = new GroupBox();
            savebtn = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // nametxtbox
            // 
            nametxtbox.BorderStyle = BorderStyle.FixedSingle;
            nametxtbox.Location = new Point(104, 32);
            nametxtbox.Margin = new Padding(2);
            nametxtbox.Name = "nametxtbox";
            nametxtbox.Size = new Size(378, 29);
            nametxtbox.TabIndex = 0;
            // 
            // phonetxtbox
            // 
            phonetxtbox.BorderStyle = BorderStyle.FixedSingle;
            phonetxtbox.Location = new Point(104, 71);
            phonetxtbox.Margin = new Padding(2);
            phonetxtbox.Name = "phonetxtbox";
            phonetxtbox.Size = new Size(378, 29);
            phonetxtbox.TabIndex = 1;
            // 
            // Emailtxtbox
            // 
            Emailtxtbox.BorderStyle = BorderStyle.FixedSingle;
            Emailtxtbox.Location = new Point(104, 109);
            Emailtxtbox.Margin = new Padding(2);
            Emailtxtbox.Name = "Emailtxtbox";
            Emailtxtbox.Size = new Size(378, 29);
            Emailtxtbox.TabIndex = 2;
            // 
            // addresstxtbox
            // 
            addresstxtbox.BorderStyle = BorderStyle.FixedSingle;
            addresstxtbox.Location = new Point(104, 147);
            addresstxtbox.Margin = new Padding(2);
            addresstxtbox.Name = "addresstxtbox";
            addresstxtbox.Size = new Size(378, 29);
            addresstxtbox.TabIndex = 3;
            // 
            // semestertxtbox
            // 
            semestertxtbox.BorderStyle = BorderStyle.FixedSingle;
            semestertxtbox.Location = new Point(104, 186);
            semestertxtbox.Margin = new Padding(2);
            semestertxtbox.Name = "semestertxtbox";
            semestertxtbox.Size = new Size(378, 29);
            semestertxtbox.TabIndex = 4;
            // 
            // GPAtxtbox
            // 
            GPAtxtbox.BorderStyle = BorderStyle.FixedSingle;
            GPAtxtbox.Location = new Point(104, 225);
            GPAtxtbox.Margin = new Padding(2);
            GPAtxtbox.Name = "GPAtxtbox";
            GPAtxtbox.Size = new Size(378, 29);
            GPAtxtbox.TabIndex = 5;
            // 
            // lable1
            // 
            lable1.AutoSize = true;
            lable1.Location = new Point(21, 36);
            lable1.Margin = new Padding(2, 0, 2, 0);
            lable1.Name = "lable1";
            lable1.Size = new Size(56, 21);
            lable1.TabIndex = 6;
            lable1.Text = "Name";
            lable1.Click += lable1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 75);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(59, 21);
            label1.TabIndex = 7;
            label1.Text = "Phone";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 112);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(53, 21);
            label2.TabIndex = 8;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 149);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(70, 21);
            label3.TabIndex = 9;
            label3.Text = "Address";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 190);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(80, 21);
            label4.TabIndex = 10;
            label4.Text = "Semester";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 229);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(41, 21);
            label5.TabIndex = 11;
            label5.Text = "GPA";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(savebtn);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(lable1);
            groupBox1.Controls.Add(GPAtxtbox);
            groupBox1.Controls.Add(semestertxtbox);
            groupBox1.Controls.Add(addresstxtbox);
            groupBox1.Controls.Add(Emailtxtbox);
            groupBox1.Controls.Add(phonetxtbox);
            groupBox1.Controls.Add(nametxtbox);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(32, 27);
            groupBox1.Margin = new Padding(2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2);
            groupBox1.Size = new Size(503, 327);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "student info";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // savebtn
            // 
            savebtn.BackColor = Color.White;
            savebtn.FlatStyle = FlatStyle.Flat;
            savebtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            savebtn.ForeColor = Color.FromArgb(175, 53, 46);
            savebtn.Location = new Point(377, 273);
            savebtn.Margin = new Padding(2);
            savebtn.Name = "savebtn";
            savebtn.Size = new Size(105, 30);
            savebtn.TabIndex = 13;
            savebtn.Text = "Save";
            savebtn.UseVisualStyleBackColor = false;
            savebtn.Click += savebtn_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(175, 53, 46);
            ClientSize = new Size(567, 388);
            Controls.Add(groupBox1);
            Margin = new Padding(2);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "New Student";
            Load += Form2_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox nametxtbox;
        private TextBox phonetxtbox;
        private TextBox Emailtxtbox;
        private TextBox addresstxtbox;
        private TextBox semestertxtbox;
        private TextBox GPAtxtbox;
        private Label lable1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private GroupBox groupBox1;
        private Button savebtn;
    }
}