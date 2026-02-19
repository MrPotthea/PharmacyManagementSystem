namespace PharmacyManagementSystem
{
    partial class UpdatingDrug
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdatingDrug));
            label4 = new Label();
            panel3 = new Panel();
            comboBox1 = new ComboBox();
            label5 = new Label();
            textBox2 = new TextBox();
            label1 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            button_cancel_supplier = new Button();
            button_save_supplier = new Button();
            label18 = new Label();
            text_search_staff = new TextBox();
            panel1 = new Panel();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(36, 14);
            label4.Name = "label4";
            label4.Size = new Size(129, 28);
            label4.TabIndex = 90;
            label4.Text = "Update Drug";
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(comboBox1);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(textBox2);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(textBox1);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(12, 29);
            panel3.Name = "panel3";
            panel3.Size = new Size(685, 205);
            panel3.TabIndex = 91;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(190, 135);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(461, 29);
            comboBox1.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 138);
            label5.Name = "label5";
            label5.Size = new Size(103, 21);
            label5.TabIndex = 4;
            label5.Text = "Price Per Unit";
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Location = new Point(190, 85);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(461, 29);
            textBox2.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 88);
            label1.Name = "label1";
            label1.Size = new Size(86, 21);
            label1.TabIndex = 2;
            label1.Text = "Drug Form";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(190, 33);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(461, 29);
            textBox1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 36);
            label3.Name = "label3";
            label3.Size = new Size(91, 21);
            label3.TabIndex = 0;
            label3.Text = "Drug Name";
            // 
            // button_cancel_supplier
            // 
            button_cancel_supplier.BackColor = SystemColors.Window;
            button_cancel_supplier.Cursor = Cursors.Hand;
            button_cancel_supplier.FlatStyle = FlatStyle.Popup;
            button_cancel_supplier.ForeColor = Color.Black;
            button_cancel_supplier.Location = new Point(558, 259);
            button_cancel_supplier.Name = "button_cancel_supplier";
            button_cancel_supplier.Size = new Size(139, 41);
            button_cancel_supplier.TabIndex = 96;
            button_cancel_supplier.Text = "Cancel";
            button_cancel_supplier.UseVisualStyleBackColor = false;
            // 
            // button_save_supplier
            // 
            button_save_supplier.BackColor = SystemColors.HotTrack;
            button_save_supplier.Cursor = Cursors.Hand;
            button_save_supplier.FlatStyle = FlatStyle.Popup;
            button_save_supplier.ForeColor = Color.White;
            button_save_supplier.Location = new Point(383, 261);
            button_save_supplier.Name = "button_save_supplier";
            button_save_supplier.Size = new Size(139, 41);
            button_save_supplier.TabIndex = 95;
            button_save_supplier.Text = "Update";
            button_save_supplier.UseVisualStyleBackColor = false;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(737, 30);
            label18.Name = "label18";
            label18.Size = new Size(57, 21);
            label18.TabIndex = 94;
            label18.Text = "Search";
            // 
            // text_search_staff
            // 
            text_search_staff.BorderStyle = BorderStyle.FixedSingle;
            text_search_staff.Location = new Point(809, 28);
            text_search_staff.Name = "text_search_staff";
            text_search_staff.Size = new Size(240, 29);
            text_search_staff.TabIndex = 93;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Location = new Point(736, 83);
            panel1.Name = "panel1";
            panel1.Size = new Size(834, 556);
            panel1.TabIndex = 92;
            // 
            // UpdatingDrug
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1582, 653);
            Controls.Add(label4);
            Controls.Add(panel3);
            Controls.Add(button_cancel_supplier);
            Controls.Add(button_save_supplier);
            Controls.Add(label18);
            Controls.Add(text_search_staff);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "UpdatingDrug";
            Text = "Updating Drug";
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Panel panel3;
        private ComboBox comboBox1;
        private Label label5;
        private TextBox textBox2;
        private Label label1;
        private TextBox textBox1;
        private Label label3;
        private Button button_cancel_supplier;
        private Button button_save_supplier;
        private Label label18;
        private TextBox text_search_staff;
        private Panel panel1;
    }
}