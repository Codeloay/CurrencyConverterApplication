namespace CurrencyConverterApplication
{
    partial class form_login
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
            this.label1 = new System.Windows.Forms.Label();
            this.lab_username = new System.Windows.Forms.Label();
            this.lab_pass = new System.Windows.Forms.Label();
            this.TB_username = new System.Windows.Forms.TextBox();
            this.TB_pass = new System.Windows.Forms.TextBox();
            this.btn_login = new System.Windows.Forms.Button();
            this.chb_viewpass = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Navy;
            this.label1.Location = new System.Drawing.Point(256, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(291, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "نظام تحويل العملات";
            // 
            // lab_username
            // 
            this.lab_username.AutoSize = true;
            this.lab_username.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lab_username.Location = new System.Drawing.Point(179, 141);
            this.lab_username.Name = "lab_username";
            this.lab_username.Size = new System.Drawing.Size(157, 24);
            this.lab_username.TabIndex = 1;
            this.lab_username.Text = "اسم المستخدم";
            // 
            // lab_pass
            // 
            this.lab_pass.AutoSize = true;
            this.lab_pass.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lab_pass.Location = new System.Drawing.Point(179, 193);
            this.lab_pass.Name = "lab_pass";
            this.lab_pass.Size = new System.Drawing.Size(117, 24);
            this.lab_pass.TabIndex = 1;
            this.lab_pass.Text = "كلمه المرور";
            // 
            // TB_username
            // 
            this.TB_username.Font = new System.Drawing.Font("Tahoma", 12F);
            this.TB_username.Location = new System.Drawing.Point(356, 133);
            this.TB_username.Name = "TB_username";
            this.TB_username.Size = new System.Drawing.Size(287, 32);
            this.TB_username.TabIndex = 0;
            // 
            // TB_pass
            // 
            this.TB_pass.Font = new System.Drawing.Font("Tahoma", 12F);
            this.TB_pass.Location = new System.Drawing.Point(356, 185);
            this.TB_pass.Name = "TB_pass";
            this.TB_pass.PasswordChar = '*';
            this.TB_pass.Size = new System.Drawing.Size(287, 32);
            this.TB_pass.TabIndex = 1;
            // 
            // btn_login
            // 
            this.btn_login.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_login.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.btn_login.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btn_login.Location = new System.Drawing.Point(133, 272);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(534, 49);
            this.btn_login.TabIndex = 3;
            this.btn_login.Text = "تسجيل الدخول";
            this.btn_login.UseVisualStyleBackColor = false;
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // chb_viewpass
            // 
            this.chb_viewpass.AutoSize = true;
            this.chb_viewpass.Location = new System.Drawing.Point(514, 223);
            this.chb_viewpass.Name = "chb_viewpass";
            this.chb_viewpass.Size = new System.Drawing.Size(129, 21);
            this.chb_viewpass.TabIndex = 4;
            this.chb_viewpass.Text = "اظهار كلمه المرور";
            this.chb_viewpass.UseVisualStyleBackColor = true;
            this.chb_viewpass.CheckedChanged += new System.EventHandler(this.chb_viewpass_CheckedChanged);
            // 
            // form_login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.chb_viewpass);
            this.Controls.Add(this.btn_login);
            this.Controls.Add(this.TB_pass);
            this.Controls.Add(this.TB_username);
            this.Controls.Add(this.lab_pass);
            this.Controls.Add(this.lab_username);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "form_login";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تسجيل الدخول";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lab_username;
        private System.Windows.Forms.Label lab_pass;
        private System.Windows.Forms.TextBox TB_username;
        private System.Windows.Forms.TextBox TB_pass;
        private System.Windows.Forms.Button btn_login;
        private System.Windows.Forms.CheckBox chb_viewpass;
    }
}

