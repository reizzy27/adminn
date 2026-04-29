namespace WinFormsApp4
{
    partial class login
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
            txtFullName = new TextBox();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtEmployeeNumber = new TextBox();
            txtDepartment = new TextBox();
            txtGmail = new TextBox();
            btnCreate = new Button();
            SuspendLayout();
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(221, 53);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "fullname";
            txtFullName.Size = new Size(150, 31);
            txtFullName.TabIndex = 0;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(221, 109);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "username";
            txtUsername.Size = new Size(150, 31);
            txtUsername.TabIndex = 1;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(221, 170);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "password";
            txtPassword.Size = new Size(150, 31);
            txtPassword.TabIndex = 2;
            // 
            // txtEmployeeNumber
            // 
            txtEmployeeNumber.Location = new Point(221, 229);
            txtEmployeeNumber.Name = "txtEmployeeNumber";
            txtEmployeeNumber.PlaceholderText = "employeenumber";
            txtEmployeeNumber.Size = new Size(150, 31);
            txtEmployeeNumber.TabIndex = 3;
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(221, 291);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.PlaceholderText = "department";
            txtDepartment.Size = new Size(150, 31);
            txtDepartment.TabIndex = 4;
            // 
            // txtGmail
            // 
            txtGmail.Location = new Point(221, 352);
            txtGmail.Name = "txtGmail";
            txtGmail.PlaceholderText = "email";
            txtGmail.Size = new Size(150, 31);
            txtGmail.TabIndex = 5;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(420, 170);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(183, 78);
            btnCreate.TabIndex = 6;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCreate);
            Controls.Add(txtGmail);
            Controls.Add(txtDepartment);
            Controls.Add(txtEmployeeNumber);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(txtFullName);
            Name = "login";
            Text = "login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtEmployeeNumber;
        private TextBox txtDepartment;
        private TextBox txtGmail;
        private Button btnCreate;
    }
}