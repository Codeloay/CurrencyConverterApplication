namespace CurrencyConverterApplication
{
    partial class Favorites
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
            this.lblHint = new System.Windows.Forms.Label();
            this.btnDeleteSelected = new System.Windows.Forms.Button();
            this.btnUsePair = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.DGV_Favorites = new System.Windows.Forms.DataGridView();
            this.colFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Favorites)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.lblHint.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblHint.Location = new System.Drawing.Point(366, 405);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(289, 17);
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = "انقر نقرا مزدوجا على الصف لاستخدام الزوج";
            // 
            // btnDeleteSelected
            // 
            this.btnDeleteSelected.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnDeleteSelected.Font = new System.Drawing.Font("Tahoma", 10F);
            this.btnDeleteSelected.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSelected.Location = new System.Drawing.Point(131, 93);
            this.btnDeleteSelected.Name = "btnDeleteSelected";
            this.btnDeleteSelected.Size = new System.Drawing.Size(171, 46);
            this.btnDeleteSelected.TabIndex = 1;
            this.btnDeleteSelected.Text = "حذف المحدد";
            this.btnDeleteSelected.UseVisualStyleBackColor = false;
            // 
            // btnUsePair
            // 
            this.btnUsePair.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnUsePair.Font = new System.Drawing.Font("Tahoma", 10F);
            this.btnUsePair.ForeColor = System.Drawing.Color.White;
            this.btnUsePair.Location = new System.Drawing.Point(438, 93);
            this.btnUsePair.Name = "btnUsePair";
            this.btnUsePair.Size = new System.Drawing.Size(180, 46);
            this.btnUsePair.TabIndex = 1;
            this.btnUsePair.Text = "استخدام الزوج";
            this.btnUsePair.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Navy;
            this.lblTitle.Location = new System.Drawing.Point(514, 34);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(245, 33);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "التحويلات المفضلة";
            // 
            // DGV_Favorites
            // 
            this.DGV_Favorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGV_Favorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Favorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFrom,
            this.colTo});
            this.DGV_Favorites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGV_Favorites.Location = new System.Drawing.Point(0, 0);
            this.DGV_Favorites.Margin = new System.Windows.Forms.Padding(0);
            this.DGV_Favorites.MultiSelect = false;
            this.DGV_Favorites.Name = "DGV_Favorites";
            this.DGV_Favorites.ReadOnly = true;
            this.DGV_Favorites.RowHeadersWidth = 51;
            this.DGV_Favorites.RowTemplate.Height = 26;
            this.DGV_Favorites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGV_Favorites.Size = new System.Drawing.Size(487, 195);
            this.DGV_Favorites.TabIndex = 3;
            // 
            // colFrom
            // 
            this.colFrom.HeaderText = "من عملة";
            this.colFrom.MinimumWidth = 6;
            this.colFrom.Name = "colFrom";
            this.colFrom.ReadOnly = true;
            // 
            // colTo
            // 
            this.colTo.HeaderText = "الى عملة";
            this.colTo.MinimumWidth = 6;
            this.colTo.Name = "colTo";
            this.colTo.ReadOnly = true;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Controls.Add(this.DGV_Favorites);
            this.panel2.Location = new System.Drawing.Point(131, 172);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(487, 195);
            this.panel2.TabIndex = 4;
            // 
            // Favorites
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnDeleteSelected);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnUsePair);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Favorites";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Favorites";
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Favorites)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnDeleteSelected;
        private System.Windows.Forms.Button btnUsePair;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.DataGridView DGV_Favorites;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTo;
        private System.Windows.Forms.Panel panel2;
    }
}