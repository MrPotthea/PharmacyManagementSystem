namespace PharmacyManagementSystem
{
    partial class ViewingDrug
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
            panel4 = new Panel();
            dataGrid_staff_add = new DataGridView();
            panel1 = new Panel();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            button_update_supplier = new Button();
            comboBox_filter_staff = new ComboBox();
            label3 = new Label();
            label18 = new Label();
            text_search_staff = new TextBox();
            label2 = new Label();
            label1 = new Label();
            comboBox1 = new ComboBox();
            button_export = new Button();
            label17 = new Label();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGrid_staff_add).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Controls.Add(dataGrid_staff_add);
            panel4.Location = new Point(10, 220);
            panel4.Name = "panel4";
            panel4.Size = new Size(1560, 421);
            panel4.TabIndex = 79;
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
            dataGrid_staff_add.Location = new Point(0, -2);
            dataGrid_staff_add.Name = "dataGrid_staff_add";
            dataGrid_staff_add.RowHeadersWidth = 51;
            dataGrid_staff_add.Size = new Size(1558, 416);
            dataGrid_staff_add.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(-8, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1599, 64);
            panel1.TabIndex = 89;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(68, 14);
            label4.Name = "label4";
            label4.Size = new Size(107, 28);
            label4.TabIndex = 1;
            label4.Text = "View Drug";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.pills;
            pictureBox1.Location = new Point(16, 11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(40, 40);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.HotTrack;
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Popup;
            button1.ForeColor = Color.White;
            button1.Location = new Point(1431, 165);
            button1.Name = "button1";
            button1.Size = new Size(139, 41);
            button1.TabIndex = 91;
            button1.Text = "Delete";
            button1.UseVisualStyleBackColor = false;
            // 
            // button_update_supplier
            // 
            button_update_supplier.BackColor = SystemColors.HotTrack;
            button_update_supplier.Cursor = Cursors.Hand;
            button_update_supplier.FlatStyle = FlatStyle.Popup;
            button_update_supplier.ForeColor = Color.White;
            button_update_supplier.Location = new Point(1255, 165);
            button_update_supplier.Name = "button_update_supplier";
            button_update_supplier.Size = new Size(139, 41);
            button_update_supplier.TabIndex = 90;
            button_update_supplier.Text = "Update";
            button_update_supplier.UseVisualStyleBackColor = false;
            // 
            // comboBox_filter_staff
            // 
            comboBox_filter_staff.FormattingEnabled = true;
            comboBox_filter_staff.Items.AddRange(new object[] { "CSV", "XML", "Xlxs" });
            comboBox_filter_staff.Location = new Point(422, 106);
            comboBox_filter_staff.Name = "comboBox_filter_staff";
            comboBox_filter_staff.Size = new Size(240, 29);
            comboBox_filter_staff.TabIndex = 88;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(357, 109);
            label3.Name = "label3";
            label3.Size = new Size(45, 21);
            label3.TabIndex = 87;
            label3.Text = "Filter";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(5, 108);
            label18.Name = "label18";
            label18.Size = new Size(57, 21);
            label18.TabIndex = 86;
            label18.Text = "Search";
            // 
            // text_search_staff
            // 
            text_search_staff.BorderStyle = BorderStyle.FixedSingle;
            text_search_staff.Location = new Point(77, 106);
            text_search_staff.Name = "text_search_staff";
            text_search_staff.Size = new Size(240, 29);
            text_search_staff.TabIndex = 85;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(4, 106);
            label2.Name = "label2";
            label2.Size = new Size(0, 21);
            label2.TabIndex = 84;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1133, 110);
            label1.Name = "label1";
            label1.Size = new Size(70, 21);
            label1.TabIndex = 83;
            label1.Text = "Type File";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "CSV", "XML", "Xlxs" });
            comboBox1.Location = new Point(1231, 106);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(218, 29);
            comboBox1.TabIndex = 82;
            // 
            // button_export
            // 
            button_export.BackColor = SystemColors.MenuHighlight;
            button_export.Cursor = Cursors.Hand;
            button_export.FlatStyle = FlatStyle.Popup;
            button_export.ForeColor = Color.White;
            button_export.Location = new Point(1468, 106);
            button_export.Name = "button_export";
            button_export.Size = new Size(102, 29);
            button_export.TabIndex = 81;
            button_export.Text = "Export";
            button_export.UseVisualStyleBackColor = false;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(5, 98);
            label17.Name = "label17";
            label17.Size = new Size(0, 21);
            label17.TabIndex = 80;
            // 
            // ViewingDrug
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1582, 653);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(button_update_supplier);
            Controls.Add(comboBox_filter_staff);
            Controls.Add(label3);
            Controls.Add(label18);
            Controls.Add(text_search_staff);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(button_export);
            Controls.Add(label17);
            Name = "ViewingDrug";
            Text = "Viewing Drug";
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGrid_staff_add).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel4;
        private DataGridView dataGrid_staff_add;
        private Panel panel1;
        private Label label4;
        private PictureBox pictureBox1;
        private Button button1;
        private Button button_update_supplier;
        private ComboBox comboBox_filter_staff;
        private Label label3;
        private Label label18;
        private TextBox text_search_staff;
        private Label label2;
        private Label label1;
        private ComboBox comboBox1;
        private Button button_export;
        private Label label17;
    }
}