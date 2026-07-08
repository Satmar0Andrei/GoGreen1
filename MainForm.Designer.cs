namespace GoGreen
{
    partial class MainForm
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
            this.panelNavigare = new System.Windows.Forms.Panel();
            this.panelTitlu = new System.Windows.Forms.Panel();
            this.panelCentral = new System.Windows.Forms.Panel();
            this.tboxEmail = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelTitlu.SuspendLayout();
            this.panelCentral.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelNavigare
            // 
            this.panelNavigare.BackColor = System.Drawing.Color.DarkGreen;
            this.panelNavigare.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelNavigare.Location = new System.Drawing.Point(0, 0);
            this.panelNavigare.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelNavigare.Name = "panelNavigare";
            this.panelNavigare.Size = new System.Drawing.Size(182, 681);
            this.panelNavigare.TabIndex = 0;
            // 
            // panelTitlu
            // 
            this.panelTitlu.BackColor = System.Drawing.Color.Green;
            this.panelTitlu.Controls.Add(this.label1);
            this.panelTitlu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitlu.Location = new System.Drawing.Point(182, 0);
            this.panelTitlu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelTitlu.Name = "panelTitlu";
            this.panelTitlu.Size = new System.Drawing.Size(1082, 58);
            this.panelTitlu.TabIndex = 1;
            // 
            // panelCentral
            // 
            this.panelCentral.BackColor = System.Drawing.Color.Green;
            this.panelCentral.Controls.Add(this.tboxEmail);
            this.panelCentral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCentral.Location = new System.Drawing.Point(182, 58);
            this.panelCentral.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelCentral.Name = "panelCentral";
            this.panelCentral.Size = new System.Drawing.Size(1082, 623);
            this.panelCentral.TabIndex = 2;
            // 
            // tboxEmail
            // 
            this.tboxEmail.Location = new System.Drawing.Point(319, 146);
            this.tboxEmail.Name = "tboxEmail";
            this.tboxEmail.Size = new System.Drawing.Size(450, 27);
            this.tboxEmail.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1082, 58);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bine ati venit in aplicatia GoGreen!";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.panelCentral);
            this.Controls.Add(this.panelTitlu);
            this.Controls.Add(this.panelNavigare);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(1280, 720);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GoGreen ";
            this.panelTitlu.ResumeLayout(false);
            this.panelCentral.ResumeLayout(false);
            this.panelCentral.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelNavigare;
        private System.Windows.Forms.Panel panelTitlu;
        private System.Windows.Forms.Panel panelCentral;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tboxEmail;
    }
}

