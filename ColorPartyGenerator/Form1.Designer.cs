namespace CollWithRandom
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.lblAddColor = new System.Windows.Forms.Label();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.lstboxColors = new System.Windows.Forms.ListBox();
            this.btnAddColor = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnStartPartyyyyy = new System.Windows.Forms.Button();
            this.checkbtnRandom = new System.Windows.Forms.CheckBox();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.lblPartyyyyy = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblAddColor
            // 
            this.lblAddColor.AutoSize = true;
            this.lblAddColor.Location = new System.Drawing.Point(14, 16);
            this.lblAddColor.Name = "lblAddColor";
            this.lblAddColor.Size = new System.Drawing.Size(43, 16);
            this.lblAddColor.TabIndex = 0;
            this.lblAddColor.Text = "color :";
            // 
            // txtColor
            // 
            this.txtColor.Location = new System.Drawing.Point(64, 13);
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(180, 22);
            this.txtColor.TabIndex = 1;
            // 
            // lstboxColors
            // 
            this.lstboxColors.FormattingEnabled = true;
            this.lstboxColors.ItemHeight = 16;
            this.lstboxColors.Location = new System.Drawing.Point(17, 52);
            this.lstboxColors.Name = "lstboxColors";
            this.lstboxColors.Size = new System.Drawing.Size(317, 292);
            this.lstboxColors.TabIndex = 2;
            this.lstboxColors.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstboxColors_DrawItem);
            // 
            // btnAddColor
            // 
            this.btnAddColor.Location = new System.Drawing.Point(254, 6);
            this.btnAddColor.Name = "btnAddColor";
            this.btnAddColor.Size = new System.Drawing.Size(80, 40);
            this.btnAddColor.TabIndex = 2;
            this.btnAddColor.Text = "Add";
            this.btnAddColor.UseVisualStyleBackColor = true;
            this.btnAddColor.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(17, 376);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(80, 40);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(103, 376);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(80, 40);
            this.btnRemove.TabIndex = 4;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            // 
            // btnStartPartyyyyy
            // 
            this.btnStartPartyyyyy.Location = new System.Drawing.Point(189, 376);
            this.btnStartPartyyyyy.Name = "btnStartPartyyyyy";
            this.btnStartPartyyyyy.Size = new System.Drawing.Size(145, 40);
            this.btnStartPartyyyyy.TabIndex = 5;
            this.btnStartPartyyyyy.Text = "Start . . .";
            this.btnStartPartyyyyy.UseVisualStyleBackColor = true;
            this.btnStartPartyyyyy.Click += new System.EventHandler(this.btnStartPartyyyyy_Click);
            // 
            // checkbtnRandom
            // 
            this.checkbtnRandom.AutoSize = true;
            this.checkbtnRandom.Location = new System.Drawing.Point(17, 350);
            this.checkbtnRandom.Name = "checkbtnRandom";
            this.checkbtnRandom.Size = new System.Drawing.Size(91, 20);
            this.checkbtnRandom.TabIndex = 7;
            this.checkbtnRandom.Text = "Random ∞";
            this.checkbtnRandom.UseVisualStyleBackColor = true;
            this.checkbtnRandom.CheckedChanged += new System.EventHandler(this.checkbtnRandom_CheckedChanged);
            // 
            // timer
            // 
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // lblPartyyyyy
            // 
            this.lblPartyyyyy.AutoSize = true;
            this.lblPartyyyyy.Location = new System.Drawing.Point(150, 199);
            this.lblPartyyyyy.Name = "lblPartyyyyy";
            this.lblPartyyyyy.Size = new System.Drawing.Size(16, 16);
            this.lblPartyyyyy.TabIndex = 8;
            this.lblPartyyyyy.Text = "...";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(351, 427);
            this.Controls.Add(this.lblPartyyyyy);
            this.Controls.Add(this.checkbtnRandom);
            this.Controls.Add(this.btnStartPartyyyyy);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAddColor);
            this.Controls.Add(this.lstboxColors);
            this.Controls.Add(this.txtColor);
            this.Controls.Add(this.lblAddColor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Disco Lights";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAddColor;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.ListBox lstboxColors;
        private System.Windows.Forms.Button btnAddColor;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnStartPartyyyyy;
        private System.Windows.Forms.CheckBox checkbtnRandom;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.Label lblPartyyyyy;
    }
}

