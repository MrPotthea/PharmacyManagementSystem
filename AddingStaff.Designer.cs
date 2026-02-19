namespace PharmacyManagementSystem
{
    partial class AddingStaff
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddingStaff));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            button_cancel_staff = new Button();
            button_save_staff = new Button();
            label7 = new Label();
            panel3 = new Panel();
            radioButton_female = new RadioButton();
            radioButton_male = new RadioButton();
            textBox6 = new TextBox();
            label9 = new Label();
            label8 = new Label();
            textBox4 = new TextBox();
            label6 = new Label();
            textBox3 = new TextBox();
            label5 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            combo_category_staff = new ComboBox();
            label16 = new Label();
            textBox11 = new TextBox();
            label15 = new Label();
            textBox10 = new TextBox();
            textBox5 = new TextBox();
            label14 = new Label();
            label10 = new Label();
            textBox9 = new TextBox();
            label11 = new Label();
            label13 = new Label();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            label12 = new Label();
            pictureBox2 = new PictureBox();
            button_image = new Button();
            panel4 = new Panel();
            dataGrid_staff_add = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGrid_staff_add).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.team;
            pictureBox1.Location = new Point(16, 11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(40, 40);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(68, 14);
            label1.Name = "label1";
            label1.Size = new Size(101, 28);
            label1.TabIndex = 1;
            label1.Text = "Add staff ";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(-9, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1599, 64);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // button_cancel_staff
            // 
            button_cancel_staff.BackColor = SystemColors.Window;
            button_cancel_staff.Cursor = Cursors.Hand;
            button_cancel_staff.FlatStyle = FlatStyle.Popup;
            button_cancel_staff.ForeColor = Color.Black;
            button_cancel_staff.Location = new Point(199, 525);
            button_cancel_staff.Name = "button_cancel_staff";
            button_cancel_staff.Size = new Size(139, 41);
            button_cancel_staff.TabIndex = 41;
            button_cancel_staff.Text = "Cancel";
            button_cancel_staff.UseVisualStyleBackColor = false;
            // 
            // button_save_staff
            // 
            button_save_staff.BackColor = SystemColors.MenuHighlight;
            button_save_staff.Cursor = Cursors.Hand;
            button_save_staff.FlatStyle = FlatStyle.Popup;
            button_save_staff.ForeColor = Color.White;
            button_save_staff.Location = new Point(18, 525);
            button_save_staff.Name = "button_save_staff";
            button_save_staff.Size = new Size(139, 41);
            button_save_staff.TabIndex = 40;
            button_save_staff.Text = "Save";
            button_save_staff.UseVisualStyleBackColor = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(42, 96);
            label7.Name = "label7";
            label7.Size = new Size(115, 23);
            label7.TabIndex = 34;
            label7.Text = "Personal Data";
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(radioButton_female);
            panel3.Controls.Add(radioButton_male);
            panel3.Controls.Add(textBox6);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(textBox4);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(textBox3);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(textBox2);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(textBox1);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(18, 106);
            panel3.Name = "panel3";
            panel3.Size = new Size(550, 391);
            panel3.TabIndex = 33;
            // 
            // radioButton_female
            // 
            radioButton_female.AutoSize = true;
            radioButton_female.Cursor = Cursors.Hand;
            radioButton_female.Location = new Point(237, 241);
            radioButton_female.Name = "radioButton_female";
            radioButton_female.Size = new Size(81, 25);
            radioButton_female.TabIndex = 13;
            radioButton_female.TabStop = true;
            radioButton_female.Text = "Female";
            radioButton_female.UseVisualStyleBackColor = true;
            // 
            // radioButton_male
            // 
            radioButton_male.AutoSize = true;
            radioButton_male.Cursor = Cursors.Hand;
            radioButton_male.Location = new Point(127, 241);
            radioButton_male.Name = "radioButton_male";
            radioButton_male.Size = new Size(65, 25);
            radioButton_male.TabIndex = 12;
            radioButton_male.TabStop = true;
            radioButton_male.Text = "Male";
            radioButton_male.UseVisualStyleBackColor = true;
            // 
            // textBox6
            // 
            textBox6.BorderStyle = BorderStyle.FixedSingle;
            textBox6.Location = new Point(127, 286);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(400, 29);
            textBox6.TabIndex = 11;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(22, 289);
            label9.Name = "label9";
            label9.Size = new Size(76, 21);
            label9.TabIndex = 10;
            label9.Text = "Password";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(22, 241);
            label8.Name = "label8";
            label8.Size = new Size(61, 21);
            label8.TabIndex = 8;
            label8.Text = "Gender";
            // 
            // textBox4
            // 
            textBox4.BorderStyle = BorderStyle.FixedSingle;
            textBox4.Location = new Point(127, 192);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(400, 29);
            textBox4.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(22, 195);
            label6.Name = "label6";
            label6.Size = new Size(39, 21);
            label6.TabIndex = 6;
            label6.Text = "DoB";
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Location = new Point(127, 141);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(400, 29);
            textBox3.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 144);
            label5.Name = "label5";
            label5.Size = new Size(84, 21);
            label5.TabIndex = 4;
            label5.Text = "Last Name";
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Location = new Point(127, 91);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(400, 29);
            textBox2.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 94);
            label4.Name = "label4";
            label4.Size = new Size(86, 21);
            label4.TabIndex = 2;
            label4.Text = "First Name";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(127, 39);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(400, 29);
            textBox1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 42);
            label3.Name = "label3";
            label3.Size = new Size(51, 21);
            label3.TabIndex = 0;
            label3.Text = "PFNO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(637, 96);
            label2.Name = "label2";
            label2.Size = new Size(127, 23);
            label2.TabIndex = 36;
            label2.Text = "Physical Details";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(combo_category_staff);
            panel2.Controls.Add(label16);
            panel2.Controls.Add(textBox11);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(textBox10);
            panel2.Controls.Add(textBox5);
            panel2.Controls.Add(label14);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(textBox9);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(textBox7);
            panel2.Controls.Add(textBox8);
            panel2.Controls.Add(label12);
            panel2.Location = new Point(613, 106);
            panel2.Name = "panel2";
            panel2.Size = new Size(550, 391);
            panel2.TabIndex = 35;
            panel2.Paint += panel2_Paint;
            // 
            // combo_category_staff
            // 
            combo_category_staff.FormattingEnabled = true;
            combo_category_staff.Location = new Point(127, 335);
            combo_category_staff.Name = "combo_category_staff";
            combo_category_staff.Size = new Size(400, 29);
            combo_category_staff.TabIndex = 27;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(22, 338);
            label16.Name = "label16";
            label16.Size = new Size(73, 21);
            label16.TabIndex = 26;
            label16.Text = "Category";
            // 
            // textBox11
            // 
            textBox11.BorderStyle = BorderStyle.FixedSingle;
            textBox11.Location = new Point(127, 239);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(400, 29);
            textBox11.TabIndex = 25;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(22, 42);
            label15.Name = "label15";
            label15.Size = new Size(88, 21);
            label15.TabIndex = 14;
            label15.Text = "National ID";
            // 
            // textBox10
            // 
            textBox10.BorderStyle = BorderStyle.FixedSingle;
            textBox10.Location = new Point(127, 39);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(400, 29);
            textBox10.TabIndex = 15;
            // 
            // textBox5
            // 
            textBox5.BorderStyle = BorderStyle.FixedSingle;
            textBox5.Location = new Point(127, 286);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(400, 29);
            textBox5.TabIndex = 24;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(22, 94);
            label14.Name = "label14";
            label14.Size = new Size(54, 21);
            label14.TabIndex = 16;
            label14.Text = "Phone";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(22, 289);
            label10.Name = "label10";
            label10.Size = new Size(38, 21);
            label10.TabIndex = 23;
            label10.Text = "DoE";
            // 
            // textBox9
            // 
            textBox9.BorderStyle = BorderStyle.FixedSingle;
            textBox9.Location = new Point(127, 91);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(400, 29);
            textBox9.TabIndex = 17;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(22, 241);
            label11.Name = "label11";
            label11.Size = new Size(69, 21);
            label11.TabIndex = 22;
            label11.Text = "Location";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(22, 144);
            label13.Name = "label13";
            label13.Size = new Size(48, 21);
            label13.TabIndex = 18;
            label13.Text = "Email";
            // 
            // textBox7
            // 
            textBox7.BorderStyle = BorderStyle.FixedSingle;
            textBox7.Location = new Point(127, 192);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(400, 29);
            textBox7.TabIndex = 21;
            // 
            // textBox8
            // 
            textBox8.BorderStyle = BorderStyle.FixedSingle;
            textBox8.Location = new Point(127, 141);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(400, 29);
            textBox8.TabIndex = 19;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(22, 195);
            label12.Name = "label12";
            label12.Size = new Size(60, 21);
            label12.TabIndex = 20;
            label12.Text = "County";
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Image = Properties.Resources.bussines1;
            pictureBox2.Location = new Point(1262, 106);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(257, 282);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 37;
            pictureBox2.TabStop = false;
            // 
            // button_image
            // 
            button_image.BackColor = SystemColors.MenuHighlight;
            button_image.FlatStyle = FlatStyle.Popup;
            button_image.ForeColor = Color.White;
            button_image.Location = new Point(1262, 394);
            button_image.Name = "button_image";
            button_image.Size = new Size(257, 47);
            button_image.TabIndex = 38;
            button_image.Text = "Load Image";
            button_image.UseVisualStyleBackColor = false;
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Controls.Add(dataGrid_staff_add);
            panel4.Location = new Point(18, 593);
            panel4.Name = "panel4";
            panel4.Size = new Size(1552, 248);
            panel4.TabIndex = 39;
            // 
            // dataGrid_staff_add
            // 
            dataGrid_staff_add.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.6F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.GradientActiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGrid_staff_add.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGrid_staff_add.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid_staff_add.Location = new Point(-2, -1);
            dataGrid_staff_add.Name = "dataGrid_staff_add";
            dataGrid_staff_add.RowHeadersWidth = 51;
            dataGrid_staff_add.Size = new Size(1552, 358);
            dataGrid_staff_add.TabIndex = 0;
            dataGrid_staff_add.CellContentClick += dataGrid_staff_add_CellContentClick;
            // 
            // AddingStaff
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1582, 853);
            Controls.Add(panel4);
            Controls.Add(button_image);
            Controls.Add(pictureBox2);
            Controls.Add(button_cancel_staff);
            Controls.Add(label2);
            Controls.Add(button_save_staff);
            Controls.Add(panel2);
            Controls.Add(label7);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AddingStaff";
            Text = "Adding Staff";
            Load += AddingStaff_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGrid_staff_add).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Panel panel1;
        private Label label7;
        private Panel panel3;
        private Label label2;
        private Panel panel2;
        private PictureBox pictureBox2;
        private Button button_image;
        private TextBox textBox6;
        private Label label9;
        private Label label8;
        private TextBox textBox4;
        private Label label6;
        private TextBox textBox3;
        private Label label5;
        private TextBox textBox2;
        private Label label4;
        private TextBox textBox1;
        private Label label3;
        private RadioButton radioButton_female;
        private RadioButton radioButton_male;
        private Label label15;
        private TextBox textBox10;
        private TextBox textBox5;
        private Label label14;
        private Label label10;
        private TextBox textBox9;
        private Label label11;
        private Label label13;
        private TextBox textBox7;
        private TextBox textBox8;
        private Label label12;
        private TextBox textBox11;
        private Panel panel4;
        private Button button_save_staff;
        private Button button_cancel_staff;
        private DataGridView dataGrid_staff_add;
        private ComboBox combo_category_staff;
        private Label label16;
    }
}