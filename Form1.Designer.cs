namespace JiraStoryAutomation
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            userName = new TextBox();
            password = new TextBox();
            proceedBtn = new Button();
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // userName
            // 
            userName.Location = new Point(215, 54);
            userName.Name = "userName";
            userName.Size = new Size(193, 27);
            userName.TabIndex = 1;
            // 
            // password
            // 
            password.Location = new Point(215, 122);
            password.Name = "password";
            password.Size = new Size(193, 27);
            password.TabIndex = 2;
            password.UseSystemPasswordChar = true;
            // 
            // proceedBtn
            // 
            proceedBtn.Font = new Font("Segoe UI", 12F);
            proceedBtn.Location = new Point(129, 185);
            proceedBtn.Name = "proceedBtn";
            proceedBtn.Size = new Size(162, 44);
            proceedBtn.TabIndex = 3;
            proceedBtn.Text = "Update Ticket";
            proceedBtn.UseVisualStyleBackColor = true;
            proceedBtn.Click += proceedBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(54, 54);
            label1.Name = "label1";
            label1.Size = new Size(149, 28);
            label1.TabIndex = 4;
            label1.Text = "Enter Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(54, 122);
            label2.Name = "label2";
            label2.Size = new Size(143, 28);
            label2.TabIndex = 5;
            label2.Text = "Enter Password";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(29, 235);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Both;
            textBox1.Size = new Size(447, 182);
            textBox1.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(proceedBtn);
            Controls.Add(password);
            Controls.Add(userName);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Update Jira Estiamtion";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox userName;
        private TextBox password;
        private Button proceedBtn;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
    }
}
