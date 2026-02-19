namespace PharmacyManagementSystem
{
    partial class FormLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            text_username = new TextBox();
            text_password = new TextBox();
            button_login = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(139, 51);
            label1.Name = "label1";
            label1.Size = new Size(186, 38);
            label1.TabIndex = 0;
            label1.Text = "Login System";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 142);
            label2.Name = "label2";
            label2.Size = new Size(81, 21);
            label2.TabIndex = 1;
            label2.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(42, 199);
            label3.Name = "label3";
            label3.Size = new Size(76, 21);
            label3.TabIndex = 2;
            label3.Text = "Password";
            // 
            // text_username
            // 
            text_username.BorderStyle = BorderStyle.FixedSingle;
            text_username.Location = new Point(163, 139);
            text_username.Name = "text_username";
            text_username.Size = new Size(236, 29);
            text_username.TabIndex = 3;
            // 
            // text_password
            // 
            text_password.BorderStyle = BorderStyle.FixedSingle;
            text_password.Location = new Point(163, 191);
            text_password.Name = "text_password";
            text_password.Size = new Size(236, 29);
            text_password.TabIndex = 4;
            // 
            // button_login
            // 
            button_login.BackColor = SystemColors.Highlight;
            button_login.Cursor = Cursors.Hand;
            button_login.ForeColor = Color.White;
            button_login.Location = new Point(42, 257);
            button_login.Name = "button_login";
            button_login.Size = new Size(357, 51);
            button_login.TabIndex = 6;
            button_login.Text = "Login";
            button_login.UseVisualStyleBackColor = false;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(454, 348);
            Controls.Add(button_login);
            Controls.Add(text_password);
            Controls.Add(text_username);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormLogin";
            Text = "Pharmacy​ Management System";
            Load += FormLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox text_username;
        private TextBox text_password;
        private Button button_login;
    }
}
