namespace CH5ex1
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
            this.lstudentname = new System.Windows.Forms.Label();
            this.lProgramingMarks = new System.Windows.Forms.Label();
            this.ldatabasemarks = new System.Windows.Forms.Label();
            this.lNetworkMarks = new System.Windows.Forms.Label();
            this.txtstudentname = new System.Windows.Forms.TextBox();
            this.txtprogramingmark = new System.Windows.Forms.TextBox();
            this.txtdatabasemark = new System.Windows.Forms.TextBox();
            this.txtnetworkmark = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ltotalmark = new System.Windows.Forms.Label();
            this.lAverage = new System.Windows.Forms.Label();
            this.lgrade = new System.Windows.Forms.Label();
            this.lresultststus = new System.Windows.Forms.Label();
            this.ltotal = new System.Windows.Forms.Label();
            this.lavege = new System.Windows.Forms.Label();
            this.lgrad = new System.Windows.Forms.Label();
            this.lresultS = new System.Windows.Forms.Label();
            this.bCALCULATE = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lstudentname
            // 
            this.lstudentname.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstudentname.Location = new System.Drawing.Point(52, 37);
            this.lstudentname.Name = "lstudentname";
            this.lstudentname.Size = new System.Drawing.Size(230, 24);
            this.lstudentname.TabIndex = 0;
            this.lstudentname.Text = "Student Name";
            // 
            // lProgramingMarks
            // 
            this.lProgramingMarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lProgramingMarks.Location = new System.Drawing.Point(52, 90);
            this.lProgramingMarks.Name = "lProgramingMarks";
            this.lProgramingMarks.Size = new System.Drawing.Size(230, 24);
            this.lProgramingMarks.TabIndex = 1;
            this.lProgramingMarks.Text = "Programing Marks";
            // 
            // ldatabasemarks
            // 
            this.ldatabasemarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ldatabasemarks.Location = new System.Drawing.Point(52, 150);
            this.ldatabasemarks.Name = "ldatabasemarks";
            this.ldatabasemarks.Size = new System.Drawing.Size(230, 24);
            this.ldatabasemarks.TabIndex = 2;
            this.ldatabasemarks.Text = "Database Marks";
            // 
            // lNetworkMarks
            // 
            this.lNetworkMarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lNetworkMarks.Location = new System.Drawing.Point(52, 199);
            this.lNetworkMarks.Name = "lNetworkMarks";
            this.lNetworkMarks.Size = new System.Drawing.Size(230, 24);
            this.lNetworkMarks.TabIndex = 3;
            this.lNetworkMarks.Text = "Network Marks";
            // 
            // txtstudentname
            // 
            this.txtstudentname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtstudentname.Location = new System.Drawing.Point(311, 37);
            this.txtstudentname.Name = "txtstudentname";
            this.txtstudentname.Size = new System.Drawing.Size(211, 26);
            this.txtstudentname.TabIndex = 4;
            // 
            // txtprogramingmark
            // 
            this.txtprogramingmark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtprogramingmark.Location = new System.Drawing.Point(311, 90);
            this.txtprogramingmark.Name = "txtprogramingmark";
            this.txtprogramingmark.Size = new System.Drawing.Size(211, 26);
            this.txtprogramingmark.TabIndex = 5;
            // 
            // txtdatabasemark
            // 
            this.txtdatabasemark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdatabasemark.Location = new System.Drawing.Point(311, 150);
            this.txtdatabasemark.Name = "txtdatabasemark";
            this.txtdatabasemark.Size = new System.Drawing.Size(211, 26);
            this.txtdatabasemark.TabIndex = 6;
            // 
            // txtnetworkmark
            // 
            this.txtnetworkmark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnetworkmark.Location = new System.Drawing.Point(311, 199);
            this.txtnetworkmark.Name = "txtnetworkmark";
            this.txtnetworkmark.Size = new System.Drawing.Size(211, 26);
            this.txtnetworkmark.TabIndex = 7;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.Controls.Add(this.lresultS);
            this.panel1.Controls.Add(this.lgrad);
            this.panel1.Controls.Add(this.lavege);
            this.panel1.Controls.Add(this.ltotal);
            this.panel1.Controls.Add(this.lresultststus);
            this.panel1.Controls.Add(this.lgrade);
            this.panel1.Controls.Add(this.lAverage);
            this.panel1.Controls.Add(this.ltotalmark);
            this.panel1.Location = new System.Drawing.Point(24, 325);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(596, 204);
            this.panel1.TabIndex = 8;
            // 
            // ltotalmark
            // 
            this.ltotalmark.Location = new System.Drawing.Point(14, 10);
            this.ltotalmark.Name = "ltotalmark";
            this.ltotalmark.Size = new System.Drawing.Size(149, 33);
            this.ltotalmark.TabIndex = 0;
            this.ltotalmark.Text = "Total Mark";
            // 
            // lAverage
            // 
            this.lAverage.Location = new System.Drawing.Point(14, 52);
            this.lAverage.Name = "lAverage";
            this.lAverage.Size = new System.Drawing.Size(125, 28);
            this.lAverage.TabIndex = 1;
            this.lAverage.Text = "Average";
            // 
            // lgrade
            // 
            this.lgrade.Location = new System.Drawing.Point(14, 102);
            this.lgrade.Name = "lgrade";
            this.lgrade.Size = new System.Drawing.Size(136, 28);
            this.lgrade.TabIndex = 2;
            this.lgrade.Text = "Grade";
            // 
            // lresultststus
            // 
            this.lresultststus.Location = new System.Drawing.Point(14, 148);
            this.lresultststus.Name = "lresultststus";
            this.lresultststus.Size = new System.Drawing.Size(136, 29);
            this.lresultststus.TabIndex = 3;
            this.lresultststus.Text = "result ststus";
            // 
            // ltotal
            // 
            this.ltotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ltotal.Location = new System.Drawing.Point(174, 20);
            this.ltotal.Name = "ltotal";
            this.ltotal.Size = new System.Drawing.Size(222, 32);
            this.ltotal.TabIndex = 4;
            // 
            // lavege
            // 
            this.lavege.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lavege.Location = new System.Drawing.Point(174, 70);
            this.lavege.Name = "lavege";
            this.lavege.Size = new System.Drawing.Size(222, 32);
            this.lavege.TabIndex = 5;
            // 
            // lgrad
            // 
            this.lgrad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lgrad.Location = new System.Drawing.Point(174, 115);
            this.lgrad.Name = "lgrad";
            this.lgrad.Size = new System.Drawing.Size(222, 32);
            this.lgrad.TabIndex = 6;
            // 
            // lresultS
            // 
            this.lresultS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lresultS.Location = new System.Drawing.Point(174, 148);
            this.lresultS.Name = "lresultS";
            this.lresultS.Size = new System.Drawing.Size(222, 32);
            this.lresultS.TabIndex = 7;
            // 
            // bCALCULATE
            // 
            this.bCALCULATE.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.bCALCULATE.Location = new System.Drawing.Point(198, 247);
            this.bCALCULATE.Name = "bCALCULATE";
            this.bCALCULATE.Size = new System.Drawing.Size(215, 46);
            this.bCALCULATE.TabIndex = 9;
            this.bCALCULATE.Text = "calculate result";
            this.bCALCULATE.UseVisualStyleBackColor = false;
            this.bCALCULATE.Click += new System.EventHandler(this.bCALCULATE_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 631);
            this.Controls.Add(this.bCALCULATE);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txtnetworkmark);
            this.Controls.Add(this.txtdatabasemark);
            this.Controls.Add(this.txtprogramingmark);
            this.Controls.Add(this.txtstudentname);
            this.Controls.Add(this.lNetworkMarks);
            this.Controls.Add(this.ldatabasemarks);
            this.Controls.Add(this.lProgramingMarks);
            this.Controls.Add(this.lstudentname);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lstudentname;
        private System.Windows.Forms.Label lProgramingMarks;
        private System.Windows.Forms.Label ldatabasemarks;
        private System.Windows.Forms.Label lNetworkMarks;
        private System.Windows.Forms.TextBox txtstudentname;
        private System.Windows.Forms.TextBox txtprogramingmark;
        private System.Windows.Forms.TextBox txtdatabasemark;
        private System.Windows.Forms.TextBox txtnetworkmark;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lresultststus;
        private System.Windows.Forms.Label lgrade;
        private System.Windows.Forms.Label lAverage;
        private System.Windows.Forms.Label ltotalmark;
        private System.Windows.Forms.Label lresultS;
        private System.Windows.Forms.Label lgrad;
        private System.Windows.Forms.Label lavege;
        private System.Windows.Forms.Label ltotal;
        private System.Windows.Forms.Button bCALCULATE;
    }
}

