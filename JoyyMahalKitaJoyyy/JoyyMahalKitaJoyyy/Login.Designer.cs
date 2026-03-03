namespace JoyyMahalKitaJoyyy
{
    partial class Login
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
            txtUser = new TextBox();
            textBox2 = new TextBox();
            lblUser = new Label();
            lblPass = new Label();
            btnLog = new Button();
            SuspendLayout();
            // 
            // txtUser
            // 
            txtUser.Location = new Point(225, 131);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(174, 23);
            txtUser.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(225, 160);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(174, 23);
            textBox2.TabIndex = 1;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUser.Location = new Point(152, 134);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(67, 15);
            lblUser.TabIndex = 2;
            lblUser.Text = "Username:";
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPass.Location = new Point(154, 168);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(65, 15);
            lblPass.TabIndex = 3;
            lblPass.Text = "Password: ";
            // 
            // btnLog
            // 
            btnLog.BackColor = SystemColors.ActiveBorder;
            btnLog.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLog.Location = new Point(243, 189);
            btnLog.Name = "btnLog";
            btnLog.Size = new Size(133, 32);
            btnLog.TabIndex = 4;
            btnLog.Text = "Login";
            btnLog.UseVisualStyleBackColor = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLog);
            Controls.Add(lblPass);
            Controls.Add(lblUser);
            Controls.Add(textBox2);
            Controls.Add(txtUser);
            Name = "Login";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUser;
        private TextBox textBox2;
        private Label lblUser;
        private Label lblPass;
        private Button btnLog;
    }
}