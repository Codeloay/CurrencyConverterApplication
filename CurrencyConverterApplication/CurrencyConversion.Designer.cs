namespace CurrencyConverterApplication
{
    partial class CurrencyConversion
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnAddFavorite = new System.Windows.Forms.Button();
            this.btnSwap = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.MaskedTextBox();
            this.txtAmount = new System.Windows.Forms.MaskedTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbTo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbFrom = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblLatestDate = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnConvert);
            this.panel1.Controls.Add(this.btnAddFavorite);
            this.panel1.Controls.Add(this.btnSwap);
            this.panel1.Controls.Add(this.txtResult);
            this.panel1.Controls.Add(this.txtAmount);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.cmbTo);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.cmbFrom);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lblLatestDate);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 450);
            this.panel1.TabIndex = 9;
            // 
            // btnConvert
            // 
            this.btnConvert.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnConvert.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnConvert.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnConvert.Location = new System.Drawing.Point(169, 386);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(126, 39);
            this.btnConvert.TabIndex = 9;
            this.btnConvert.Text = "تحويل";
            this.btnConvert.UseVisualStyleBackColor = false;
            // 
            // btnAddFavorite
            // 
            this.btnAddFavorite.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnAddFavorite.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnAddFavorite.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAddFavorite.Location = new System.Drawing.Point(331, 386);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new System.Drawing.Size(126, 39);
            this.btnAddFavorite.TabIndex = 9;
            this.btnAddFavorite.Text = "اضافة للمفضة";
            this.btnAddFavorite.UseVisualStyleBackColor = false;
            // 
            // btnSwap
            // 
            this.btnSwap.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnSwap.BackColor = System.Drawing.SystemColors.Highlight;
            this.btnSwap.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSwap.Location = new System.Drawing.Point(187, 209);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(214, 39);
            this.btnSwap.TabIndex = 9;
            this.btnSwap.Text = "تبديل العملات";
            this.btnSwap.UseVisualStyleBackColor = false;
            // 
            // txtResult
            // 
            this.txtResult.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtResult.Location = new System.Drawing.Point(187, 308);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(214, 24);
            this.txtResult.TabIndex = 8;
            // 
            // txtAmount
            // 
            this.txtAmount.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtAmount.Location = new System.Drawing.Point(187, 165);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(214, 24);
            this.txtAmount.TabIndex = 8;
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(416, 311);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(154, 21);
            this.label8.TabIndex = 6;
            this.label8.Text = "المبلغ بعد التحويل";
            // 
            // cmbTo
            // 
            this.cmbTo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmbTo.FormattingEnabled = true;
            this.cmbTo.Items.AddRange(new object[] {
            "USD",
            "ILS",
            "JOD",
            "EGP",
            "SAR",
            "AED",
            "KWD",
            "QAR",
            "BHD",
            "OMR",
            "TRY"});
            this.cmbTo.Location = new System.Drawing.Point(187, 267);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.Size = new System.Drawing.Size(214, 24);
            this.cmbTo.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(416, 168);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 21);
            this.label5.TabIndex = 6;
            this.label5.Text = " المبلغ";
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(416, 266);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(91, 21);
            this.label7.TabIndex = 4;
            this.label7.Text = "الى عملة ";
            // 
            // cmbFrom
            // 
            this.cmbFrom.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmbFrom.FormattingEnabled = true;
            this.cmbFrom.Items.AddRange(new object[] {
            "USD",
            "ILS",
            "JOD",
            "EGP",
            "SAR",
            "AED",
            "KWD",
            "QAR",
            "BHD",
            "OMR",
            "TRY"});
            this.cmbFrom.Location = new System.Drawing.Point(187, 121);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.Size = new System.Drawing.Size(214, 24);
            this.cmbFrom.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(416, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 21);
            this.label4.TabIndex = 4;
            this.label4.Text = "من عملة ";
            // 
            // lblLatestDate
            // 
            this.lblLatestDate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblLatestDate.AutoSize = true;
            this.lblLatestDate.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblLatestDate.Location = new System.Drawing.Point(452, 87);
            this.lblLatestDate.Name = "lblLatestDate";
            this.lblLatestDate.Size = new System.Drawing.Size(142, 21);
            this.lblLatestDate.TabIndex = 3;
            this.lblLatestDate.Text = "احدث تاريخ اسعار :";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(291, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(216, 36);
            this.label2.TabIndex = 2;
            this.label2.Text = "تحويل العملات";
            // 
            // CurrencyConversion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CurrencyConversion";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CurrencyConversion";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblLatestDate;
        private System.Windows.Forms.ComboBox cmbFrom;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.MaskedTextBox txtAmount;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.MaskedTextBox txtResult;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbTo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnAddFavorite;
    }
}